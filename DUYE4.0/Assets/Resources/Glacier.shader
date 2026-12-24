Shader "Foundry/Glacier" {
 SubShader {
  Tags { "Queue"="Geometry-10" "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float _IceTime,_Thaw;
   struct IceV {float4 pos:SV_POSITION;float3 local:TEXCOORD0;float3 normal:TEXCOORD1;float2 face:TEXCOORD2;};
   IceV vert(appdata_base i){
     IceV o;
     float3 p=mul(unity_ObjectToWorld,i.vertex).xyz;
     // Pack depth close to the court along each orthographic ray. Keep the faceted
     // silhouette and self-occlusion while allowing low enemy telegraphs above it.
     float3 eye=UNITY_MATRIX_V[2].xyz;
     p-=eye*max(0,p.y-.010)*.994/max(.1,eye.y);
     o.pos=mul(UNITY_MATRIX_VP,float4(p,1));
     o.local=i.vertex.xyz;o.normal=i.normal;o.face=i.texcoord.xy;
     return o;
   }
   float2 h(float2 p){
     float3 q=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
     q+=dot(q,q.yzx+33.33);
     return frac((q.xx+q.yz)*q.zy);
   }
   float noise(float2 uv){
     float2 p=floor(uv),f=frac(uv);f=f*f*(3-2*f);
     return lerp(lerp(h(p).x,h(p+float2(1,0)).x,f.x),
         lerp(h(p+float2(0,1)).x,h(p+1).x,f.x),f.y);
   }
   float cracks(float2 p){
     float2 cell=floor(p),q=frac(p);
     float a=4,b=4;
     [unroll] for(int z=-1;z<=1;z++){
       [unroll] for(int x=-1;x<=1;x++){
         float2 o=float2(x,z),delta=o+.13+.74*h(cell+o)-q;
         float d=dot(delta,delta);b=min(b,max(a,d));a=min(a,d);
       }
     }
     return sqrt(b)-sqrt(a);
   }
   float4 frag(IceV i):SV_Target{
     float3 p=i.local;
     float2 uv=p.xz+float2(.36,-.69)*p.y;
     float grain=noise(uv*18)*.42+noise(uv*37)*.22+noise(uv*5.3)*.36;
     float haze=noise(uv*1.67)+.45*noise(uv*3.1+float2(0,.22)*_IceTime);
     float radial=length(p.xz)/3;
     float frost=saturate((grain-.28)*1.38);
     float flash=1-smoothstep(0,.38,abs(_IceTime-.44));
     float3 white=float3(.83,.973,1);
     float3 c;
     if(i.face.x<.5){
        float ridge=cracks(uv*1.64+grain*.086);
        float fissure=(1-smoothstep(.003,.04,ridge))*smoothstep(.19,.97,radial);
        float edge=smoothstep(.67,1.03,radial+grain*.081);
        c=lerp(float3(.05,.12,.245),float3(.32,.53,.72),saturate(haze*.63+frost*.44));
        c+=float3(.10,.14,.23)*edge;
        c=lerp(c,white,.38*frost*edge);
        c+=float3(.24,.39,.42)*fissure*(.62+flash+2*_Thaw);
        c+=float3(.04,.10,.13)*pow(saturate(1-abs(radial-.79)*5),2);
        c+=float3(.09,.25,.35)*(1-smoothstep(.02,.1,abs(radial-frac(_IceTime*.52))));
     }else{
        float3 n=normalize(i.normal);
        n*=dot(n,float3(0,.74,-.67))<0?-1:1;
        float lit=.52+.48*dot(n,normalize(float3(-.56,.75,-.4)));
        float tip=saturate((p.y-.15)/1.76);
        float band=saturate(.42*i.face.y+.26*lit+.45*tip+.20*grain-.125);
        c=lerp(float3(.026,.062,.175),float3(.23,.47,.79),saturate(band*1.26));
        c=lerp(c,white,smoothstep(.56,1.07,band)*.88);
        float vein=noise(float2((p.x+p.z)*13,p.y*1.3));
        c+=float3(.18,.31,.36)*smoothstep(.60,.93,vein)*(.3+tip);
        c+=float3(.18,.24,.32)*smoothstep(.72,1.0,i.face.y)*lit;
        if(i.face.x<1.5)c=lerp(c,float3(.54,.83,.99),pow(saturate(p.y),6.0)*.78);
        c*=.36+.64*smoothstep(0,.91,p.y);
     }
     c+=float3(.16,.29,.33)*(flash*.72+sin(_Thaw*3.14159)*.76);
     return float4(c,1);
   }
   ENDCG
  }
 }
}
