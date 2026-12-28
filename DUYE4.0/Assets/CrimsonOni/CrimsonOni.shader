Shader "Foundry/CrimsonOni"
{
    Properties
    {
        _Brocade ("Mask, hair and silk", 2D) = "white" {}
        _Forged ("Linen, leather and steel", 2D) = "gray" {}
        _Silk ("Cloud brocade", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Rim ("Rim", Range(0,1)) = 0.45
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            
            #pragma target 4.0
 #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
 #include "../Resources/PeninsulaSun.cginc"
 float _Wastes42;
            sampler2D _Brocade, _Forged, _Silk;
            float4 _Tint;
            float _Rim;
            struct App { float4 v:POSITION; float3 n:NORMAL; float4 paint:COLOR; float3 rest:TEXCOORD0; float3 atlas:TEXCOORD1; };
            struct Vary { float4 p:SV_POSITION; float3 world:TEXCOORD0; float3 n:TEXCOORD1; float4 paint:COLOR; float3 rest:TEXCOORD2; float3 atlas:TEXCOORD3; };
            Vary vert(App i)
            {
                Vary o;
                o.p=UnityObjectToClipPos(i.v);
                o.world=mul(unity_ObjectToWorld,i.v).xyz;
                o.n=UnityObjectToWorldNormal(i.n);
                o.atlas=i.atlas; o.paint=i.paint; o.rest=i.rest;
                return o;
            }
            float4 frag(Vary i):SV_Target
            {
                float3 n=normalize(i.n);
                float3 v=normalize(lerp(UnityWorldSpaceViewDir(i.world),UNITY_MATRIX_V[2].xyz,unity_OrthoParams.w));
                n*=dot(n,v)<0?-1:1;
                int tile=(int)round(i.atlas.x);
                float3 facet=normalize(cross(ddx(i.world),ddy(i.world)));
                if (dot(facet,v)<0) facet=-facet;
                if(tile==2 || tile>=9) n=normalize(lerp(n,facet,tile==2?.774:.27));
                float3 l=normalize(float3(.68,.97,.47));
                float3 k=normalize(float3(-.82,.38,-.63));
                float3 h=normalize(l+v);
                float metal=saturate(i.paint.a*1.35);
                float glint=saturate((i.paint.a-.9)*12);
                float3 base=i.paint.rgb*_Tint.rgb;
                float rim=pow(saturate(1-dot(n,v)),3);
                float3 sky=float3(.452,.426,.465)+.107*n.y;
                float3 key=smoothstep(-.23,1,dot(n,l))*float3(.63,.59,.5);
                float3 back=saturate(dot(n,k))*float3(.295,.292,.33);
                float shine=saturate(dot(n,h));
                float3 grain=floor(i.rest*490);
                float f=frac(52.982*frac(dot(grain,float3(.067,.00583,.0299))))-.5;
                float roughness=1+f*.125*saturate(2.4-length(fwidth(i.rest))*210);
                // Low-frequency dyed linen, anchored to reference coordinates to avoid motion shimmer.
                float3 pos=i.rest;
                float threads=sin(pos.x*588+pos.z*441+sin(pos.y*70)*2)*sin(pos.y*700);
                float variation=sin(70*pos.x+23*pos.y+16*pos.z)*sin(63*pos.z+22*pos.y);
                roughness+=(1-metal)*(.041*threads*saturate(1.8-length(fwidth(pos))*190)+.046*variation);
                float cloth=saturate((base.r-base.g*1.85)*6)*(1-metal);
                base*=1-cloth*float3(.064,.013,.027);
                base+=cloth*float3(.012,.019,.015);
                // Each island occupies one quadrant. Keep atlas coordinates inside padding on lower mips.

                if(tile>0){
                    float2 uv=i.atlas.yz;
                    float2 corner=float2((tile-1)%2,((tile-1)%4)/2);
                    float2 t=(corner+uv)*.5;
                    t.y=1-t.y;
                    float lod=clamp(log2(max(length(ddx(t)),length(ddy(t)))*1254),0,5);
                    float4 lookup=float4(t,0,lod);
                    float3 texel=tile<=4?tex2Dlod(_Brocade,lookup).rgb:tile<=8?tex2Dlod(_Forged,lookup).rgb:tex2Dlod(_Silk,lookup).rgb;
                    if (tile==1) {base=texel*1.2*(.7+base.r*.36);metal=.23;}
                    if (tile==2) {base=(texel*float3(.345,.342,.327)+float3(.556,.559,.55))*(.28+.842*base.r);metal=.025;roughness=lerp(1,roughness,.19);}
                    if (tile==3 || tile==4) {base=texel*float3(1.33,1.09,.97)*(.47+base.r*.98);metal=.046;}
                    if (tile==5) {base=texel*(.94+base.r*1.22)+.039;metal=.025;}
                    if (tile==6) {base=texel*1.45;metal=.73;}
                    if (tile==7) {base=texel*(.9+base.r)*float3(1.3,1.4,1.44);metal=.085;}
                    if (tile>=9) {base=texel*float3(1.186,1.32,1.27)*(.19+1.17*base.r);metal=.02+.32*smoothstep(.31,.72,texel.g);roughness=lerp(1,roughness,.49);}
                    if (tile==8) {base=texel*.93+base*.30+smoothstep(.76,.98,uv.y)*float3(.25,.24,.23);metal=.9;}
                }
                float3 c=base*(sky+key+back)*roughness;
                if(tile==2) c*=float3(1.023,1.009,.997);
                if(tile==5) c*=float3(1.21,1.16,1.12);
                c+=lerp(1,base,.53)*(.038*pow(shine,10)+metal*(.23*pow(shine,15)+.77*pow(shine,63)));
                c+=float3(.99,.86,.75)*rim*(_Rim*(.19+max(0,dot(n,k)))+.12*metal);
                c=lerp(c,float3(1.36,.69,.043),glint);
                if(_Wastes42>.5){
                    c=desat42(c,.73)*.93+float3(.162,.192,.231)*rim;
                    c+=candles42(i.world,n,v,.49)*(.14+.37*c);
                }
                return float4(c,1);
            }
            ENDCG
        }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 1 Comp NotEqual Pass Replace }
            CGPROGRAM
            #pragma target 3.0
  #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
  #include "../Resources/Footing42.cginc"
            float4 vert(float4 vertex:POSITION):SV_POSITION
            {
                float3 p=mul(unity_ObjectToWorld,vertex).xyz;
                p=foot42(p,float2(-.52,-.56),.006);
                return mul(UNITY_MATRIX_VP,float4(p,1));
            }
            float4 frag():SV_Target {return float4(.006,.006,.018,.47);}
            ENDCG
        }
    }
}
