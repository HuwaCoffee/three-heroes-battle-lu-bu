Shader "Mistbell/Stone"
{
    Properties {
        _Dust("Grain",2D)="gray"{}
        _Sun41("Sun",2D)="black"{}
        _Dusk("Dusk",Range(0,1))=0
        _Storm("Front",Vector)=(0,0,800,0)
        _Pilot("Pilot",Vector)=(-999,-999,0,0)
        _Second("Second",Vector)=(-999,-999,0,0)
        _Third("Third",Vector)=(-999,-999,0,0)
    }
    SubShader {
        Tags { "Queue"="Geometry-31" "RenderType"="Opaque" }
        CGINCLUDE
            #include "UnityCG.cginc"
            #include "PeninsulaSun.cginc"
            sampler2D _Dust;
            sampler2D _Face_Diffuse,_Face_nor_gl,_Face_arm;
            sampler2D _Mortar_Diffuse,_Mortar_nor_gl,_Mortar_arm;
            sampler2D _Grain_Diffuse,_Grain_nor_gl,_Grain_arm;
            float4 _Storm,_Pilot,_Second,_Third,_Flare,_Torch;
            float _Dusk;
            struct In {float4 p:POSITION;float4 c:COLOR;};
            struct Out {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float4 c:COLOR;float4 screen:TEXCOORD1;};
            Out vert(In v){
                Out o;o.pos=UnityObjectToClipPos(v.p);o.screen=ComputeScreenPos(o.pos);
                o.w=mul(unity_ObjectToWorld,v.p).xyz;o.c=v.c;return o;
            }
            float cutaway(float3 p,float3 pilot){
                float3 center=pilot.xzy;
                float dy=p.y-center.y;
                float3 tocam=_WorldSpaceCameraPos-center;
                float2 offset=lerp(tocam.xz/max(.1,tocam.y),float2(0,-_Cot42),unity_OrthoParams.w);
                float2 q=p.xz-center.xz-offset*(dy-1.04);
                return (1-smoothstep(2.6,8.4,dot(q,q)))*smoothstep(.21,.92,dy)*smoothstep(-.91,.08,center.z-p.z);
            }
            // Same projected X as cutaway. 2.901 slightly exceeds sqrt(8.4).
            bool canCut(float3 p,float4 pilot){
                float dy=p.y-pilot.z;
                return abs(p.x-pilot.x-pilot.w*(dy-1.04))<2.901 && p.z<pilot.y+.91 && dy>.21;
            }
        ENDCG
        // Resolve the visible samples before material work. The same projection in both
        // passes keeps the cutaway, leaf and cloth gaps open for the terrain behind them.
        Pass {
            Name "SceneryDepth"
            ColorMask 0
            Cull Off
            CGPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment depthFrag
            float4 depthFrag(Out i):SV_Target{
                float3 p=i.w;
                UNITY_BRANCH if(_Second.x!=-999||canCut(p,_Pilot)){
                    float cut=cutaway(p,_Pilot.xyz);
                    if(_Second.x!=-999)cut=max(cut,cutaway(p,_Second.xyz));
                    if(_Third.x!=-999)cut=max(cut,cutaway(p,_Third.xyz));
                    float dither=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))));
                    clip(1-cut*.986-dither);
                }

                float2 grainUV=(p.xz+p.y*float2(.39,1.04))*.095;
                float2 dustUV=(p.xz+.32*p.y)/192*4.3;
                float2 gx=ddx(grainUV),gy=ddy(grainUV),dx=ddx(dustUV),dy=ddy(dustUV);
                bool leaf=abs(i.c.a-.67)<.014,cloth=abs(i.c.a-.52)<.01;
                UNITY_BRANCH if(leaf||cloth){
                    float4 grit=tex2Dgrad(_Dust,grainUV,gx,gy);
                    float4 dust=tex2Dgrad(_Dust,dustUV,dx,dy);
                    if(leaf)clip(grit.x*.48+dust.r*.29+grit.b*.23-.334);
                    else clip(grit.b+dust.r*.4-.162);
                }
                return 0;
            }
            ENDCG
        }
        Pass {
            Name "ScenerySurface"
            ZTest Equal
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma target 4.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local_fragment _ DUYE_BALANCED DUYE_FAST
            float4 finishStone(float3 col,float3 p,float3 n,float2 screen,float vapor){
                UNITY_BRANCH if(_Flare.w>0){
                    float3 flash=_Flare.xyz-p;
                    col+=_Torch.rgb*_Flare.w*(.22+.52*saturate(dot(n,normalize(flash))))/(1+dot(flash,flash)*.41);
                }
                UNITY_BRANCH if(_Storm.w>0){
                    float edge=length(p.xz-_Storm.xy)-_Storm.z;
                    col=lerp(col,float3(.121,.129,.295),_Storm.w*.53*smoothstep(0,6,edge));
                }
                return float4(air42(col,p,screen,vapor,_Dusk),1);
            }
            #if defined(DUYE_FAST)
            float3 lightStone(float3 alb,float3 p,float3 n,float nl,float3 sky,float shadow,float cloud){
                float sun=(1-.79*shadow)*(.95+.43*(cloud-.5))*(1-.79*_Dusk);
                float3 col=alb*(sky*(.72+.28*n.y)*(1-.24*shadow)+float3(.75,.68,.566)*nl*sun);
                col*=lerp(.64,.91,saturate(p.y*.75+n.y*.52));
                if(p.z>285)col*=.58;
                return col;
            }
            #endif
            float4 frag(Out i):SV_Target{
                float3 p=i.w;
                float3 gn=normalize(cross(ddx(p),ddy(p)));
                float3 eye=normalize(lerp(_WorldSpaceCameraPos-p,float3(0,1,-_Cot42),unity_OrthoParams.w));
                gn*=sign(dot(gn,eye));
                float3 tint=i.c.rgb;
                float2 cloudUV=(p.xz+.32*p.y)/192;
                float4 fog=tex2D(_Dust,cloudUV*.19+float2(.00073,-.00034)*_Time.y);
                float4 grit=tex2D(_Dust,(p.xz+p.y*float2(.39,1.04))*.095);
                float4 dust=tex2D(_Dust,cloudUV*4.3);
                bool leaf=abs(i.c.a-.67)<.014;
                bool rock=abs(i.c.a-.78)<.015;
                bool wood=tint.r>tint.b*1.21&&tint.r>tint.g*1.09;
                bool banner=tint.b>1.41*tint.r||tint.r>1.91*tint.g;
                bool herb=tint.g>tint.r*1.09&&tint.g>tint.b*.94;
                float3 w=abs(gn);
                float3 u=w.y>max(w.x,w.z)?float3(1,0,0):(w.x>w.z?float3(0,0,1):float3(1,0,0));
                float3 v=w.y>max(w.x,w.z)?float3(0,0,1):float3(0,1,0);
                float2 coords=float2(dot(u,p),dot(v,p));
                float2 st=coords*(rock?.143:wood?.26:.224);
                float2 dx=ddx(st),dy=ddy(st);
                float3 tex;
                float3 key=normalize(float3(-.73,1,.51));
                #if defined(DUYE_FAST)
                float2 suv=(6*(p.xz+float2(.73,-.51)*p.y+float2(320,256))+.5)/3840;
                float shadow=step((p.y+5+.31)*11/255,tex2D(_Sun41,suv).r);
                #else
                float shadow=shade41(p,.31);
                #endif
                float3 sky=lerp(float3(.53,.606,.697),float3(.331,.395,.515),_Dusk);
                float needles=grit.x*.48+dust.r*.29+grit.b*.23;
                #if defined(DUYE_FAST)
                // Keep the colour grain on the pier and walls without normal or roughness maps.
                UNITY_BRANCH if(rock){
                    float grey=shadeGrey(tex2Dgrad(_Face_Diffuse,st,dx,dy).rgb);
                    float3 stoneColour=desat42(tint,.35)*float3(.90,.977,1.01)*max(.06,grey*3.07-.23);
                    float3 lit=lightStone(stoneColour,p,gn,saturate(dot(gn,key)),sky,shadow,fog.r);
                    return finishStone(lit,p,gn,i.screen.xy/i.screen.w,fog.b);
                }
                UNITY_BRANCH if(wood||herb||leaf)tex=tex2Dgrad(_Grain_Diffuse,st,dx,dy).rgb;
                else tex=tex2Dgrad(_Mortar_Diffuse,st,dx,dy).rgb;
                float3 n=gn;
                float nl=saturate(dot(n,key));
                float grey=shadeGrey(tex);
                float3 alb=desat42(tint,.35)*(wood?float3(.87,.82,.78)*max(.21,grey*3.15-.21):
                    (.40+1.3*grey));
                if(leaf||herb)alb=desat42(tint,.59)*float3(.75,.91,.79)*(.31+1.34*needles);
                else if(banner)alb=desat42(tint,.52)*(.48+grit.r*.48);
                float3 col=lightStone(alb,p,n,nl,sky,shadow,fog.r);
                #else
                float3 an,arm;
                UNITY_BRANCH if(rock){
                    float2 uvRock=float2(p.x+.37*p.z,p.y+.53*p.z)*.163;
                    tex=tex2Dgrad(_Face_Diffuse,uvRock,dx,dy).rgb;
                    tex*=.66+.83*tex2Dgrad(_Face_Diffuse,st,dx,dy).rgb;
                    an=tex2Dgrad(_Face_nor_gl,st,dx,dy).rgb;
                    arm=tex2Dgrad(_Face_arm,st,dx,dy).rgb;
                }else if(wood||herb||leaf){
                    tex=tex2Dgrad(_Grain_Diffuse,st,dx,dy).rgb;
                    an=tex2Dgrad(_Grain_nor_gl,st,dx,dy).rgb;
                    arm=tex2Dgrad(_Grain_arm,st,dx,dy).rgb;
                }else{
                    tex=tex2Dgrad(_Mortar_Diffuse,st,dx,dy).rgb;
                    an=tex2Dgrad(_Mortar_nor_gl,st,dx,dy).rgb;
                    arm=tex2Dgrad(_Mortar_arm,st,dx,dy).rgb;
                }
                if(rock)gn=normalize(lerp(gn,normalize(float3(.05,.96,-.29)),.17+.31*saturate(gn.y)));
                float3 n=normalize(gn+(u*(an.x-.5)+v*(an.y-.5))*(rock?2.65:wood?1.9:1.24));
                float nl=saturate(dot(n,key));
                float rim=1-saturate(dot(gn,eye));
                float broad=lerp(.61,1.26,smoothstep(.14,.89,fog.r*.65+fog.a*.35));
                float sun=(1-.79*shadow)*broad*(1-.79*_Dusk);
                float grey=shadeGrey(tex);
                float3 alb=desat42(tint,.31)*(.57+1.08*grey);
                if(rock){
                    float moss=smoothstep(.47,.75,dust.g*.44+fog.b*.34+grit.b*.22)*saturate(n.y+.18);
                    alb=desat42(tint,.09)*float3(.90,.977,1.01)*max(.06,grey*3.07-.23);
                    alb=lerp(alb,alb*float3(.62,.71,.43),moss);
                }else if(wood){
                    alb=desat42(tint,.37)*float3(.87,.82,.78)*max(.21,grey*3.15-.21);
                }else if(!leaf){
                    alb*=float3(.96,.975,1)*(.26+grey*1.86);
                }
                if(leaf||herb){
                    alb=desat42(tint,.59)*float3(.75,.91,.79)*(.31+1.34*needles);
                }else if(banner&&!rock){
                    alb=desat42(tint,.52)*(.43+grit.r*.23+dust.b*.29);
                }
                float cavity=lerp(.66,1,arm.r)*lerp(.57,1,smoothstep(.01,1.56,p.y));
                if(gn.y>.86)cavity=max(cavity,.87);
                float3 bounce=sky*(.72+.28*n.y)*(1-.24*shadow);
                float3 col=alb*(bounce+float3(.75,.68,.566)*nl*sun)*cavity;
                float spec=pow(saturate(dot(normalize(eye+key),n)),24)*(1-arm.g*.73);
                col+=float3(.44,.49,.51)*spec*sun;
                col+=float3(.115,.124,.127)*rim*rim*rim*(.31+.78*sun);
                col*=.84+.23*dust.b+.13*(grit.r-.5);
                if(p.z>285)col*=.58;
                col+=candles42(p,n,eye,.24)*(.12+.74*alb)*(.39+.61*cavity);
                #endif
                if(abs(i.c.a-.52)<.01){
                    float threads=.88+.17*grit.g+.08*sin(p.y*102);
                    col=desat42(tint,.66)*threads*(.43+.28*nl+.23*dust.r)+candles42(p,n,eye,0)*.21;
                }
                if(i.c.a<.1)col=lerp(col,desat42(tint,.93)*1.14,tint.r>.83?.93:.44);
                return finishStone(col,p,n,i.screen.xy/i.screen.w,fog.b);
            }
            ENDCG
        }
    }
}
