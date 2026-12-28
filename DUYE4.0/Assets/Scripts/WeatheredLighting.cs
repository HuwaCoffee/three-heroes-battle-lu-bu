using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // The nearest small sources share a single shader constant block. Soft falloff
        // outside the player view keeps a newly selected flame from popping into focus.
        const int LanternCount42=12;
        readonly Vector4[] _embers42=new Vector4[LanternCount42];
        readonly float[] _cost42=new float[LanternCount42];
        Texture2D _heightField42;
        void BindWeather42(){
            const int tw=512,th=832;
            var table=new byte[tw*th];
            for(int z=0;z<th;z++)for(int x=0;x<tw;x++){
                var q=new V((x+.5f)*.25f-136,0,(z+.5f)*.25f-160);
                table[x+z*tw]=(byte)RoundToInt(63.75f*Floor41(q));
            }
            _heightField42=new Texture2D(tw,th,TextureFormat.R8,false,true){name="Actor footing",wrapMode=TextureWrapMode.Clamp};
            _heightField42.LoadRawTextureData(table);_heightField42.Apply(false,true);
            Shader.SetGlobalTexture("_Heights42",_heightField42);
            void Bind(string id,string asset){
                foreach(string channel in new[]{"Diffuse","nor_gl","arm"}){
                    var map=Resources.Load<Texture2D>("Weathering/"+asset+"_"+channel);
                    if(!map){Debug.LogError("Missing "+asset+" "+channel);continue;}
                    map.anisoLevel=4;
                    Shader.SetGlobalTexture("_"+id+"_"+channel,map);
                }
            }
            Bind("Barrens","forest_floor");
            Bind("Lane","brown_mud_leaves_01");
            Bind("Pave","cobblestone_floor_08");
            Bind("Face","rock_face_03");
            Bind("Mortar","medieval_blocks_03");
            Bind("Grain","rough_wood");
            Shader.SetGlobalTexture("_Vesper",Resources.Load<Texture2D>("Weathering/Vesper"));
        }
        void Relight42(V eye,float t,Camera view){
            for(int j=0;j<LanternCount42;j++){
                _cost42[j]=1600;
                _embers42[j]=new Vector4(-500,-500,-500,0);
            }
            for(int i=0;i<lamps.Count;i++){
                var l=lamps[i];V p=l.pos;
                float dx=p.x-eye.x,dz=p.z-eye.z;
                float cost=(dx*dx*.56f+dz*dz)/(l.size+.45f);
                if(cost>_cost42[LanternCount42-1]||l.tint.r<l.tint.b*.9f)continue;
                int slot=LanternCount42-1;
                while(slot>0&&cost<_cost42[slot-1]){
                    _cost42[slot]=_cost42[slot-1];_embers42[slot]=_embers42[slot-1];slot--;
                }
                _cost42[slot]=cost;
                _embers42[slot]=new Vector4(p.x,p.y+.17f,p.z,l.size*(1+.064f*Sin(7*t+5*i)+.04f*Cos(19*t+13*i)));
            }
            Shader.SetGlobalFloat("_Wastes42",1);
            Shader.SetGlobalVectorArray("_Embers42",_embers42);
            Shader.SetGlobalFloat("_GreyHour",dusk);
            V forward=view.transform.forward;
            Shader.SetGlobalFloat("_Cot42",-forward.z/forward.y);
        }
        // Open ribbed iron fire baskets and beaten bronze pedestal collars.
        void Kilns42(){
            for(int j=0;j<8;j++){
                float a=(j+.5f)*PI*.25f;
                V at=WildFinal+Dir(a)*18.95f;
                Pole(at,at+Y*.22f,.91f,.81f,Coal,12);
                Pole(at+Y*.22f,at+Y*.36f,.77f,.71f,Brass,12);
                for(int k=0;k<12;k++){
                    V curve=Dir(k*PI/6);
                    Pole(at+curve*.74f+Y*.32f,at+curve*.75f+Y*.395f,.054f,.039f,Iron,5);
                    Pole(at+curve*.56f+Y*.31f,at+curve*.46f+Y*1.35f,.061f,.047f,Coal,4);
                }
                Pole(at+Y*.36f,at+Y*1.32f,.58f,.46f,Iron,12);
                for(int k=0;k<3;k++){
                    V ring=at+Y*(.52f+k*.35f);
                    Pole(ring,ring+Y*.075f,.61f,.61f,Oak,12);
                }
                V rim=at+Y*1.34f;
                Pole(rim,rim+Y*.46f,.47f,.78f,Coal,12);
                Pole(rim+Y*.46f,rim+Y*.55f,.81f,.81f,Brass,12);
                Pole(rim+Y*.56f,rim+Y*.59f,.68f,.57f,Ember,12);
                for(int k=0;k<6;k++){
                    V d=Dir(k*PI/3),u=rim+d*.79f+Y*.49f;
                    Pole(rim+d*.45f-Y*.32f,u,.087f,.127f,Iron);
                    Pole(u,rim+d*.32f+Y*2.18f,.127f,.022f,Iron);
                }
                lamps.Add((rim+Y*.65f,1.52f,Ember));
            }
        }
    }
}
