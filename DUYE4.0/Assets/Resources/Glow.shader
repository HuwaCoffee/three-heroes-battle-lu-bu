Shader "Foundry/Glow" {
 SubShader { Tags { "Queue"="Transparent+5" }
 Pass { ZWrite Off Cull Off Blend SrcAlpha One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct F{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
 F vert(appdata_full v){F f; f.p=UnityObjectToClipPos(v.vertex);f.c=v.color;f.uv=v.texcoord.xy;return f;}
 float hash21(float2 p){
    float3 q=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
    q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
 }
 float ns(float2 p){
    float2 b=floor(p),k=frac(p);k=k*k*(3-2*k);
    return lerp(lerp(hash21(b),hash21(b+float2(1,0)),k.x),lerp(hash21(b+float2(0,1)),hash21(b+1),k.x),k.y);
 }
 float4 frag(F f):SV_Target{
   float2 uv=f.uv;
   if(uv.x>2){
    float2 p=float2(uv.x-4,uv.y);
    float2 t=p*float2(4,2.5)+float2(.43,-2.7)*_Time.y;
    float n=ns(t)*.56+ns(t*2.7)*.31+ns(t*6.8)*.19;
    float v=saturate(1-abs(p.x+(n-.5)*.82));
    float power=saturate(v*1.36+(n-.55)*1.9-.32-abs(p.y)*.73)*saturate((1-abs(p.y))*5);
    return float4(f.c.rgb*float3(1,.45+power*.72,.32+power*1.5),f.c.a*power*power);
   }
   float w=saturate(1-dot(uv,uv));return float4(f.c.rgb,f.c.a*w*w);
 }
 ENDCG
 }
 }
}
