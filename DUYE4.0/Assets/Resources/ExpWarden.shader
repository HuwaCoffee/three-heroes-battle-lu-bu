Shader "Foundry/ExpWarden" {
 Properties {
 _Heat("Heat",Color)=(0,0,0,0)
 _Livery("Enamel",Color)=(0.26,0.31,0.36,1)
 _Filigree("Metal",Color)=(0.86,0.69,0.49,1)
 _Runes("Glow",Color)=(1,0.4,0.1,1)
 }
 SubShader {
 Pass {
 Cull Off
 CGPROGRAM
 #pragma target 4.0
 #pragma multi_compile_local _ DUYE_BALANCED
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "PeninsulaSun.cginc"
 float _Wastes42,_GreyHour;
 float4 _Heat, _Livery, _Filigree, _Runes;
 struct Vertex {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;};
 struct Data {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;};
 Data vert(Vertex v){
   Data o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);
   o.c=v.color;o.local=v.vertex.xyz;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;return o;
 }
 float4 frag(Data i):SV_Target{
   float3 n=normalize(i.n);
   float3 eye=normalize(float3(0,1,-lerp(.9004,_Cot42,_Wastes42))); n*=sign(dot(n,eye));
   float3 key=normalize(float3(-.72,.65,.45));
   float m=i.c.a;
   float3 b=i.c.rgb;
   if(m<.01)return float4(_Runes.rgb*1.68+_Heat.rgb,1);
   float wear=frac(52.982*frac(dot(floor(i.local.xy*190+i.local.z*8),float2(.06711,.005837))));
   if(m>.7) {
     float3 enamel=_Livery.rgb*(b.r*1.8+.47);
     float3 gilt=_Filigree.rgb*(b.r*.9+.47);
     b=lerp(enamel,gilt,smoothstep(.38,.66,b.r));
   }else if(m<.16)b=lerp(b,_Livery.rgb*.72,.75);
   float3 r=reflect(-eye,n);
   float nl=saturate(dot(n,key));
   float rim=pow(1-saturate(dot(n,eye)),3);
   float3 spec=float3(.7,.83,1)*(.29*smoothstep(.32,.5,r.y)+.47*pow(saturate(dot(r,normalize(float3(.6,.5,-.45)))),12))+
      float3(1,.89,.68)*(1.2*pow(saturate(dot(r,key)),14)+.43*pow(nl,6));
   float3 result=b*(float3(.49,.56,.73)*(.62+.38*n.y)+float3(1.1,1.02,.95)*nl)+spec*m*(.5+b)*(.83+wear*.27);
   result+=rim*(.15+m*.42)*lerp(_Runes.rgb,float3(1,.9,.76),nl);
   result*=.9+.17*wear;
   result*=smoothstep(-.24,.52,i.p.y)*.56+.44;
   if(_Wastes42>.5){
     result=desat42(result,.43)*float3(.855,.872,.899);
     result/=1+.32*max(0,result-.54);
     result+=candles42(i.p,n,eye,.52)*(.19+.42*b)+float3(.14,.163,.183)*rim;
   }
   return float4(result+_Heat.rgb*(.36+rim+nl*.5),1);
 }
 ENDCG
 }
 Pass {
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Stencil {Ref 1 Comp NotEqual Pass Replace}
  CGPROGRAM
  #pragma target 3.0
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  #include "Footing42.cginc"
  float4 vert(float4 v:POSITION):SV_POSITION{
   float3 p=mul(unity_ObjectToWorld,v).xyz;
   p=foot42(p,float2(.53,-.32),.017);
   return mul(UNITY_MATRIX_VP,float4(p,1));
  }
  float4 frag():SV_Target{return float4(.025,.016,.042,.48);}
  ENDCG
 }
 }
}
