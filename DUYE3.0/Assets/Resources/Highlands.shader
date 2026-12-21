Shader "Dusk/Highlands" {
 Properties { _MainTex("World atlas",2D)="white"{} }
 SubShader {Pass {
 ZTest Always ZWrite Off Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 #include "VigilLight.cginc"
 sampler2D _MainTex, _Salt, _Court, _Slate, _Nave, _Market, _Masonry;
 float4 _Yard;
 float _Blend;
 float4 _Quay;
 float4 _Place;
 float4 _Hour;
 struct App {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
 struct Pixel {float4 pos:SV_POSITION;float2 p:TEXCOORD0;float4 c:TEXCOORD1;float2 q:TEXCOORD2;};
 Pixel vert(App v){Pixel o;o.pos=UnityObjectToClipPos(v.vertex);o.p=v.uv;o.c=v.color;o.q=v.vertex.xy;return o;}
 float2 reflectTile(float2 p){return .008+.483*(1-abs(frac(p*.5)*2-1));}
 float hash(float2 p){return frac(sin(dot(p,float2(42.5,17.3)))*2361.45);}
 float clouds(float2 p){
   float2 a=floor(p),f=frac(p);f=f*f*(3-2*f);
   return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
 }
 float4 _ImpactLens;
 float4 frag(Pixel v):SV_Target{
   float2 p=v.p;
   if(_ImpactLens.w>0.001){
     float2 from=p-_ImpactLens.xy;
     float radial=max(.01,length(from));
     float d=(radial-_ImpactLens.z)*.065;
     p+=from/radial*(_ImpactLens.w*sin(2.9*d)*exp(-d*d));
   }
   float n=clouds(p*.009)*.32+clouds(p*.024)*.18+clouds(p*.004)*.50;
   float2 q=float2(p.x,-p.y);
   float2 tilt=float2(.88*q.x+.47*q.y,.88*q.y-.47*q.x);
   float3 field=tex2D(_MainTex,reflectTile(tilt/880+.03*n)+float2(0,.5)).rgb;
   float3 stone=tex2D(_MainTex,reflectTile(q/512+.022*n)+.5).rgb;
   float3 cliff=tex2D(_MainTex,reflectTile(q/641)+float2(.5,0)).rgb;
   float2 waves=float2(sin(q.y*.016+_Hour.x*1.4+n*3),cos(_Hour.x+q.x*.012));
   float3 water=tex2D(_MainTex,reflectTile(tilt/1040+.008*waves)).rgb;
   float coast=v.c.g+(n-.5)*.16;
   float high=v.c.b;
   float path=smoothstep(.22,.67,v.c.r+(n-.5)*.68+cliff.r*.10);
   field=lerp(field*float3(.72,.94,.98),field*float3(1.14,1,.85),smoothstep(.32,.95,high));
   float3 land=lerp(field,stone*float3(.89,.93,.96),path);
   float3 rock=cliff*float3(.78,.84,.92)*(.45+coast);
   // Local paintings share the world projection and receive moving light with the rest of the ground.
   float2 delta=p-_Place.xy;
   float2 uv=delta*float2(1,-1)/float2(3350,3410)+.5;
   float2 saltuv=(p-float2(-9880,11600))*float2(1,-1)/float2(2320,3420)+.5;
   float3 salt=tex2D(_Salt,saturate(saltuv)).rgb;
   float3 court=tex2D(_Court,saturate(uv)).rgb;
   float3 paving=tex2D(_Nave,reflectTile(q/1940+.01*n)*2).rgb;
   float2 ridgeUV=reflectTile(q/2130)*2;
   ridgeUV.x=.345+.62*ridgeUV.x;
   float3 ridge=tex2D(_Slate,ridgeUV).rgb;
   float pavingMask=smoothstep(.05,.92,v.c.r);
   land=lerp(land,paving,float(.62)*pavingMask);
   land=lerp(land,ridge,smoothstep(.29,.72,high)*(.84-.66*pavingMask));
   float lip=max(abs(uv.x-.5),abs(uv.y-.5));
   float waterlip=max(abs(saltuv.x-.5),abs(saltuv.y-.5));
   land=lerp(land,court,(1-smoothstep(.32,.49,lip))*_Place.z);
   land=lerp(land,salt,(1-smoothstep(.32,.49,waterlip))*.98);
   // Feather the market paving back into the river bank. Keep the bridge's approach intact.
   float2 yard=(p-_Quay.xy)/float2(2020,1940);
   float2 rim=abs(yard);
   float apron=max(max(rim.x,rim.y),.67*(rim.x+rim.y));
   float2 inset=yard*1.60/(1+1.2*length(yard));
   float3 market=tex2D(_Market,saturate(inset*float2(1,-1)+float2(.5,.518))).rgb;
   land=lerp(land,market*float3(.85,.92,.98),1-smoothstep(.315,.475,apron+(n-.5)*.086));
   land=lerp(land,paving*float3(1.18,1.2,1.28),_Hour.z*.77);
   // Local ground follows the height mesh. Feather into the road before the banks.
   if(_Blend>0){
     float2 local=(p-_Yard.xy)*float2(1,-1)/max(_Yard.z,1);
     float lipYard=length(local*float2(.92,1.14))+(n-.5)*.16;
     float influence=_Blend*(1-smoothstep(.52,.96,lipYard));
     float2 patchUV=local*.49+.5;
     float3 base=land;
     if(_Yard.w<1.5){ // reed causeway
       base=tex2D(_Salt,patchUV).rgb*float3(.83,.97,1.05);
     }else if(_Yard.w<2.5){ // high pass
       base=tex2D(_Slate,float2(.27+patchUV.x*.58,patchUV.y)).rgb*float3(.91,.91,.82);
     }else if(_Yard.w<3.5){ // cloister rosette
       base=tex2D(_Masonry,local*.40+float2(.655,.512)).rgb*float3(1.26,1.27,1.29);
     }else if(_Yard.w<4.5){ // soot and heated flagstones
       base=lerp(stone,paving,.34)*float3(.92,.76,.66)*(.68+n*.36);
     }else if(_Yard.w<5.5){ // crosswise quays
       float3 wet=tex2D(_Salt,patchUV.yx).rgb;
       base=lerp(wet,stone,.76*(1-smoothstep(.06,.58,abs(local.y))))*float3(.83,.91,.95);
     }else{
       base=lerp(tex2D(_Court,patchUV).rgb,paving,.66)*float3(.94,.88,.78);
     }
     land=lerp(land,base,influence*.87);
   }
   float3 sea=water*float3(.77,1.,.95)+float3(.03,.095,.08);
   sea=lerp(sea,float3(.38,.49,.56)+water*.27,saturate((high-.13)*4));
   sea+=float3(.28,.24,.15)*saturate((water.r-.4)*6)*(.65+.35*waves.y);
   float3 col=lerp(sea,rock,smoothstep(.17,.21,coast));
   col=lerp(col,land,smoothstep(.54,.62,coast));
   float sun=clouds(tilt*.0019+_Hour.x*.009)+.18*clouds(tilt*.008);
   col*=lerp(float3(.70,.79,.88),float3(1.14,1.06,.97),smoothstep(.18,.93,sun));
   col*=.47+v.c.a*.8;
   col=lerp(col,col*float3(.80,.87,1.05)+float3(.01,.028,.057),_Hour.y);
   col=lerp(col,col*float3(.46,.57,.78)+float3(.021,.026,.068),_Hour.z);
   // Late day warms the lit side of each cloud, while recesses cool before the bell.
   float dusk=_Hour.w*(1-_Hour.z);
   col*=lerp(float3(1,1,1),lerp(float3(.66,.68,.88),float3(1.19,.80,.53),smoothstep(.35,.62,sun)),dusk);
   if(_Blend>.01){
     float w=(1-smoothstep(.41,1.1,length((p-_Yard.xy)/_Yard.z)))*_Blend;
     float3 tint=_Yard.w<1.5?float3(.78,1.07,.98):_Yard.w<2.5?float3(1.05,.99,.91):
        _Yard.w<3.5?float3(1.04,1,1.1):_Yard.w<4.5?float3(1.10,.84,.73):
        _Yard.w<5.5?float3(.68,.92,1.12):float3(1.05,.99,.90);
     col*=lerp(float3(1,1,1),tint,w);
   }
   return float4(printed(col,v.q,0.),1);
 }
 ENDCG
 }}
}
