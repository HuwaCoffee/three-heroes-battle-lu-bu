Shader "Foundry/Workshop"{
 Properties{
 _MainTex("Albedo",2D)="white"{}
 _BumpMap("Normals",2D)="bump"{}
 _Metal("Metal",2D)="black"{}
 _Spec("Spec",2D)="gray"{}
 _Glow("Emission",2D)="black"{}
 _Opacity("Cutout",2D)="white"{}
 _Eye("Sun",Float)=0
 }
 SubShader{
 Tags{"Queue"="AlphaTest" "RenderType"="TransparentCutout"}
 Pass{
 Cull Back
 CGPROGRAM
 #pragma target 4.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "PeninsulaSun.cginc"
 float _Wastes42;
 sampler2D _MainTex,_Metal,_BumpMap,_Spec,_Glow,_Opacity;
 float _Eye;
 struct P{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;float4 t:TEXCOORD2;float3 w:TEXCOORD3;};
 P vert(appdata_full v){
  P o;o.p=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;o.uv=v.texcoord;
  o.n=UnityObjectToWorldNormal(v.normal);o.t=float4(UnityObjectToWorldDir(v.tangent.xyz),v.tangent.w*unity_WorldTransformParams.w);return o;
 }
 float4 frag(P i):SV_Target{
  clip(tex2D(_Opacity,i.uv).r-.4);
  float3 b=tex2D(_MainTex,i.uv).rgb, nm=UnpackNormal(tex2D(_BumpMap,i.uv));
  float m=tex2D(_Metal,i.uv).r,s=tex2D(_Spec,i.uv).r,e=tex2D(_Glow,i.uv).r;
  float3 n=normalize(i.n*(.52+.48*nm.z)+.55*(nm.x*i.t.xyz+nm.y*cross(i.n,i.t.xyz)*i.t.w));
  float3 v=normalize(lerp(UnityWorldSpaceViewDir(i.w),UNITY_MATRIX_V[2].xyz,unity_OrthoParams.w));
  float3 l=normalize(float3(.63,.87,.61));
  float3 k=normalize(float3(-.7,.42,-.54));float3 h=normalize(l+v);
  float3 light=float3(.52,.56,.67)+saturate(dot(n,l))*.76*float3(1,.92,.8)+saturate(dot(n,k))*.29*float3(.51,.8,1);
  float rim=pow(1-saturate(dot(n,v)),3);
  float3 c=b*light+lerp(float3(1,.96,.9),b,m)*s*(.18*pow(saturate(dot(h,n)),10)+1.05*pow(saturate(dot(n,h)),55));
  c+=rim*float3(.4,.62,.93)*(.12+.55*saturate(dot(n,k)))+b*e*.82;
  c+=_Eye*float3(.97,.68,.23);
  if(_Wastes42>.5){
                    c=desat42(c,.73)*.93+float3(.162,.192,.231)*rim;
                    c+=candles42(i.w,n,v,.49)*(.14+.37*c);
                }
                return float4(c,1);
 }
 ENDCG
 }
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Stencil{ Ref 1 Comp NotEqual Pass Replace }
 CGPROGRAM
 #pragma target 3.0
  #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
  #include "Footing42.cginc"
 sampler2D _Opacity;
 struct P{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 P vert(appdata_base v){
  P o;float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;p=foot42(p,float2(-.52,-.56),.006);
  o.p=mul(UNITY_MATRIX_VP,float4(p,1));o.uv=v.texcoord;return o;
 }
 float4 frag(P i):SV_Target{clip(tex2D(_Opacity,i.uv).r-.4);return float4(.006,.006,.018,.47);}
 ENDCG
 }
 }
}
