using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash
{
    partial class Rig
    {
        bool dressed;
        static Shader wardenShade;
        static readonly Color wIron=Ink(0x353949,.91f),wGold=Ink(0xc9a577,.9f),
            marrow=Ink(0xe3cf99,.43f),fur=Ink(0x302836,.37f),ember=Ink(0xffe672,0),wHorn=Ink(0x70635e,.52f);
        Transform maskRing,_bridgeShield;
        void ForgeShield41(){
            _bridgeShield=WildMesh(root,941,m=>{
                var red=Ink(0xda4321,.29f);var bronze=Ink(0xffce6f,.55f);var gold=Ink(0xffdb75,.29f);
                var p=new V[]{new V(0,-.66f,0),new V(-.38f,-.35f,-.054f),new V(-.43f,.53f,-.067f),new V(0,.6f,0),
                    new V(.43f,.53f,-.067f),new V(.38f,-.35f,-.054f)};
                m.Cast(red,V.zero,Q.identity,8,0,-.66f,.012f,.012f,-.34f,.39f,.094f,.5f,.43f,.109f,.56f,.01f,.012f);
                for(int i=0;i<p.Length;i++){
                    V a=p[i]+Z*.069f,b=p[(i+1)%p.Length]+Z*.069f;
                    m.Rod(bronze,a,b,.042f);m.Egg(gold,a,.052f,.052f,.05f);
                }
                V mid=Z*.114f;
                m.Rod(gold,mid+Y*.21f,mid-Y*.26f,.083f,.052f);
                m.Rod(gold,mid-X*.225f+Y*.19f,mid+X*.225f+Y*.19f,.067f);
                m.Rod(gold,mid-X*.14f-Y*.18f,mid+X*.14f-Y*.18f,.048f);
            });
        }
        Transform WildMesh(Transform parent,int key,System.Action<Lathe> draw){
            key+=4000;
            if(!shapes.TryGetValue(key,out var mesh)){
                var model=new Lathe();draw(model);mesh=model.Bake();
                mesh.name="Oathborn "+key;shapes.Add(key,mesh);
            }
            var g=new GameObject("Sigil "+key,typeof(MeshFilter),typeof(MeshRenderer));
            g.transform.SetParent(parent,false);g.GetComponent<MeshFilter>().sharedMesh=mesh;
            UseArmorMesh(g.GetComponent<MeshRenderer>(),mesh);return g.transform;
        }
        static void Diadem(Lathe m,float r,int n,int spikes){
            V D(float k)=>X*Cos(PI*2*k/n)+Y*Sin(PI*2*k/n);
            for(int j=0;j<n;j++){
                var d=D(j);m.Rod(wGold,d*r,D(j+1)*r,.021f);
                m.Rod(wGold,d*(r*.87f),D(j+1)*(r*.87f),.012f);
                if(j%spikes!=0)continue;
                m.Rod(wGold,d*r,d*(r+.26f+.1f*Sin(j*2.17f)),.047f,.001f);
                m.Egg(ember,d*(r*.932f),.037f,.037f,.027f);
            }
        }
        void DressWild(Unit u){
            dressed=true;int site=u.wildSite;
            if(!wardenShade)wardenShade=Resources.Load<Shader>("ExpWarden");
            if(wardenShade){mat.shader=wardenShade;SetCrowdLighting();}
            (int coat,int trim,int magic)=site switch{
                13=>(0x54403c,0xdfab5d,0xff993a),
                29=>(0x234980,0xd3b077,0x83e6fc),
                4 or 7 or 32=>(0x244465,0xa7c9d4,0x46dcff),
                9 or 17=>(0x372735,0xc66f33,0xfc5713),
                19 or 27=>(0x234a49,0xd4b481,0x56efad),
                20 or 24 or 33=>(0x932325,0xe9ab4f,0xff4c0b),
                34=>(0x39214d,0xfadc8c,0xffb546),
                18 or 6=>(0x315e58,0xefe0b3,0x6fffe1),
                11=>(0x722143,0xda9175,0xff3044),
                _=>Isles[site].p.x>60?(0x74362b,0xca984e,0xff871a):(0x2a3947,0xad855b,0x75cefa)
            };
            mat.SetColor("_Livery",Ink(coat));mat.SetColor("_Filigree",Ink(trim));mat.SetColor("_Runes",Ink(magic));
            if(site==13&&u.kind==1)ForgeShield41();
            if(!u.wildLead)return;
            if(site==19){BeastMesh();return;}
            if(site==20||site==33){
                // The cinder hierophant wears a processional sun and carries a censer.
                maskRing=WildMesh(body,100,m=>Diadem(m,.69f,40,2));
                maskRing.localPosition=Y*.72f-Z*.41f;
                sword.GetComponent<MeshRenderer>().enabled=false;
                WildMesh(sword,101,m=>{
                    m.Rod(wIron,-Y*.66f,Y*1.38f,.049f);
                    m.Egg(ember,Y*1.48f,.18f,.28f,.18f);
                    for(int j=0;j<8;j++){
                        V d=Dir(j*PI*.25f);V k=d*.289f+Y*1.54f;
                        m.Rod(wGold,Y*1.13f,k,.046f,.027f);m.Rod(wGold,k,Y*1.86f,.025f,.005f);
                        m.Rod(wIron,k,k+Y*.33f+d*.12f,.045f,.001f);
                    }
                });
            }else if(site==32||site==11||site==9){
                // Blade, fuller and swept guard. Give the first watch a different silhouette.
                sword.GetComponent<MeshRenderer>().enabled=false;
                WildMesh(sword,102,m=>{
                    m.Rod(wIron,-Y*.52f,Y*.48f,.052f);m.Egg(wGold,-Y*.54f,.08f,.115f,.08f);
                    m.Cast(wGold,V.zero,Q.identity,4,0,.31f,.24f,.075f,.61f,.169f,.07f,1.93f,.121f,.041f,2.39f,0,0);
                    m.Cast(wIron,V.zero,Q.identity,4,0,.31f,.17f,.09f,.61f,.147f,.082f,1.9f,.095f,.049f,2.31f,0,0);
                    foreach(int s in sides){
                        V k=X*.49f*s+Y*.38f;
                        m.Rod(wGold,Y*.31f,k,.09f,.036f);m.Rod(wGold,k,k+Y*.26f+X*.081f*s,.037f,.002f);
                        m.Rod(ember,Y*.45f+Z*.093f*s,Y*2.2f+Z*.024f*s,.024f,.005f);
                    }
                    m.Egg(ember,Y*.3f,.12f,.136f,.12f);
                });
                WildMesh(body,103,m=>{
                    foreach(int s in sides)for(int r=0;r<4;r++){
                        V a=X*s*(.23f+.09f*r)+Y*.54f-Z*.2f;
                        V b=a+Y*(.76f-.073f*r)+X*s*(.09f+.12f*r)-Z*(.66f-.12f*r);
                        m.Rod(wIron,a-Y*.19f,b,.148f,.002f);
                        m.Rod(wGold,a+Z*.07f,b,.054f,.002f);
                        m.Rod(ember,a+Z*.126f,b+Z*.014f,.021f,0);
                    }
                });
            }else if(site==34){
                maskRing=WildMesh(body,104,m=>Diadem(m,1.17f,48,3));
                maskRing.localPosition=Y*.74f-Z*.48f;
                WildMesh(body,105,m=>{
                    foreach(int s in sides)for(int j=0;j<7;j++){
                        V a=Y*.45f+X*s*.31f-Z*.12f;
                        V b=Y*(1.64f-j*.23f)+X*s*(1.23f+.025f*j)-Z*(.64f+j*.09f);
                        V c=b+X*s*(.73f-.055f*j)+Y*(.63f-.23f*j)-Z*.47f;
                        m.Rod(wGold,a,b,.11f,.072f);m.Rod(wIron,b,c,.144f,.005f);
                        m.Rod(wGold,b+Z*.11f,c,.052f,0);m.Egg(ember,b+Z*.12f,.047f,.091f,.034f);
                    }
                });
            }else if(site==6||site==17||site==26){
                WildMesh(pauldron[0],106,m=>{
                    m.Cast(wIron,new V(-.18f,-.18f,.27f),Q.Euler(90,0,0),10,.03f,-.09f,.48f,.66f,0,.52f,.71f,.13f,.23f,.28f,.16f,0,0);
                    m.Cast(wGold,new V(-.18f,-.18f,.27f),Q.Euler(90,0,0),10,.03f,-.04f,.53f,.72f,.023f,.53f,.72f);
                    m.Egg(ember,new V(-.18f,-.18f,.44f),.084f,.12f,.067f);
                });
            }
        }
        void BeastMesh(){
            // Articulated antlered hound. Replace the reused heavy's silhouette and
            // place each paw through the same two-link solver as the humanoid rig.
            foreach(var part in root.GetComponentsInChildren<MeshRenderer>(true))part.enabled=false;
            WildMesh(body,110,m=>{
                m.Egg(fur,V.zero,.52f,.5f,.97f);m.Egg(wIron,Z*.47f+Y*.135f,.65f,.65f,.48f);
                m.Egg(wHorn,-Z*.62f,.48f,.45f,.54f);
                for(int k=-3;k<5;k++){
                    V a=Z*(k*.178f)+Y*.37f;
                    m.Rod(wHorn,a,a-Z*.37f+Y*(.46f+k*.04f),.135f,.003f);
                    foreach(int s in sides){
                        V p=a+X*s*.3f; V b=a+X*s*.64f-Y*.16f;
                        m.Rod(marrow,p,b,.076f,.046f);m.Rod(marrow,b,b-Y*.37f-Z*.16f,.048f,.002f);
                        m.Rod(ember,b+X*s*.006f,b-Y*.3f-Z*.14f,.013f,0);
                    }
                }
                m.Rod(fur,-Z*.81f,-Z*1.63f+Y*.47f,.21f,.092f);
                m.Rod(wHorn,-Z*1.63f+Y*.47f,-Z*2.19f+Y*.41f,.16f,0);
            });
            WildMesh(head,111,m=>{
                m.Egg(marrow,V.zero,.4f,.42f,.42f);m.Egg(wHorn,Z*.39f-Y*.13f,.243f,.187f,.355f);
                m.Egg(fur,Z*.68f-Y*.09f,.203f,.118f,.117f);
                foreach(int s in sides){
                    m.Egg(fur,new V(s*.241f,.087f,.281f),.154f,.14f,.097f);
                    m.Egg(ember,new V(s*.24f,.11f,.378f),.106f,.043f,.04f);
                    m.Rod(marrow,new V(s*.185f,-.14f,.58f),new V(s*.24f,-.51f,.63f),.06f,.005f);
                    V a=new V(.26f*s,.22f,0);
                    for(int j=0;j<5;j++){
                        V b=a+new V(s*(.28f-.045f*j),.11f+.022f*j,-.245f);
                        m.Rod(marrow,a,b,.111f-.014f*j,.097f-.014f*j);
                        m.Rod(marrow,b,b+new V(s*.08f,.5f-j*.045f,.095f),.066f,.002f);
                        a=b;
                    }
                }
            });
            for(int j=0;j<4;j++){
                Transform a=j<2?leg[j]:arm[j-2],b=j<2?shin[j]:sleeve[j-2];
                WildMesh(a,112,m=>m.Rod(fur,V.zero,Y*.58f,.235f,.136f));
                WildMesh(b,113,m=>{
                    m.Rod(wIron,V.zero,Y*.58f,.131f,.094f);
                    m.Egg(fur,Y*.54f,.16f,.139f,.17f);
                    m.Rod(wGold,Y*.37f,Y*.42f,.151f);
                });
            }
        }
        bool WildArmor(Unit u,float t){
            if(!dressed)DressWild(u);
            if(maskRing)maskRing.localRotation=Q.Euler(0,0,t*(u.enraged?46:15));
            if(!u.wildLead||u.wildSite!=19)return false;
            float q=u.run,s=u.pace,slam=u.act==0?0:Sin(PI*Clamp01(u.phase*1.77f));
            float height=1+.066f*Sin(t*2)+.09f*q*Abs(Sin(s))+.31f*slam;
            body.localPosition=Y*height;body.localRotation=Q.Euler(-12*slam,4*Sin(s)*q,0);
            head.localPosition=Y*(height+.32f+slam*.27f)+Z*.94f;
            head.localRotation=Q.Euler(14-slam*32,6*q*Sin(s),0);
            for(int j=0;j<4;j++){
                float offset=j%2==0?-1:1,d=j<2?1:-1;
                float gait=Sin(s+PI*(j==0||j==3?0:1));
                V a=new V(.39f*offset,height-.06f,d*.57f);
                V b=new V(.47f*offset,.14f+Max(0,gait)*.19f*q,d*.76f+q*.29f*Cos(s+d*offset*PI*.5f));
                V knee=Joint(a,b,-Z*d,.62f);
                Link(j<2?leg[j]:arm[j-2],a,knee,.58f);Link(j<2?shin[j]:sleeve[j-2],knee,b,.58f);
            }
            guard=body.position;tip=head.position+root.forward;
            mat.SetColor("_Heat",u.hurt>0?new Color(.5f,.33f,.21f):u.enraged?new Color(.18f,.05f,.05f):Color.black);
            return true;
        }
    }
}
