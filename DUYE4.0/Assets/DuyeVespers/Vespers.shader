Shader "DUYE/Vespers" {
 Properties {
  _Tint("Base tint",Color)=(1,1,1,1)
  _Wear("Patina",Range(0,1))=0.43
  _Glint("Edge light",Range(0,2))=0.82
 }
 SubShader {
  Tags {"Queue"="Geometry" "RenderType"="Opaque"}
  Pass {
   Cull Off
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex project
   #pragma fragment illuminate
   #include "UnityCG.cginc"
   float4 _Tint;
   float _Wear, _Glint;
   struct Point {float4 pos:POSITION;float3 normal:NORMAL;float4 color:COLOR;float3 bind:TEXCOORD1;};
   struct Vary {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 bind:TEXCOORD1;float4 albedo:COLOR;};
   Vary project(Point v) {
    Vary o;
    o.pos=UnityObjectToClipPos(v.pos);
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.bind=v.bind;
    o.albedo=v.color;
    return o;
   }
   float grain(float3 x) {
    x=frac(x*float3(.117,.103,.137));
    x+=dot(x,x.zxy+31.45);
    return frac(x.x*x.y+x.z);
   }
   float cloudy(float3 q) {
    float3 cell=floor(q);
    float3 f=frac(q);
    f=f*f*(3-2*f);
    float4 n=float4(grain(cell),grain(cell+float3(1,0,0)),grain(cell+float3(0,1,0)),grain(cell+float3(1,1,0)));
    cell.z+=1;
    n=lerp(n,float4(grain(cell),grain(cell+float3(1,0,0)),grain(cell+float3(0,1,0)),grain(cell+float3(1,1,0))),f.z);
    return lerp(lerp(n.x,n.y,f.x),lerp(n.z,n.w,f.x),f.y);
   }
   float4 illuminate(Vary v):SV_Target {
    float3 view=normalize(UNITY_MATRIX_V[2].xyz);
    float3 n=normalize(v.normal+1e-6);
    n*=dot(view,n)<0?-1:1;
    float3 p=v.bind;
    float m=v.albedo.a;
    float thread=sin(932*p.y+sin(p.x*134)+p.z*71)*sin(p.x*740+p.z*636);
    float marks=.65*cloudy(p*33)+.35*cloudy(p*124)-.5;
    float patina=1+_Wear*(marks*.91+(grain(floor(p*589))-.5)*.32+.115*thread*(1-m));
    float3 key=normalize(float3(.44,.76,-.49));
    float3 back=normalize(float3(-.63,.49,.64));
    float nl=saturate(.18+.82*dot(key,n)), wrap=saturate(dot(n,back));
    float edge=pow(1-saturate(dot(n,view)),3);
    float3 tint=v.albedo.rgb*patina;
    float3 light=tint*(float3(.45,.46,.53)+nl*float3(.72,.63,.53)+.22*wrap);
    float3 halfway=normalize(key+view);
    float gloss=pow(saturate(dot(n,halfway)),17+65*m);
    light+=lerp(float3(.065,.06,.06),tint+.21,m)*(.54*gloss+.42*m*pow(nl,11));
    light+=_Glint*(.19+.43*m)*(float3(.61,.76,1)*edge*(.25+wrap)+float3(.94,.77,.54)*pow(wrap,7));
    light*=.83+.17*saturate(p.y*1.44);
    #ifndef UNITY_COLORSPACE_GAMMA
    light=GammaToLinearSpace(light);
    #endif
    return float4(light*_Tint.rgb,1);
   }
   ENDCG
  }
 }
}
