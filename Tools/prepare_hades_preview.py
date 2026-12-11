"""Decode local build 11706 reference video for the playable Unity preview."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import json
from pathlib import Path
import re
import shutil
import struct
import subprocess
import tempfile
import xml.etree.ElementTree as ET

VERSION = 2
TICKS_PER_SECOND = 60
WEAPONS = {
    "Hunter": ("ShieldWeapon", "ShieldWeapon", "ShieldWeapon", "ShieldThrow", "ShieldWeaponDash"),
    "Rogue": ("BowWeapon", "BowWeapon", "BowWeapon", "BowSplitShot", "BowWeaponDash"),
    "Knight": ("SwordWeapon", "SwordWeapon2", "SwordWeapon3", "SwordParry", "SwordWeaponDash"),
}
ATTACKS = ("Light1", "Light2", "Light3", "Heavy", "Slash")


def entries(xml, tag):
    return {node.attrib["Name"]: node for node in ET.parse(xml).getroot().findall(tag) if "Name" in node.attrib}


def resolve(nodes, name, visited=()):
    if name in visited:
        raise ValueError(f"Circular source inheritance: {name}")
    node = nodes[name]
    parent = node.get("InheritFrom")
    if not parent or parent == "null":
        return node.attrib.copy(), node.findall("Slide")
    attrs, slides = resolve(nodes, parent, (*visited, name))
    child_slides = node.findall("Slide")
    attrs.update(node.attrib)
    return attrs, child_slides if child_slides else slides


def video_source(content, name):
    video = next((p for p in (
        content / f"Movies/720p/{name}.bik",
        content / f"Movies/{name}.bik",
    ) if p.is_file()), None)
    if video is None:
        raise FileNotFoundError(f"Missing source Bink: {name}")
    with video.open("rb") as stream:
        header = stream.read(36)
    if len(header) < 36 or header[:3] not in (b"KB2", b"BIK"):
        raise ValueError(f"Invalid source Bink or Git LFS pointer: {video}")
    _, count, _, _, width, height, numerator, denominator = struct.unpack_from("<8I", header, 4)
    if not (count and width and height and numerator and denominator):
        raise ValueError(f"Invalid Bink metadata: {video}")
    atlas = video.with_suffix(".bik_atlas").read_bytes()
    atlas_scale = struct.unpack_from(">f", atlas, len(atlas) - 4)[0]
    if not 0 < atlas_scale <= 2:
        raise ValueError(f"Invalid source atlas scale: {video}")
    return video, count, width, height, numerator / denominator, atlas_scale


def build_catalog(content):
    animations = entries(content / "Game/Animations/CharacterAnimationsHero.xml", "Animation")
    weapons = entries(content / "Game/Weapons/Weapons.xml", "Weapon")
    weapons.update(entries(content / "Game/Weapons/PlayerWeapons.xml", "Weapon"))
    clips, videos, actions = {}, {}, []

    def clip(name):
        if name in clips:
            return clips[name]
        attrs, slides = resolve(animations, name)
        video = attrs["VideoTexture"]
        if video not in videos:
            videos[video] = video_source(content, video)
        _, count, width, height, video_fps, atlas_scale = videos[video]
        frames, angles = int(attrs["NumFrames"]), int(attrs["NumAngles"])
        if count != frames * angles:
            raise ValueError(f"{name}: expected {frames * angles} directional frames, found {count}")
        if attrs["Type"] == "BOOK":
            # A BOOK with no explicit playback override uses the source rate.
            rate = float(attrs.get("PlaySpeed", video_fps))
            holds = [round(i * TICKS_PER_SECOND / rate) - round((i - 1) * TICKS_PER_SECOND / rate)
                     for i in range(1, frames + 1)]
        elif attrs["Type"] == "SLIDE" and len(slides) == frames:
            holds = [int(slide.get("DurationFrames", "0")) for slide in slides]
        else:
            raise ValueError(f"{name}: unsupported animation type or incomplete slide table")
        ends, indices, duration = [], [], 0
        order = range(frames - 1, -1, -1) if attrs.get("PlayBackwards") == "true" else range(frames)
        for index in order:
            hold = holds[index]
            if hold > 0:
                duration += hold
                ends.append(duration)
                indices.append(index)
        if not ends:
            raise ValueError(f"{name}: no display frames")
        center_y = .5 + float(attrs.get("OffsetY", "0")) * atlas_scale / (height * float(attrs.get("Scale", "1")))
        clips[name] = dict(name=name, video=video, width=width, height=height, directions=angles, pivotY=center_y,
                           framesPerDirection=frames, ends=ends, indices=indices,
                           loop=attrs.get("Loop") == "true",
                           cancelOnMove=attrs.get("CancelOnOwnerMove") == "true")
        return clips[name]

    def chain(name, max_ticks=None):
        result = []
        visited = set()
        while name and name != "null" and (max_ticks is None or max_ticks > 0):
            if name in visited:
                raise ValueError(f"Circular source animation chain: {name}")
            visited.add(name)
            entry = clip(name)
            ticks = entry["ends"][-1]
            duration = min(ticks, max_ticks) if max_ticks is not None else ticks
            if max_ticks is not None and entry["loop"]:
                duration = max_ticks
            result.append(dict(clip=name, ticks=duration, terminalLoop=max_ticks is None and entry["loop"]))
            if max_ticks is not None:
                max_ticks -= duration
            if entry["loop"]:
                break
            name = resolve(animations, name)[0].get("ChainTo")
        if max_ticks is not None and max_ticks > 0 and result:
            result[-1]["ticks"] += max_ticks
        return result

    def add(role, action, segments, delay=0):
        if not segments:
            raise ValueError(f"{role}/{action}: no source animation")
        actions.append(dict(role=role, action=action, segments=segments, delay=delay))

    for role, names in WEAPONS.items():
        idle = "ZagreusShieldIdle" if role == "Hunter" else "ZagreusIdle"
        move = "ZagreusShieldRun" if role == "Hunter" else "ZagreusRun"
        add(role, "Idle", chain(idle))
        add(role, "Run", chain(move))
        add(role, "Start", chain("ZagreusStart", clip("ZagreusStart")["ends"][-1]))
        add(role, "Stop", chain("ZagreusStop"))
        add(role, "Dash", chain("ZagreusDash"))
        add(role, "Hurt", chain("ZagreusOnHitFinal"))
        if role == "Rogue":
            attrs, _ = resolve(weapons, "BowWeapon")
            add(role, "BowCharge", chain(attrs["ChargeStartAnimation"]))
            add(role, "BowRelease", chain(attrs["FireGraphic"]))
            add(role, "BowCancel", chain(attrs["ChargeCancelGraphic"]))
        for action, weapon in zip(ATTACKS, names):
            attrs, _ = resolve(weapons, weapon)
            prep = attrs.get("ChargeStartAnimation", attrs.get("ChargeGraphic"))
            fire = attrs["FireGraphic"]
            charge = int(attrs["ChargeTimeFrames"]) if "ChargeTimeFrames" in attrs else round(
                float(attrs.get("ChargeTime", "0")) * TICKS_PER_SECOND)
            charging = chain(prep, charge) if charge else []
            add(role, action, charging + chain(fire), delay=charge if not charging else 0)

    return dict(version=VERSION, build="11706", clips=list(clips.values()), actions=actions), videos


def has_alpha(path):
    with path.open("rb") as stream:
        header = stream.read(26)
    return len(header) == 26 and header[:8] == b"\x89PNG\r\n\x1a\n" and header[25] in (4, 6)


def validate_frames(directory, count):
    images = list(directory.glob("f*.png"))
    width = len(str(count))
    expected = {f"f{index:0{width}d}.png" for index in range(count)}
    return {image.name for image in images} == expected and has_alpha(directory / f"f{0:0{width}d}.png")


def decode(rad, dest, item):
    name, (source, count, *_unused) = item
    output = dest / name
    if output.is_dir() and validate_frames(output, count):
        print(f"Cached {name} ({count} frames)", flush=True)
        return
    if output.exists():
        raise ValueError(f"Invalid video cache: {output}")
    with tempfile.TemporaryDirectory(prefix=".rad-", dir=dest) as folder:
        staging = Path(folder)
        # Relative ASCII names also work with RAD builds that do not accept Unicode paths.
        shutil.copyfile(source, staging / "input.bik")
        details = subprocess.run(
            [str(rad), "binkconv", "input.bik", "f.png", "/Alpha", "/AutoClose"],
            cwd=staging, timeout=900, creationflags=subprocess.CREATE_NO_WINDOW, check=False,
        )
        if details.returncode or not validate_frames(staging, count):
            raise RuntimeError(f"{name}: decoder did not produce {count} alpha frames (exit {details.returncode})")
        (staging / "input.bik").unlink()
        staging.rename(output)
    print(f"Decoded {name} ({count} frames)", flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rad", type=Path, required=True, help="location of the installed RAD radvideo64.exe")
    parser.add_argument("--jobs", type=int, default=3)
    args = parser.parse_args()
    if not 1 <= args.jobs <= 8:
        parser.error("--jobs must be between 1 and 8")
    repo = Path(__file__).resolve().parents[1]
    content = repo / "竞品解包/哈迪斯/Content"
    if not re.match(r"11706\s", (content / "buildinfo.txt").read_text()):
        raise ValueError("Only the checked-in Hades build 11706 animation tables are supported")
    catalog, videos = build_catalog(content)
    dest = repo / "Library/HadesReferencePreview"
    dest.mkdir(parents=True, exist_ok=True)
    rad = args.rad.resolve(strict=True)
    with ThreadPoolExecutor(max_workers=args.jobs) as executor:
        list(executor.map(lambda item: decode(rad, dest, item), videos.items()))
    metadata = dest / "timing.json.tmp"
    metadata.write_text(json.dumps(catalog, separators=(",", ":")), encoding="utf-8")
    metadata.replace(dest / "timing.json")
    print(f"Prepared {len(catalog['actions'])} input/locomotion mappings using {len(videos)} original videos")


if __name__ == "__main__":
    main()
