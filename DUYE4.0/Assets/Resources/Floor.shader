Shader "Foundry/Floor"{
 Properties { _MainTex("Floor",2D)="white"{} }
 SubShader{ Tags{"Queue"="Geometry-30"}
 Pass{Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _Flare,_Torch;
 float _Night;
 struct P{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;};
 P vert(appdata_base v){P o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.w=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
 float4 frag(P i):SV_Target{
  float3 s=tex2D(_MainTex,i.uv).rgb;
  float2 q=i.uv-.5;
  float e=1-smoothstep(.32,.68,length(q))*.49;
  float3 c=s*lerp(float3(.86,.89,.93),float3(.67,.56,.6),_Night)*e;
  float d=length(i.w.xz-_Flare.xz);
  c+=_Torch.rgb*_Flare.w*(s+.12)/(1+d*d*.28);
  float h=length(float2(abs(q.x)-.463,(q.y-.028)*.59));
  c+=float3(.62,.23,.035)*(.82+.12*sin(_Time.y*12)+.06*cos(_Time.y*27))/(1+h*h*1600);
  c+=float3(.25,.035,.008)*_Night*smoothstep(.2,.53,length(q));
  return float4(c,1);
 }
 ENDCG
 }
 }
}
