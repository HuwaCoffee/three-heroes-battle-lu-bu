Shader "Foundry/Steel" {
 Properties { _Heat("Heat",Color)=(0,0,0,0) }
 SubShader {
 Tags {"Queue"="Geometry"}
 Pass {
 Cull Off
 CGPROGRAM
 #pragma target 4.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "PeninsulaSun.cginc"
 float _Wastes42,_GreyHour;
 float4 _Heat;
 float4 _Flare;
 float4 _Torch;
 struct V {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;};
 struct F {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;};
 F vert(V v){
  F o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);o.c=v.color;o.local=v.vertex.xyz;
  o.p=mul(unity_ObjectToWorld,v.vertex).xyz;return o;
 }
 float4 frag(F i):SV_Target{
   float3 n=normalize(i.n);
   float3 eye=normalize(float3(0,1,-lerp(.9004,_Cot42,_Wastes42))); n*=sign(dot(n,eye));
   float3 key=normalize(float3(-.72,.65,.45));
   float3 r=reflect(-eye,n);
   float m=i.c.a;
   float nl=saturate(dot(n,key));
   float3 b=i.c.rgb;
   float grain=frac(52.982*frac(dot(floor(i.local.xyz*172),float3(.06711,.005837,.0173))));
   float3 result=b*(float3(.41,.48,.58)*(.68+.32*n.y)+float3(1.2,1.01,.8)*nl);
   float rim=pow(1-saturate(dot(n,eye)),3);
   float3 spec=float3(.65,.8,1)*(.31*smoothstep(.16,.23,r.y)+.35*pow(saturate(dot(r,normalize(float3(.6,.5,-.45)))),12))+
      float3(1,.89,.68)*(1.1*pow(saturate(dot(r,key)),14)+.47*pow(nl,6));
   result+=spec*m*(.52+b)*(.84+grain*.24);
   result+=rim*(.12+m*.42)*lerp(float3(.5,.65,.9),float3(1,.87,.56),nl);
   result*=.9+.17*grain;
   result*=smoothstep(-.24,.52,i.p.y)*.56+.44;
   if(_Wastes42>.5){
     result=desat42(result,.43)*float3(.855,.872,.899);
     result/=1+.32*max(0,result-.54);
     result+=candles42(i.p,n,eye,.52)*(.19+.42*b)+float3(.14,.163,.183)*rim;
   }
   float3 delta=_Flare.xyz-i.p;
   result+=_Torch.rgb*(.2+.8*saturate(dot(n,normalize(delta))))*_Flare.w/(1+dot(delta,delta)*.4);
   result+=_Heat.rgb*(.3+rim+nl*.6);
   if(m<.01)result=b*1.65+_Heat.rgb;
   return float4(result,1);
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
   p=foot42(p,float2(.66,-.42),.009);
   return mul(UNITY_MATRIX_VP,float4(p,1));
  }
  float4 frag():SV_Target{return float4(.025,.016,.042,.47);}
  ENDCG
 }
 }
}
