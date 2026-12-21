Shader "Dusk/Chamber" {
 Properties { _MainTex("Hall",2D)="white"{} }
 SubShader { Pass {
  Cull Off ZTest LEqual ZWrite On
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.5
  #include "UnityCG.cginc"
  sampler2D _MainTex;
  float4x4 _Pose[9];
  float _Lit,_Charge,_Clock;
  float3 _Radial,_Focus,_Hot;
  struct Vertex {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;float2 id:TEXCOORD0;float2 uv:TEXCOORD1;};
  struct Pixel {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float2 id:TEXCOORD2;float2 uv:TEXCOORD3;float3 rest:TEXCOORD4;};
  Pixel vert(Vertex v){
    Pixel f;f.rest=v.p.xyz;
    int joint=(int)v.id.x;
    if(joint<9){
      float4x4 bone=_Pose[clamp(joint,0,8)];
      v.p=mul(bone,v.p);v.n=mul((float3x3)bone,v.n);
    }
    f.p=mul(unity_ObjectToWorld,v.p).xyz;f.n=UnityObjectToWorldNormal(v.n);
    f.pos=UnityObjectToClipPos(v.p);f.c=v.c;f.id=v.id;f.uv=v.uv;return f;
  }
  float hash(float2 p){return frac(sin(dot(p,float2(157.7,73.53)))*1523.213);}
  float noise(float2 p){
    float2 h=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash(h),hash(h+float2(1,0)),f.x),lerp(hash(h+float2(0,1)),hash(h+1),f.x),f.y);
  }
  float3 floorColor(float2 p,float r){
    float a=atan2(p.x,-p.y);
    float2 uv=p*.004;
    float3 c=tex2D(_MainTex,float2(.139,.109)+abs(frac(uv)-.5)*float2(.4,.19)).rgb;
    float v=noise(p*.054)*.6+noise(p*.23)*.4;
    float steps=floor(r/61);
    float2 tile=float2(r/61,a*(12+steps*5)/6.283185+steps*.5);
    float2 seam=abs(frac(tile+.5)-.5);
    c=c*float3(.95,1.02,1.16)*(.79+v*.49)+float3(.029,.035,.061);
    c*=.83+.26*hash(floor(tile));
    c*=.63+.37*smoothstep(.002,.026,min(seam.x,seam.y));
    c*=.26+.74*smoothstep(112,224,r);
    float wave=cos(a*10);
    c+=float3(.39,.19,.065)*pow(saturate(wave*.5+.5),3)*smoothstep(330,506,r);
    float trim=min(abs(r-306),min(abs(r-192),abs(r-312)));
    c=lerp(c,float3(.50,.35,.18),1-smoothstep(.65,1.65,trim));
    float dist=sqrt(max(0,r*r+246*246-492*r*cos((frac(a/1.256637+.5)-.5)*1.256637)));
    c*=.23+.77*smoothstep(8,39,dist);
    float ring=min(length(p-_Focus.xz),length(p-_Hot.xz));
    c+=float3(.39,.23,.1)*exp(-ring*ring/1600);
    c*=.25+.75*smoothstep(5,32,dist);
    c+=float3(.51,.296,.11)*(1-smoothstep(.42,1.22,abs(ring-55)));
    c*=.75;
    return c;
  }
  float4 frag(Pixel f):SV_Target {
    int type=(int)round(f.id.x);float3 p=f.p;
    float r=length(p.xz);
    if(r>400&&type!=11)clip(.415-dot(p.xz,_Radial.xz)/r);
    float3 view=normalize(_WorldSpaceCameraPos-p);
    float3 n=normalize(f.n);
    if(dot(n,view)<0)n=-n;
    float3 c=f.c.rgb;
    if(type==10)return float4(tex2D(_MainTex,f.uv).rgb*float3(.68,.725,.81),1);
    if(type==11)return float4(floorColor(p.xz,r),1);
    if(type==17){
        c=tex2D(_MainTex,f.uv).rgb;
        float shadow=length(p.xz-float2(94,-32));
        c*=.46+.54*smoothstep(9,37,shadow);
        c+=float3(.54,.23,.028)*exp(-length(p.xz-float2(-91,68))*.034);
        c+=float3(.54,.22,.08)*exp(-r*.036);
        return float4(c*float3(.69,.63,.58),1);
    }
    if(type==14)return float4(c*1.27,1);
    float3 key=normalize(float3(-.63,.83,-.52));
    if(type<9)key=normalize(view+float3(-.61,.68,.04));
    int m=(int)round(f.id.y);
    float metal=(type==13||(type<9&&(m<=5||m==13||m==14||m==16||m==22||m==23||m==24||m==25)))?1:0;
    float h=saturate(dot(n,normalize(key+view)));
    float rim=pow(1-saturate(dot(view,n)),3);
    float diffuse=.42+.64*saturate(dot(n,key))+.12*n.y;
    float3 spec=lerp(float3(.12,.105,.095),float3(.76,.68,.56),metal)*pow(h,lerp(13,41,metal));
    float3 fill=float3(.27,.32,.44)*pow(saturate(dot(n,normalize(float3(.55,.41,.6)))),3);
    if(type<9){
      // Use bind-pose coordinates so that the brush strokes stay on the armour as the rig moves.
      float2 paper=f.rest.xy+float2(.46,-.52)*f.rest.z;
      float grit=noise(paper*1.44);
      float flakes=noise(paper*float2(.41,.62));
      float grain=noise(paper*float2(.15,.91));
      float3 fillKey=normalize(float3(.44,.86,.58));
      float3 back=normalize(float3(-p.x,158.-p.y,-p.z));
      float3 window=normalize(back+float3(.38,.47,-.21));
      float d=saturate(dot(n,key)*.62+.4+(flakes-.5)*.08);
      float3 shade=float3(.27,.318,.425),lit=float3(1.127,1.019,.895);
      float3 base=lerp(dot(c,float3(.31,.56,.13)).xxx,c,.91);
      float age=.34*grain+.38*flakes+.28*grit;
      float3 col=base*lerp(shade,lit,d*d)*(.81+age*.34);
      float3 reflectV=reflect(-view,n);
      float sky=smoothstep(.02,.54,reflectV.y);
      float streak=pow(saturate(1.-abs(reflectV.y-.67-.051*flakes)*3.),3.);
      float warm=pow(saturate(dot(n,back)),2.6);
      float blue=pow(saturate(dot(n,window)),3.3);
      float shine=pow(saturate(h+.039*(grit-.52)),54.);
      float engraving=saturate(1.-abs(frac((paper.y+.039*paper.x)*1.038)-.47)*18.);
      float scratches=pow(saturate(noise(paper*float2(.095,1.28))),8.);
      col+=float3(.87,.73,.55)*(.37+.64*age)*shine*(.08+.45*metal);
      col+=metal*(float3(.161,.192,.232)*(sky-.31)+float3(.235,.236,.265)*streak)*(.48+age);
      col+=metal*(.17*scratches+.029*engraving)*float3(1.,.81,.51);
      col+=float3(.89,.45,.15)*(warm*(.22+rim*.61))*(.88+.19*noise(float2(_Clock*2.,2.)));
      col+=float3(.54,.67,.92)*blue*(.24+.67*rim);
      col+=rim*float3(.104,.119,.162)+.027*(grit-.5);
      if(m==21){
          float2 mail=paper*float2(1.2,1.63);
          mail.x+=.5*floor(mail.y);
          float r0=length(frac(mail)-.5);
          col*=.48+.79*smoothstep(.24,.32,r0);
      }
      if(m==16)col=lerp(col,float3(1.,.88,.59),.53);
      if(m==33)col+=float3(.18,.5,.74)*(.61+.58*_Charge);
      if(m==14)col+=float3(.11,.28,.47)*_Charge;
      col*=.28+.72*_Lit;
      col*=1.-.089*metal;
      col*=.54+.46*smoothstep(0,32,p.y);
      return float4(col+float3(.012,.014,.021),1);
    }
    if(type==13&&p.y<2&&r<300&&length(p.xz-_Focus.xz)<63)return float4(1,.84,.49,1);
    float2 grain=p.xz+float2(.78,.41)*p.y;
    if(type==12)c*=.8+.35*noise(grain*float2(.14,.34));
    if(type==15)c*=.69+.57*noise(grain*.076)+.16*noise(grain*.39);
    float fire=(.89+.09*sin(_Clock*4+floor(p.x*.03)))*saturate(1-abs(p.y-43)/110);
    float3 col=c*(diffuse+fill)+spec*.35;
    if(type==13||type==16)col*=.84+.25*noise(grain*.56);
    if(type==18)col+=float3(.15,.067,.03);
    if(type==16&&p.y<1)col=c*(.43+.23*noise(p.xz*.05));
    if(r>398)col=col*.72+fire*float3(.147,.073,.013);
    if(type==16)col*=.76+.22*cos((p.x+p.z)*.5);
    if(type==13)col+=float3(.19,.102,.043)*(.55+.45*cos(p.x*.055));
    return float4(col*float3(.78,.77,.81),1);
  }
  ENDCG
 }
 Pass {
  Blend One One ZWrite Off ZTest LEqual Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  float3 _Radial;float _Clock;
  struct V {float4 p:POSITION;float2 uv:TEXCOORD0;};
  struct F {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float intensity:TEXCOORD1;};
  F vert(V v){
    F f;f.uv=v.uv;
    float4 eye=mul(UNITY_MATRIX_MV,v.p);
    float r=length(v.p.xz);
    float phase=_Clock*5+v.p.x*.68+v.p.z*.3;
    f.intensity=.82+.12*sin(phase)+.055*cos(phase*2.7);
    if(r>400&&dot(v.p.xz,_Radial.xz)>r*.415)f.intensity=0;
    eye.xy+=v.uv*(.9+.12*sin(phase))*(r>400?45:31);eye.z+=4;
    f.p=mul(UNITY_MATRIX_P,eye);return f;
  }
  float4 frag(F f):SV_Target {
    float q=length(f.uv);
    float l=(exp(-q*6)*.72+exp(-q*17)*.78)*saturate(1-q);
    return float4(float3(1,.49,.16)*l*f.intensity,0);
  }
  ENDCG
 }
 Pass {
  Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off ZTest LEqual
  Stencil { Ref 1 Comp NotEqual Pass Replace }
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.5
  #include "UnityCG.cginc"
  float4x4 _Pose[9];
  struct V {float4 p:POSITION;float2 id:TEXCOORD0;};
  struct F {float4 pos:SV_POSITION;float h:TEXCOORD0;};
  F vert(V v){
    F f;
    float3 sole=mul(unity_ObjectToWorld,mul(_Pose[clamp((int)v.id.x,0,8)],v.p)).xyz;
    f.h=saturate(sole.y/145.);
    sole.xz+=normalize(sole.xz+float2(.1,.1))*(sole.y*.39);
    sole.y=1.34;
    f.pos=UnityWorldToClipPos(sole);return f;
  }
  fixed4 frag(F f):SV_Target{return fixed4(.032,.024,.042,.46-f.h*.22);}
  ENDCG
 }
 }
}
