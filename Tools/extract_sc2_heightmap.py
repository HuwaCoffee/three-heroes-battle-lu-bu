#!/usr/bin/env python3
"""Extract StarCraft II terrain elevations as a grayscale PNG (cliffs and ramps by default)."""

import argparse
import bz2
from pathlib import Path
import struct
import zlib

from PIL import Image


MPQ_MAGIC = b"MPQ\x1a"
MPQ_USER_DATA_MAGIC = b"MPQ\x1b"
MPQ_HEADER_SIZES = (32, 44, 68, 208)
TABLE_ENTRY_SIZE = 16
UINT32_MASK = 0xFFFFFFFF
HASH_TABLE_OFFSET = 0
HASH_NAME_A = 1
HASH_NAME_B = 2
HASH_FILE_KEY = 3
FILE_IMPLODE = 0x00000100
FILE_COMPRESSED = 0x00000200
FILE_ENCRYPTED = 0x00010000
FILE_ADJUSTED_KEY = 0x00020000
FILE_PATCH = 0x00100000
FILE_SINGLE_UNIT = 0x01000000
FILE_DELETED = 0x02000000
FILE_SECTOR_CRC = 0x04000000
FILE_EXISTS = 0x80000000
HEIGHTMAP_NAME = "t3SyncHeightMap"
HEIGHTMAP_HEADER_SIZE = 64
HEIGHTMAP_VERSION = 102
HEIGHT_UNITS = 4096
CLIFFMAP_NAME = "t3SyncCliffLevel"
CLIFFMAP_HEADER_SIZE = 32
CLIFFMAP_VERSION = 100


class MpqMemberNotFound(FileNotFoundError):
    """The archive does not contain the requested member."""


def _make_crypt_table():
    table = [0] * (5 * 256)
    seed = 0x00100001
    for character in range(256):
        for hash_type in range(5):
            seed = (seed * 125 + 3) % 0x2AAAAB
            high = (seed & 0xFFFF) << 16
            seed = (seed * 125 + 3) % 0x2AAAAB
            table[hash_type * 256 + character] = high | (seed & 0xFFFF)
    return table


CRYPT_TABLE = _make_crypt_table()


def _hash_name(name, hash_type):
    key, seed = 0x7FED7FED, 0xEEEEEEEE
    for character in name.upper().encode("ascii"):
        key = CRYPT_TABLE[hash_type * 256 + character] ^ ((key + seed) & UINT32_MASK)
        seed = (character + key + seed + (seed << 5) + 3) & UINT32_MASK
    return key


def _decrypt(data, key):
    decoded = bytearray(data)
    seed = 0xEEEEEEEE
    for offset in range(0, len(decoded) - 3, 4):
        seed = (seed + CRYPT_TABLE[0x400 + (key & 0xFF)]) & UINT32_MASK
        word = struct.unpack_from("<I", decoded, offset)[0] ^ ((key + seed) & UINT32_MASK)
        struct.pack_into("<I", decoded, offset, word)
        key = (((~key << 21) + 0x11111111) | (key >> 11)) & UINT32_MASK
        seed = (word + seed + (seed << 5) + 3) & UINT32_MASK
    return decoded


def _read_at(stream, offset, length):
    stream.seek(offset)
    data = stream.read(length)
    if len(data) != length:
        raise ValueError(f"MPQ 数据不完整（偏移 {offset}，应有 {length} 字节）")
    return data


def _decode_compressed(chunk, expected_size):
    # MPQ stores a sector verbatim when compressing it would not save bytes.
    if len(chunk) == expected_size:
        return chunk
    if not chunk or len(chunk) > expected_size:
        raise ValueError("MPQ 压缩段大小异常")

    method, payload = chunk[0], chunk[1:]
    if method == 0x02:
        data = zlib.decompress(payload)
    elif method == 0x10:
        data = bz2.decompress(payload)
    else:
        raise ValueError(f"不支持的 MPQ 压缩标记 0x{method:02x}")
    if len(data) != expected_size:
        raise ValueError(f"MPQ 解压大小异常，应为 {expected_size} 字节，实际为 {len(data)} 字节")
    return data


def _read_table(stream, offset, count, packed_size, name):
    raw_size = count * TABLE_ENTRY_SIZE
    packed = _read_at(stream, offset, packed_size or raw_size)
    decrypted = _decrypt(packed, _hash_name(name, HASH_FILE_KEY))
    return _decode_compressed(decrypted, raw_size)


def _find_block_index(hash_table, name):
    hash_count = len(hash_table) // TABLE_ENTRY_SIZE
    start = _hash_name(name, HASH_TABLE_OFFSET) % hash_count
    target = (_hash_name(name, HASH_NAME_A), _hash_name(name, HASH_NAME_B))
    fallback = None
    for probe in range(hash_count):
        offset = ((start + probe) % hash_count) * TABLE_ENTRY_SIZE
        name_a, name_b, locale, _, block_index = struct.unpack_from("<IIHHI", hash_table, offset)
        if block_index == UINT32_MASK:
            break
        if block_index != 0xFFFFFFFE and (name_a, name_b) == target:
            if locale == 0:
                return block_index
            if fallback is None:
                fallback = block_index
    if fallback is None:
        raise MpqMemberNotFound(f"MPQ 中找不到 {name}")
    return fallback


def _decode_file(packed, raw_size, flags, sector_size, key):
    if flags & FILE_SINGLE_UNIT:
        data = _decrypt(packed, key) if key is not None else packed
        if flags & FILE_COMPRESSED:
            return _decode_compressed(data, raw_size)
        if len(data) != raw_size:
            raise ValueError("MPQ 文件大小与块表不一致")
        return data

    sector_count = (raw_size + sector_size - 1) // sector_size
    if flags & FILE_COMPRESSED:
        offset_count = sector_count + 1 + bool(flags & FILE_SECTOR_CRC)
        table_size = offset_count * 4
        table = packed[:table_size]
        if key is not None:
            table = _decrypt(table, (key - 1) & UINT32_MASK)
        offsets = struct.unpack(f"<{offset_count}I", table)
        if offsets[0] < table_size or offsets[-1] > len(packed):
            raise ValueError("MPQ 分段偏移表超出块范围")
    else:
        if len(packed) != raw_size:
            raise ValueError("MPQ 文件大小与块表不一致")
        if key is None:
            return packed
        offsets = [min(i * sector_size, raw_size) for i in range(sector_count + 1)]

    decoded = bytearray()
    for index in range(sector_count):
        start, end = offsets[index], offsets[index + 1]
        if not 0 <= start < end <= len(packed):
            raise ValueError(f"MPQ 分段 {index} 的数据范围无效")
        data = packed[start:end]
        if key is not None:
            data = _decrypt(data, (key + index) & UINT32_MASK)
        expected_size = min(sector_size, raw_size - index * sector_size)
        decoded.extend(_decode_compressed(data, expected_size) if flags & FILE_COMPRESSED else data)
    return decoded


def _read_mpq_file(stream, name):
    mpq_offset = 0
    if _read_at(stream, 0, 4) == MPQ_USER_DATA_MAGIC:
        mpq_offset = struct.unpack("<I", _read_at(stream, 8, 4))[0]

    header = _read_at(stream, mpq_offset, MPQ_HEADER_SIZES[0])
    magic, header_size, _, version, sector_shift, hash_pos, block_pos, hashes, blocks = struct.unpack(
        "<4sIIHHIIII", header
    )
    if magic != MPQ_MAGIC:
        raise ValueError("输入文件缺少 MPQ 文件头")
    if version >= len(MPQ_HEADER_SIZES) or header_size < MPQ_HEADER_SIZES[version]:
        raise ValueError(f"MPQ v{version + 1} 文件头长度不受支持")
    if hashes == 0 or blocks == 0 or sector_shift > 15:
        raise ValueError("MPQ 经典表或分段大小无效")

    high_block_pos = hash_packed_size = block_packed_size = 0
    if version >= 1:
        high_block_pos, hash_high, block_high = struct.unpack("<QHH", _read_at(stream, mpq_offset + 32, 12))
        hash_pos |= hash_high << 32
        block_pos |= block_high << 32
    if version == 3:
        hash_packed_size, block_packed_size = struct.unpack("<QQ", _read_at(stream, mpq_offset + 68, 16))

    hash_table = _read_table(stream, mpq_offset + hash_pos, hashes, hash_packed_size, "(hash table)")
    block_table = _read_table(stream, mpq_offset + block_pos, blocks, block_packed_size, "(block table)")
    index = _find_block_index(hash_table, name)
    if index >= blocks:
        raise ValueError("MPQ 哈希条目引用了不存在的块")

    file_pos, packed_size, raw_size, flags = struct.unpack_from("<IIII", block_table, index * TABLE_ENTRY_SIZE)
    if not flags & FILE_EXISTS or flags & FILE_DELETED:
        raise MpqMemberNotFound(f"MPQ 文件 {name} 已删除")
    if flags & (FILE_PATCH | FILE_IMPLODE):
        raise ValueError("不支持 MPQ 补丁文件或 Implode 压缩")
    if high_block_pos:
        high = struct.unpack("<H", _read_at(stream, mpq_offset + high_block_pos + index * 2, 2))[0]
        file_pos |= high << 32

    key = None
    if flags & FILE_ENCRYPTED:
        key = _hash_name(name, HASH_FILE_KEY)
        if flags & FILE_ADJUSTED_KEY:
            key = ((key + file_pos) ^ raw_size) & UINT32_MASK
    packed = _read_at(stream, mpq_offset + file_pos, packed_size)
    return _decode_file(packed, raw_size, flags, 512 << sector_shift, key)


def extract_heightmap(source, output, height_source="cliff"):
    use_cliffs = height_source == "cliff"
    with source.open("rb") as stream:
        if use_cliffs:
            try:
                data = _read_mpq_file(stream, CLIFFMAP_NAME)
            except MpqMemberNotFound:
                print(f"未找到 {CLIFFMAP_NAME}，改用 {HEIGHTMAP_NAME}")
                use_cliffs = False
        if not use_cliffs:
            data = _read_mpq_file(stream, HEIGHTMAP_NAME)

    if use_cliffs:
        name, signature, expected_version = CLIFFMAP_NAME, b"CLIF", CLIFFMAP_VERSION
        header_size, sample_format = CLIFFMAP_HEADER_SIZE, "<H"
    else:
        name, signature, expected_version = HEIGHTMAP_NAME, b"SMAP", HEIGHTMAP_VERSION
        header_size, sample_format = HEIGHTMAP_HEADER_SIZE, "<i"

    magic, version, width, height = struct.unpack_from("<4sIII", data)
    if magic != signature or version != expected_version:
        raise ValueError(f"不支持的 {name} 文件头（签名 {magic!r}，版本 {version}）")
    if not width or not height or len(data) != header_size + width * height * struct.calcsize(sample_format):
        raise ValueError(f"{name} 尺寸 {width}x{height} 与数据长度不一致")

    heights = [value for (value,) in struct.iter_unpack(sample_format, memoryview(data)[header_size:])]
    lowest, highest = min(heights), max(heights)
    height_range = highest - lowest
    if height_range == 0:
        pixels = bytes(len(heights))
    else:
        pixels = bytes(((value - lowest) * 255 + height_range // 2) // height_range for value in heights)

    image = Image.frombytes("L", (width, height), pixels).transpose(Image.Transpose.FLIP_TOP_BOTTOM)
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output, format="PNG")

    histogram = image.histogram()
    darkest, lightest = image.getextrema()
    top_bins = sorted((i for i, count in enumerate(histogram) if count), key=lambda i: -histogram[i])
    print(f"{output} | {width}x{height} | L | {magic.decode('ascii')} v{version} | {len(data)} bytes")
    if use_cliffs:
        print(f"SC2 cliff levels: {lowest}..{highest}")
    else:
        print(f"SC2 height: {lowest / HEIGHT_UNITS:.3f}..{highest / HEIGHT_UNITS:.3f}")
    print(f"Gray range: {darkest}..{lightest}, {len(top_bins)} levels")
    print("Most frequent gray values (value: count): " + ", ".join(f"{i}: {histogram[i]}" for i in top_bins[:8]))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path, metavar="input.SC2Map")
    parser.add_argument("output", type=Path, metavar="output.png")
    parser.add_argument("--source", choices=("cliff", "height"), default="cliff",
                        help="默认使用含台地坡道的 CLIF，缺失时回退到 SMAP")
    args = parser.parse_args()
    if args.input.resolve() == args.output.resolve():
        parser.error("输入和输出必须是不同的文件")
    try:
        extract_heightmap(args.input, args.output, args.source)
    except (OSError, ValueError, EOFError, struct.error, zlib.error) as error:
        parser.error(str(error))


if __name__ == "__main__":
    main()
