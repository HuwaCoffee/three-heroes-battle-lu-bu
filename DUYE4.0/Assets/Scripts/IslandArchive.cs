using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Ash
{
#if UNITY_EDITOR
    public static string BakeIslandForPlayer()=>new Wildland(null).BakeArchive();
#endif
    sealed partial class Wildland
    {
        // Only deterministic geometry and lookup tables enter the archive. Encounter,
        // navigation search and player state are always created for the current run.
        const string ArchiveFile="Mistbell.island";
        // Bump when the binary layout or generated world changes.
        const int ArchiveVersion=1;
        const int ChecksumSize=16;
        const int MaxEntries=65536;
        const int ArchiveSignature=0x45595544;
        StoneTile[] _tiles;

        BakeBuffer _bakeBuffer;
        const int TransferBytes=256*1024;
        FileStream _archive;
        byte[] _tileBytes;

        void GenerateIsland(){
            _bakeBuffer=new BakeBuffer();
            PlaceIsland();
            var pieces=new Geometry[sectors.Count];
            sectors.Values.CopyTo(pieces,0);
            sectors.Clear();
            _depth41=new byte[SunW*SunH];
            BakeSunAsync(pieces,_depth41).GetAwaiter().GetResult();
            _tiles=new StoneTile[pieces.Length];
            for(int i=0;i<pieces.Length;i++)_tiles[i]=new StoneTile(pieces[i]);
        }

        // Interleaved position and colour, followed by native 16- or 32-bit indices.
        // No mesh conversion or simplification on the gameplay thread.
        const int VertexBytes=16;
        sealed class StoneTile
        {
            internal readonly Bounds bounds;
            internal readonly Geometry source;
            internal readonly int offset;
            internal readonly int points,indices;
            internal int IndexBytes=>indices*(points>=65535?4:2);
            internal int Size=>points*VertexBytes+IndexBytes;
            internal StoneTile(Geometry geometry){
                bounds=geometry.Bounds;source=geometry;
            }
            internal StoneTile(BinaryReader reader){
                bounds=new Bounds(ReadPoint(reader),ReadPoint(reader));
                points=ReadCount(reader,1024*1024);
                indices=ReadCount(reader,6*1024*1024);
                offset=reader.ReadInt32();
                if(offset<0||Size>reader.BaseStream.Length-offset)throw new InvalidDataException();
            }
        }

        static V ReadPoint(BinaryReader reader)=>new V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
        static int ReadCount(BinaryReader reader,long limit){
            int n=reader.ReadInt32();
            if(n<0||n>limit)throw new InvalidDataException();
            return n;
        }
        // Decode directly into the writable mip. A large staging array for each
        // channel and the full sun map would otherwise churn the managed heap.
        static void ReadTexture(Stream block,Texture2D texture,byte[] scratch){
            var pixels=texture.GetPixelData<byte>(0);
            for(int position=0;position<pixels.Length;){
                int n=block.Read(scratch,0,Math.Min(scratch.Length,pixels.Length-position));
                if(n==0)throw new EndOfStreamException();
                NativeArray<byte>.Copy(scratch,0,pixels,position,n);
                position+=n;
            }
        }
        void ReadLayout(BinaryReader reader,byte[] scratch){
            ReadTexture(reader.BaseStream,atlas,scratch);
            ReadTexture(reader.BaseStream,grain,scratch);
            ReadTexture(reader.BaseStream,sunMap41,scratch);
            ReadTexture(reader.BaseStream,_heightField42,scratch);
            _relief=new Rect(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            int groups=ReadCount(reader,MaxEntries);
            for(int i=0;i<groups;i++){
                int cell=reader.ReadInt32();
                int count=ReadCount(reader,MaxEntries);
                var row=new List<Trunk>(count);
                for(int j=0;j<count;j++)
                    row.Add(new Trunk{p=ReadPoint(reader),r=reader.ReadSingle(),ext=ReadPoint(reader),ledge=reader.ReadBoolean()});
                walls.Add(cell,row);
            }
            int lights=ReadCount(reader,MaxEntries);
            for(int i=0;i<lights;i++)
                lamps.Add((ReadPoint(reader),reader.ReadSingle(),new Color(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle())));
        }

        static void ReadBlock(Stream file,byte[] buffer,int size){
            int filled=0;
            while(filled<size){
                int read=file.Read(buffer,filled,size-filled);
                if(read==0)throw new EndOfStreamException();
                filled+=read;
            }
        }

        // Hash in fixed blocks. Validation also warms the OS file cache without
        // retaining an island-sized managed array after leaving the map.
        static Hash128 Checksum(Stream source,int count,byte[] buffer){
            source.Position=0;
            var hash=new Hash128();
            while(count>0){
                int n=Math.Min(TransferBytes,count);
                ReadBlock(source,buffer,n);hash.Append(buffer,0,n);count-=n;
            }
            return hash;
        }
        bool ReadIsland(){
#if UNITY_EDITOR
            string path=Path.Combine("Library",ArchiveFile);
#else
            string path=Path.Combine(Application.streamingAssetsPath,ArchiveFile);
#endif
            if(!File.Exists(path))return false;
            FileStream file=null;
            try{
                file=File.OpenRead(path);
                using var reader=new BinaryReader(file,System.Text.Encoding.UTF8,true);
                if(reader.ReadInt32()!=ArchiveSignature||reader.ReadInt32()!=ArchiveVersion)return false;
#if UNITY_EDITOR
                if(new Guid(reader.ReadBytes(16))!=typeof(Ash).Module.ModuleVersionId)return false;
#else
                file.Position+=16; // Editor module ID, regenerated by a Windows build.
#endif
                int size=checked((int)file.Length)-ChecksumSize;
                long header=file.Position;
                var buffer=new byte[TransferBytes];
                var actual=Checksum(file,size,buffer);
                ReadBlock(file,buffer,ChecksumSize);
                if(actual!=MemoryMarshal.Read<Hash128>(buffer))throw new InvalidDataException();
                file.Position=header;
                ReadLayout(reader,buffer);
                _tiles=new StoneTile[ReadCount(reader,MaxEntries)];
                var ground=new StoneTile(reader);
                int maxSize=ground.Size;
                for(int i=0;i<_tiles.Length;i++){
                    _tiles[i]=new StoneTile(reader);
                    maxSize=Math.Max(maxSize,_tiles[i].Size);
                }
                _tileBytes=maxSize>buffer.Length?new byte[maxSize]:buffer;
                file.Position=ground.offset;
                ReadBlock(file,_tileBytes,ground.Size);
                _fieldMesh=new Mesh{name="Island stonework"};
                StoneView.Upload(_fieldMesh,ground,_tileBytes);
                _fieldMesh.UploadMeshData(true);
                _archive=file;
                return true;
            }catch(Exception e)when(e is IOException||e is InvalidDataException||e is UnauthorizedAccessException||e is ArgumentException||e is OverflowException){
                walls.Clear();lamps.Clear();_tiles=null;_tileBytes=null;
                if(_fieldMesh)Destroy(_fieldMesh);
                _fieldMesh=null;
                Debug.LogWarning("Mistbell scenery cache unavailable, generating from source: "+e.Message);
                return false;
            }finally{
                if(_archive==null)file?.Dispose();
            }
        }

#if UNITY_EDITOR
        void WriteLayout(BinaryWriter writer){
            void Point(V p){writer.Write(p.x);writer.Write(p.y);writer.Write(p.z);}
            void Block<T>(T[] data) where T:unmanaged=>writer.BaseStream.Write(MemoryMarshal.AsBytes(data.AsSpan()));
            Block(paint);Block(_noise);Block(_depth41);Block(FootingTable());
            writer.Write(_relief.x);writer.Write(_relief.y);writer.Write(_relief.width);writer.Write(_relief.height);
            writer.Write(walls.Count);
            foreach(var cell in walls){
                writer.Write(cell.Key);writer.Write(cell.Value.Count);
                foreach(var wall in cell.Value){Point(wall.p);writer.Write(wall.r);Point(wall.ext);writer.Write(wall.ledge);}
            }
            writer.Write(lamps.Count);
            foreach(var lamp in lamps){
                Point(lamp.pos);writer.Write(lamp.size);
                var c=lamp.tint;writer.Write(c.r);writer.Write(c.g);writer.Write(c.b);writer.Write(c.a);
            }
        }

        internal string BakeArchive(){
            GenerateIsland();
            string path=Path.GetFullPath(Path.Combine("Library",ArchiveFile));
            using var bytes=File.Create(path);
            using var writer=new BinaryWriter(bytes);
            void Point(V p){writer.Write(p.x);writer.Write(p.y);writer.Write(p.z);}
            writer.Write(ArchiveSignature);writer.Write(ArchiveVersion);
            writer.Write(typeof(Ash).Module.ModuleVersionId.ToByteArray());
            var ground=new Geometry();
            _relief=Ground41(ground);
            ground.FindSunRows();
            WriteLayout(writer);
            writer.Write(_tiles.Length);
            long entry=bytes.Position;
            const int recordBytes=6*sizeof(float)+3*sizeof(int);
            bytes.Position+=recordBytes*(_tiles.Length+1);
            void WriteMesh(StoneTile tile){
                int offset=checked((int)bytes.Position);
                bytes.Position=entry;
                Point(tile.bounds.center);Point(tile.bounds.size);
                tile.source.Fill(_bakeBuffer);
                var vertices=_bakeBuffer.points;var colors=_bakeBuffer.tints;
                writer.Write(vertices.Count);writer.Write(_bakeBuffer.triangles.Count);writer.Write(offset);
                entry=bytes.Position;bytes.Position=offset;
                for(int i=0;i<vertices.Count;i++){
                    Point(vertices[i]);var c=colors[i];
                    writer.Write(c.r);writer.Write(c.g);writer.Write(c.b);writer.Write(c.a);
                }
                if(vertices.Count<65535)foreach(int index in _bakeBuffer.triangles)writer.Write((ushort)index);
                else foreach(int index in _bakeBuffer.triangles)writer.Write(index);
            }
            WriteMesh(new StoneTile(ground));
            foreach(var tile in _tiles)WriteMesh(tile);
            writer.Flush();
            int length=checked((int)bytes.Length);
            var hash=Checksum(bytes,length,new byte[TransferBytes]);
            Span<byte> checksum=stackalloc byte[ChecksumSize];
            MemoryMarshal.Write(checksum,ref hash);
            bytes.Write(checksum);
            Debug.Log($"Baked {_tiles.Length} Mistbell sectors ({bytes.Length} bytes)");
            return path;
        }
#endif
    }
}
