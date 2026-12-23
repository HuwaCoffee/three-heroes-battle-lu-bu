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
 float4 _CourtSun;
 float ring(float r, float d,float t,float aa){return 1-smoothstep(t,t+aa,abs(r-d));}
 // A solar dial embedded in the backdrop. Characters and shadows still occlude it.
 float3 horizon(float3 baseColor,float3 stone,float2 uv) {
  float2 pos=(uv-_CourtSun.xy)*float2(_ScreenParams.x/_ScreenParams.y,1)/_CourtSun.z;
  float radius=length(pos);
  float angle=atan2(pos.y,pos.x+.00001);
  float top=smoothstep(.17,.53,uv.y);
  float grain=dot(stone,float3(.29,.52,.19))-.47;
  float px=1.0/(_ScreenParams.y*_CourtSun.z);
  float edge=abs(radius-.79);
  float fog=(.76+grain*.68)*exp(-edge*3.8);
  float disk=1-smoothstep(.78,.792,radius);
  float3 bronze=float3(.96,.57,.19);
  float3 dusk=lerp(float3(.02,.026,.045),float3(.11,.052,.04),saturate(.75-uv.y));
  float3 col=baseColor*lerp(.54,.19,top)+dusk;
  col+=float3(.49,.115,.022)*fog*(.42+.54*top);
  col+=disk*float3(.18,.040,.010)*saturate(.82+grain*1.7+pos.y*.43);
  float lines=ring(radius,.79,.003,px)*.95+ring(radius,.812,.0002,px)*.64+ring(radius,.938,.0001,px)*.50;
  float a=angle+_Time.y*.014;
  float ticks=smoothstep(.91,.993,cos(a*96));
  float longMark=smoothstep(.969,.999,cos(a*24));
  lines+=ticks*smoothstep(.83,.845,radius)*(1-smoothstep(.857,.857+px,radius))*.7;
  lines+=longMark*ring(radius,.875,.046,px);
  float gem=abs(frac(angle*1.909859+.5)-.5)*.55+abs(radius-.94);
  lines+=ring(gem,.028,.001,px)*.86+(1-smoothstep(.006,.013,gem));
  lines+=ring(radius,1.005,.0001,px)*.29;
  float rays=pow(saturate(.5+.5*cos(angle*48)),14)*.28+pow(saturate(.5+.5*cos(angle*12)),35)*.52;
  lines+=rays*(1-smoothstep(.865,1.28,radius))*smoothstep(.78,.86,radius);
  col+=bronze*(lines*.55+exp(-edge*39)*.42+exp(-edge*12)*.13)*saturate(top*1.4);
  return col*float3(.96,.89,.82);
 }
 struct P{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;float4 screen:TEXCOORD2;};
 P vert(appdata_base v){P o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.w=mul(unity_ObjectToWorld,v.vertex).xyz;o.screen=ComputeScreenPos(o.p);return o;}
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
  if(_CourtSun.w>.5)c=horizon(c,s,i.screen.xy/i.screen.w);
  return float4(c,1);
 }
 ENDCG
 }
 }
}
