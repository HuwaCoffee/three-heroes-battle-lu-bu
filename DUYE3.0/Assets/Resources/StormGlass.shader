Shader "Dusk/StormGlass" {
SubShader{
 Cull Off ZWrite Off ZTest Always
 Blend One OneMinusSrcAlpha
 CGINCLUDE
 #include "UnityCG.cginc"
 struct Input {float4 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float3 motion:TEXCOORD1;};
 struct Pixel {float4 p:SV_POSITION; float4 c:COLOR;float2 uv:TEXCOORD0;float3 m:TEXCOORD1;};
 Pixel vert(Input i){Pixel o;o.p=UnityObjectToClipPos(i.p);o.c=i.c;o.uv=i.uv;o.m=i.motion;return o;}
 float hsh(float2 p){float3 x=frac(p.xyx*float3(.1031,.103,.0973));x+=dot(x,x.yzx+33.33);return frac((x.x+x.y)*x.z);}
 float grain(float2 q){
  float2 i=floor(q),f=frac(q);f=f*f*(3.-2.*f);
  return lerp(lerp(hsh(i),hsh(i+float2(1,0)),f.x),lerp(hsh(i+float2(0,1)),hsh(i+1.),f.x),f.y);
 }
 float flare(float d,float k){d*=k;return rcp(1.+d*d);}
 float4 sigil(Pixel i):SV_Target{
  float2 p=i.uv;float r=length(p);
  float t=i.m.x,w=i.m.y,seal=i.m.z;
  float a=atan2(p.y,p.x+.00001),s=a+t*.29;
  float f=grain(p*12.+t*1.21)*.64+grain(p*37.-t*2.)*.36;
  float surf=.015*sin(12.*a-t*3.)+.009*sin(33.*a+t*4.)+.075*(f-.5);
  float wave=r-w+surf;
  float pulse=(.67+.33*cos(a*9.+t*7.))*(.62+.75*f);
  float l=flare(wave,85.)+flare(wave+.048,134.)*.54+flare(wave+.17,128.)*.27;
  float burn=flare(wave,12.)*.56+flare(wave,25.)*.38;
  float inner=smoothstep(0.,.16,w-r)*(.39+.51*f);
  float f0=1.-smoothstep(.65,1.13,r);
  float rays=pow(saturate(.5+.5*cos(14.*a+.23*sin(a*5)+r*3.)),14.)*.46;
  float core=flare(r,7.)*(1.-smoothstep(.015,.27,t));
  float3 C=i.c.rgb;
  float3 col=C*(burn*pulse+core*2.3+(rays+f*.26)*inner)+lerp(C,1.,.57)*l*pulse;
  float alpha=inner*.36+burn*.34;
  if(seal<-.5){
    if(seal<-1.5){
      float sector=abs(frac(a*1.9098593+.5)-.5);
      float teeth=r-.85*w+.39*sector+.027*(f-.5);
      float spikes=flare(teeth,112.)+flare(teeth-.056,127.)*.5;
      col=col*.51+C*(spikes+.41*flare(teeth,19.))+.58*spikes;
    }else{
      float staff=0;
      for(int j=0;j<4;j++)staff+=flare(r-w+.051*j+.047*sin(5*a+t*11.+.31*j),112.);
      col=C*(staff*.81+flare(r-w+.08,8.)*.37+inner*.29)+float3(.72,.61,.37)*staff*.33;
      alpha=inner*.18+staff*.15;
    }
  }
  if(seal>.0){
    float tooth=abs(frac(s*3.8197186+.5)-.5);
    float sig=abs(frac(s*1.9098593+.5)-.5);
    float d=abs(r-.905)+tooth*.245;
    float rings=flare(r-.997,196.)+.64*flare(r-.811,203.)+.41*flare(r-.772,280.);
    float detail=flare(d-.052,172.)+.9*flare(d,59.)+
         (1.-smoothstep(.012,.043,sig))*smoothstep(.74,.83,r)*(1.-smoothstep(.945,1.,r));
    float rose=abs(r-(.23+.53*pow(abs(cos(4.*s)),3.)));
    float star=(flare(rose,91.)+.38*flare(r-.55,127.))*(.41+.33*f);
    float bright=rings+detail+star;
    col=col*(1.-seal)+seal*(C*(flare(r-.87,8.)*.27+star*.79+f0*.13*f)+
        float3(.99,.72,.37)*(detail*.83+rings*.62)+lerp(C,1.,.58)*bright*.31);
    alpha=lerp(alpha,f0*.39+.24*bright,seal);
  }
  float power=i.c.a;
  float feather=1.-smoothstep(1.08,1.27,r);
  return float4(col*power*feather,saturate(alpha*power*feather));
 }
 float4 silk(Pixel i):SV_Target{
  float u=i.uv.x,v=i.uv.y,t=i.m.x;
  float f=grain(float2(17.*u-3.*t,v*5.))+grain(float2(u*33.-7.*t,v*13.))*.42;
  float ridge=v-.75-.095*(f-.64);
  float fil=flare(ridge,24.)+.42*flare(ridge+.19,46.);
  float edge=smoothstep(.05,.37,v+f*.24-.12)*(1.-smoothstep(.78,1.01,v));
  float a=edge*(.31+.64*f);
  float3 dye=i.c.rgb;
  float3 col=dye*(a+.63*flare(ridge,5.6))+lerp(dye,1.,.81)*fil*1.23;
  return float4(col*i.c.a,saturate(i.c.a*(a*.63+fil*.23)));
 }
 float4 light(Pixel i):SV_Target{
  float d=abs(i.uv.y),f=1.-smoothstep(.8,1.,d);
  float a=i.c.a*f;
  float3 dye=i.c.rgb;
  return float4((dye*(.52*flare(d,2.8)+.67*flare(d,8.))+float3(.89,.96,1)*flare(d,25.))*a,0);
 }
 ENDCG
 Pass {CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment sigil
 ENDCG
 }
 Pass {CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment silk
 ENDCG
 }
 Pass {CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment light
 ENDCG
 }
}
}
