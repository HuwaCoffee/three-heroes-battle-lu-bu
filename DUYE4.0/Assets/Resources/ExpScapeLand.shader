Shader "Mistbell/Land"
{
    Properties
    {
        _Atlas("Routes  Courts  River  Occlusion", 2D)="black" {}
        _Dust("Grain", 2D)="gray" {}
        [HideInInspector] _FieldColours("Static ground",2D)="black"{}
        _Sun41("Sun",2D)="black"{}
        _Sites("Landmark atlas",2D)="black" {}
        _Dusk("Dusk",Range(0,1))=0
        _Storm("Front",Vector)=(0,0,800,0)
    }
    SubShader
    {
        Tags { "Queue"="Geometry-30" "RenderType"="Opaque" }
        Pass
        {
            // Scenery renders first. A coplanar path or board must keep its colour.
            ZTest Less
            Cull Off
            CGPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ FIELD_BAKE FIELD_READ
            #pragma multi_compile_local_fragment _ DUYE_BALANCED DUYE_FAST
            #include "UnityCG.cginc"
            #include "PeninsulaSun.cginc"
            sampler2D _Atlas,_Dust,_Sites,_FieldColours;
            float4 _FieldRect;
            float2 _InvFieldSpan;
            float4 _Storm,_Flare,_Torch;
            float _Dusk;

            struct Vary {float4 pos:SV_POSITION;float2 world:TEXCOORD0;float4 screen:TEXCOORD1;float h:TEXCOORD2;};
            Vary vert(float4 vertex:POSITION)
            {
                Vary o;o.pos=UnityObjectToClipPos(vertex);o.h=vertex.y;
                o.world=mul(unity_ObjectToWorld,vertex).xz;
                #if defined(FIELD_BAKE)
                // Draw the same island mesh into a strip of a world-aligned XZ atlas.
                o.pos=float4((o.world-_FieldRect.xy)*_FieldRect.zw*2-1,.5,1);
                #if UNITY_UV_STARTS_AT_TOP
                o.pos.y=-o.pos.y;
                #endif
                #endif
                o.screen=ComputeScreenPos(o.pos);
                return o;
            }
            float4 field(float2 p){return tex2D(_Dust,p/192.0);}
            float hash(float2 uv){
                float3 q=frac(float3(uv.xyx)*float3(.1031,.1030,.0973));
                q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
            }
            sampler2D _Barrens_Diffuse,_Barrens_nor_gl,_Barrens_arm;
            sampler2D _Lane_Diffuse,_Lane_nor_gl,_Lane_arm;
            sampler2D _Pave_Diffuse,_Pave_nor_gl,_Pave_arm;
            sampler2D _Vesper;
            // Raised iron rails over a sunken coal bed. Locations are in ground metres.
            float3 furnace(float3 col,float2 q,float r,float f,float rough,float time){
                float a=atan2(q.y,q.x+.00001);
                float t=(frac(a*1.9098593+.5)-.5)*.5235988;
                float2 uv=float2(abs(sin(t))*r,cos(t)*r);
                float rim=max(uv.x-.89,abs(uv.y-13.74)-3.43);
                float slot=1-smoothstep(-.13,-.08,rim);
                float2 tile=abs(frac((uv+.08)*float2(4.12,3.42))-.5);
                float hole=1-smoothstep(.26,.39,max(tile.x,tile.y));
                float spark=saturate(.68+.22*sin(time*2.31+uv.y*2+a*7)+.16*f);
                float3 iron=float3(.124,.101,.081)*rough;
                float rust=hash(floor((uv+.08)*float2(4.12,3.42))+floor(a*2));
                iron+=float3(.088,.056,.035)*rust;
                float3 coals=float3(.69,.215,.056)*spark*(.17+.8*f)*(.5+.6*rust);
                float3 base=lerp(float3(.24,.164,.097)*rough,iron,slot);
                col=lerp(col,base+coals*hole*slot,1-smoothstep(.0,.055,rim));
                col+=float3(.08,.024,.007)*exp(-abs(rim)*.76)*spark;
                float crack=smoothstep(.969,.998,cos(uv.y*1.84+uv.x*.6+f*.69));
                return col+float3(.74,.16,.021)*crack*smoothstep(.58,.94,f)*smoothstep(.35,.82,rim);
            }
            float4 frag(Vary i):SV_Target{
                float2 p=i.world;
                float2 uv=i.screen.xy/i.screen.w;
                float3 wp=float3(p.x,i.h,p.y);
                float3 eye=normalize(lerp(_WorldSpaceCameraPos-wp,float3(0,1,-_Cot42),unity_OrthoParams.w));
                float time=_Time.y;
                float4 atlas=tex2D(_Atlas,(p+.25)/720+.5);
                float4 cloud=field(p*.19+float2(.14,-.065)*time);
                float4 sand=field(p*3.85);
                float finale=step(285,p.y);
                float2 hub=p-float2(0,lerp(11,350,finale));
                float disk=lerp(6.5,9.5,finale);
                float rad=length(hub);
                float rosette=1-smoothstep(disk-.028,disk+.018,rad);
                float3 engraving=tex2D(_Vesper,hub/(disk*2)+.5).rgb;
                #if defined(FIELD_READ) && defined(DUYE_FAST)
                float4 baked=tex2D(_FieldColours,p*_InvFieldSpan);
                float3 alb=baked.rgb;
                float shadow=baked.a;
                #else
                float4 plot=tex2D(_Sites,(p+.5)/720+.5)*255;
                float theme=floor(plot.z+.5);
                float2 q=(plot.xy-128)*.2;
                float r=length(q);
                float4 cluster=field(p*.154);
                float4 moss=field(p*.75);
                float4 grit=field(p*13.78);
                float broad=lerp(.59,1.28,smoothstep(.14,.89,cloud.r*.65+cloud.a*.35));
                float drift=dot(cluster.rg,float2(.26,.18))+moss.g*.32+sand.b*.16+grit.z*.08;
                float w=drift-.5;
                float road=smoothstep(.15,.68,atlas.r+.85*w+(moss.r-.5)*.22);
                float cleared=smoothstep(.17,.53,atlas.g+.54*w);
                float ice=smoothstep(108,163,p.y+38*w)*smoothstep(45,197,-p.x);
                float clay=smoothstep(75,173,p.x+56*w);
                float lava=clay*smoothstep(60,134,p.y+73*w);
                float scorch=0;
                float2 soilUV=p*.106+float2(.107,-.163)*w;
                float2 dirtUV=p*.151+cluster.xy*.13;
                float2 paveUV=p*.105+cluster.xy*.016;
                if(p.y>285)paveUV=p*.073;
                float3 forest=tex2D(_Barrens_Diffuse,soilUV).rgb;
                float3 dirt=tex2D(_Lane_Diffuse,dirtUV).rgb;
                float3 slab=tex2D(_Pave_Diffuse,paveUV).rgb;
                #if defined(DUYE_FAST)
                float broken=saturate(.4+1.4*w);
                float mossy=saturate(.5+2*w);
                #else
                float3 rockAO=tex2D(_Pave_arm,paveUV).rgb;
                float3 baseAO=lerp(tex2D(_Barrens_arm,soilUV).rgb,tex2D(_Lane_arm,dirtUV).rgb,road);
                float2 baseSlope=lerp(tex2D(_Barrens_nor_gl,soilUV).rg,tex2D(_Lane_nor_gl,dirtUV).rg,road);
                float2 slope=tex2D(_Pave_nor_gl,paveUV).rg;
                float broken=smoothstep(.41,.72,drift*.6+moss.r*.22+rockAO.g*.18);
                float mossy=smoothstep(.32,.69,drift*.59+moss.b*.41);
                #endif
                forest=desat42(forest,.26)*lerp(float3(.69,.66,.56),float3(.38,.49,.386),mossy);
                forest*=lerp(float3(1,1,1),float3(1.37,.81,.75),clay);
                forest=lerp(forest,shadeGrey(forest)*float3(1.33,1.47,1.55),ice);
                forest=lerp(forest,shadeGrey(forest)*float3(.68,.56,.59),lava);
                dirt=desat42(dirt,.32)*lerp(float3(1.24,1.2,1.18),float3(1.27,1.09,.94),clay);
                float3 alb=lerp(forest,dirt,road);
                float hard=cleared*(1-.45*broken);
                if(theme==1||theme==5)hard*=.18;
                if(theme==6)scorch=cleared;
                if(theme==0)hard*=.38;
                if(theme==1||theme==5)alb=lerp(alb,dirt*.86,cleared*.68);
                float3 flag=desat42(slab,.3)*float3(.79,.78,.775);
                flag*=lerp(float3(1,1,1),float3(.91,1.03,1.14),ice);
                if(theme==2){
                    float run=abs(q.x+.1*w);
                    float carpet=(1-smoothstep(1.57,1.62,run))*smoothstep(1.3,2.8,r)*(1-smoothstep(10.8,13,r));
                    float3 dye=float3(.334,.118,.093)+float3(.35,.288,.13)*(1-smoothstep(.01,.073,abs(run-1.41)));
                    flag=lerp(flag,dye*(.58+.47*grit.r),carpet*(1-.61*broken));
                }
                if(theme==4||theme==8)flag*=float3(.84,.76,.71);
                // Each shrine has its own count of petals, stonework and ore.
                float2 home=p-q;
                UNITY_BRANCH if(theme==7){
                    bool frost=home.x<-206&&home.y>90;
                    float petals=home.x<0?(frost?6:home.y>0?8:5):(home.y<0?7:home.x<180?4:3);
                    float2 roseUV=float2(q.x*.86+q.y*.5,-q.x*.5+q.y*.86);
                    float phi=atan2(roseUV.y,roseUV.x+.0001);
                    float groove=abs(r-(4.93+2.17*cos(petals*phi))+.045*w);
                    float tracing=1-smoothstep(.018,.079,min(groove,abs(groove-.22)));
                    float fall=abs(frac((phi*petals/6.28318+.5))-.5);
                    float3 mineral=home.x<0?(frost?float3(.56,.73,.79):home.y>0?float3(.61,.27,.13):float3(.63,.55,.39)):
                        (home.y<0?float3(.81,.38,.149):home.x<180?float3(.412,.572,.588):float3(.38,.54,.26));
                    flag*=min(1,mineral*.65+float3(.46,.512,.537));
                    float heart=1-smoothstep(1.56,1.79,r);
                    float carved=1-smoothstep(.01,.069,abs(r-(8.04-fall*.73)));
                    flag=lerp(flag,flag*.44+mineral*.6,(tracing+carved)*(.43+.52*sand.r));
                    flag*=1-.47*heart-.22*step(.39,fall)*saturate(7-r);
                    flag+=mineral*(.08+.09*grit.b)*smoothstep(0,.47,fall)*saturate(7-r);
                    hard=lerp(hard,1,1-smoothstep(7,9,r));
                }
                UNITY_BRANCH if(theme==3||theme==4){
                    float2 stretch=abs(q);
                    float lane=abs(stretch.x-6.72);
                    float channel=1-smoothstep(.48,.59,lane);
                    float band=1-smoothstep(.017,.069,abs(lane-.42));
                    float2 d=frac(float2(q.x*.68,q.y*1.34));
                    float gap=1-smoothstep(.001,.067,min(d.x,d.y));
                    float3 stone=lerp(float3(.167,.178,.188),float3(.292,.249,.196),moss.a);
                    float3 bronze=float3(.52,.391,.233)*(.53+.59*grit.g);
                    flag=lerp(flag,lerp(stone*(1-.31*gap),bronze,band),channel);
                    float bar=1-smoothstep(.06,.18,abs(stretch.y-9));
                    flag=lerp(flag,bronze*.61,bar*step(stretch.x,6.82));
                    if(home.x<-50)flag*=float3(.72,.793,.846);
                    else if(home.x>50)flag*=float3(.775,.612,.534);
                }
                flag*=.828+.166*sand.r+.081*grit.r;
                // The southern crossing and foundry retain a broad central path.
                if(theme==8&&abs(home.x+85)<2){
                    float furnaceRim=abs(abs(q.x)-4.25+w*.056);
                    flag*=1-.26*(1-smoothstep(.52,.59,furnaceRim));
                    flag+=float3(.119,.072,.02)*(1-smoothstep(.027,.075,abs(furnaceRim-.41)));
                }
                float altar=step(length(p-float2(170,149)),17);
                if(finale>.5){hard=1;flag*=float3(.46,.424,.406);}
                alb=lerp(alb,flag,hard);
                alb=lerp(alb,engraving*(.92+.24*grit.r),rosette);
                float shadow=shade41(wp,.15);
                #if defined(FIELD_BAKE)
                return float4(alb,shadow);
                #endif
                #endif
                float3 sky=lerp(float3(.507,.545,.59),float3(.276,.328,.456),_Dusk);
                #if defined(DUYE_FAST)
                float sun=(1-.84*shadow)*(.98+.39*(cloud.r-.5))*(1-.8*_Dusk);
                float3 lighting=sky*(1-.28*shadow)+float3(.61,.56,.49)*sun;
                float3 col=alb*lighting*.91;
                #else
                float2 relief=(lerp(baseSlope,slope,hard)-.5)*(1.26-.93*rosette);
                float3 arm=lerp(baseAO,rockAO,hard);
                float damp=smoothstep(.44,.7,cluster.a*.51+moss.x*.34+sand.g*.15)*saturate(arm.x+.18);
                float wet=saturate(.18+damp*.68+hard*(1-arm.g)*.5);
                float3 n=normalize(float3(relief.x,1,relief.y));
                float3 key=normalize(float3(-.73,1,.51));
                float nl=saturate(dot(key,n));
                float sun=(1-.84*shadow)*broad*(1-.8*_Dusk);
                float3 lighting=sky*(1-.28*shadow)+float3(.824,.749,.658)*nl*sun;
                if(finale>.5)lighting=float3(.57,.535,.529)*(.77+cloud.r*.39);
                float3 col=alb*(.52+.48*arm.x)*lighting*(.86+.26*drift);
                float gloss=pow(saturate(dot(normalize(eye+key),n)),36);
                float spec=gloss*wet*(.041+.31*sun);
                col+=float3(.86,.902,.934)*spec;
                col+=float3(.092,.121,.15)*damp*smoothstep(.36,.72,arm.r)*(.47+.67*slope.y);
                #endif
                col*=1-atlas.a*.59;
                float2 tide=float2(time*.29,-time*.89);
                float gorge=step(i.h,-.13)*step(abs(p.y-9),5.12);
                float wave=0;
                #if defined(DUYE_FAST)
                // On dry ground the wave term is zero-weighted, except in the closing
                // storm and final arena. Take derivatives before the divergent branch.
                float2 px=ddx(p)/192,py=ddy(p)/192;
                UNITY_BRANCH if(atlas.b>.001||gorge>.5||finale>.5||(_Storm.w>0&&length(p-_Storm.xy)-_Storm.z>-.31)){
                float2 flow=float2(.85,3.8),fine=float2(3.85,13.6);
                float4 waves=tex2Dgrad(_Dust,(p*flow+tide)/192,px*flow,py*flow);
                float4 current=tex2Dgrad(_Dust,(p*fine-tide*2.71)/192,px*fine,py*fine);
                #else
                float4 waves=field(p*float2(.85,3.8)+tide);
                #if defined(DUYE_BALANCED)
                float4 current=field(p*float2(3.85,13.6)-tide*2.71);
                #else
                float4 current=field(p*float2(.31,1.81)-tide*.62);
                #endif
                #endif
                wave=waves.x*.49+current.z*.37+sand.z*.14;
                float river=max(gorge,smoothstep(.087,.39,atlas.b+(wave-.5)*.17));
                float depth=smoothstep(.15,.92,atlas.b);
                #if defined(DUYE_FAST) || defined(DUYE_BALANCED)
                float3 riverbed=lerp(float3(.163,.218,.216),float3(.063,.123,.128),max(depth,gorge));
                float3 water=riverbed*(.61+wave*.71);
                float foam=smoothstep(.61,.83,wave);
                water+=float3(.21,.259,.286)*(.34*wave+.77*foam+.24*smoothstep(.68,.86,current.r));
                #else
                float2 curl=float2(p.x-.96*time,p.y+.31*sin(p.x*.7+time*.9));
                float rapids=field(curl*float2(3.7,9.6)).x*.63+field(curl*float2(6.6,15)).g*.37;
                float foam=field(curl*float2(1.7,4.3)).b*.62+rapids*.38;
                float turbulence=smoothstep(.51,.76,foam)*smoothstep(1.6,4.8,abs(p.y-9))*gorge;
                float3 riverbed=lerp(float3(.163,.218,.216),float3(.063,.123,.128),max(depth,gorge));
                float3 water=riverbed*(.61+wave*.71);
                float2 flowUV=(p+float2(-time*.67,.15*sin(p.x*.47+time)))*float2(.066,.18);
                float2 ripple=tex2D(_Pave_nor_gl,flowUV).xy+tex2D(_Barrens_nor_gl,flowUV*1.92-tide*.076).xy-1;
                float glimmer=pow(saturate(.74+ripple.x*.49+ripple.y*.17),9);
                water+=float3(.21,.259,.286)*(.19+.82*wave)*(.13+.58*glimmer+.87*turbulence+.31*foam);
                water+=float3(.316,.388,.416)*glimmer*smoothstep(.33,.72,rapids);
                water+=float3(.136,.151,.158)*(smoothstep(.67,.832,rapids)+.36*smoothstep(.61,.83,wave));
                water*=.8+.35*current.z;
                #endif
                col=lerp(col,water*(.73+.47*sun),river);
                #if defined(DUYE_FAST)
                }
                #endif
                #if defined(FIELD_READ) && defined(DUYE_FAST)
                // Drift is in [-.5,.5]. Only the volcanic quadrant can have live embers.
                UNITY_BRANCH if(p.x>46&&p.y>23&&finale<.5){
                    float4 cluster=tex2Dlod(_Dust,float4(p*.154/192,0,0));
                    float4 moss=tex2Dlod(_Dust,float4(p*.75/192,0,0));
                    float4 grit=tex2Dlod(_Dust,float4(p*13.78/192,0,0));
                    float w=dot(cluster.rg,float2(.26,.18))+moss.g*.32+sand.b*.16+grit.z*.08-.5;
                    float road=smoothstep(.15,.68,atlas.r+.85*w+(moss.r-.5)*.22);
                    float lava=smoothstep(75,173,p.x+56*w)*smoothstep(60,134,p.y+73*w);
                #endif
                    float heat=smoothstep(.66,.91,moss.a*.6+cluster.a*.29+sand.b*.11);
                    col+=float3(.5,.107,.019)*heat*(.75+.14*sin(time*2+p.x))*lava*(1-road);
                #if defined(FIELD_READ) && defined(DUYE_FAST)
                }
                #endif
                #if defined(DUYE_FAST)
                // Retain the arena boundary and hot coals without animating each slot or crack.
                UNITY_BRANCH if(finale>.5){
                    col=alb*float3(.56,.51,.5)*(1-.42*smoothstep(10,20,rad));
                    col+=float3(.124,.093,.049)*smoothstep(.49,.69,engraving.r)*rosette*.6;
                    col=lerp(col,float3(.041,.018,.024)+float3(.38,.09,.017)*wave,smoothstep(18.97,19.08,rad));
                    col+=float3(.25,.064,.02)*exp(-abs(rad-19)*.72);
                }
                #else
                UNITY_BRANCH if(finale>.5||altar>.5){
                    float2 a=lerp(p-float2(170,149),hub,finale);
                    float rr=length(a);
                    col=furnace(col,a,rr,moss.b*.51+drift*.49,.62+.61*grit.r,time);
                    if(finale>.5){
                        float3 well=float3(.041,.018,.024)+float3(.51,.118,.025)*pow(saturate(wave*1.36),6)*.75;
                        well+=float3(.59,.168,.029)*exp(-abs(rr-19)*.72);
                        col=lerp(col,well,smoothstep(18.97,19.08,rr));
                    }
                    col+=float3(.85,.206,.019)*scorch*smoothstep(.59,.74,broken*drift)*(.31+.47*wave);
                }
                col+=candles42(wp,n,eye,.57*wet)*(.17+.63*alb);
                UNITY_BRANCH if(finale>.5){
                   col*=.82+.27*moss.b;
                   float2 splitUV=hub*.63+cluster.xy*2.11+moss.zy*.48+sand.rb*.071;
                   float2 split=abs(frac(splitUV)-.5);
                   float fissure=abs(min(.5-max(split.x,split.y),(.76-split.x-split.y)*.707));
                   float fracture=exp(-fissure*48)*smoothstep(.552,.714,.47*cluster.g+.41*moss.g+.12*sand.b);
                   col+=float3(.53,.139,.043)*fracture*(.78+.22*sin(2.04*time+hub.y))*smoothstep(2.9,7.4,rad);
                   col+=float3(.124,.093,.049)*smoothstep(.49,.69,engraving.r)*rosette*(.38+.45*moss.g);
                   col+=float3(.14,.129,.117)*smoothstep(.49,.83,grit.r)*rosette*pow(saturate(slope.g+.15),3);
                   col+=float3(.11,.094,.085)*gloss*(.25+grit.x);
                   col*=1-.42*smoothstep(10,20,rad);
                   col+=float3(.023,.017,.013)*smoothstep(.42,.75,cloud.b);
                }
                #endif
                col=air42(col,wp,uv,cloud.b,_Dusk);
                UNITY_BRANCH if(_Storm.w>0){
                    float edge=length(p-_Storm.xy)-_Storm.z;
                    float density=smoothstep(-.3,2.1,edge)*_Storm.w;
                    col=lerp(col,float3(.121,.112,.242)+float3(.16,.217,.344)*wave,density*.73);
                    col+=float3(.373,.56,1)*_Storm.w*(.71*exp(-abs(edge)*7.7)+.23*exp(-abs(edge)*.57));
                }
                UNITY_BRANCH if(_Flare.w>0){
                    float2 flare=p-_Flare.xz;
                    col+=_Torch.rgb*_Flare.w*(col+.11)/(1+dot(flare,flare)*.28);
                }
                return float4(col,1);
            }
            ENDCG
        }
    }
}
