// Baked sun occlusion, local iron braziers and drifting breaks in the cloud.
sampler2D _Sun41;
float4 _Embers42[12];
float _Cot42;
float shade41(float3 p,float bias){
    float2 texel=1.0/3840.0;
    float2 uv=(6*(p.xz+float2(.73,-.51)*p.y+float2(320,256))+.5)*texel;
    float hh=((p.y+5+bias)*11)/255;
    #if defined(DUYE_FAST) || defined(DUYE_BALANCED)
    // Filter the four comparisons, never the baked heights across a silhouette.
    float2 f=frac(uv*3840-.5);
    float2 baseUV=uv-f*texel;
    float4 taps=step(hh,float4(tex2D(_Sun41,baseUV).r,
                               tex2D(_Sun41,baseUV+float2(texel.x,0)).r,
                               tex2D(_Sun41,baseUV+float2(0,texel.y)).r,
                               tex2D(_Sun41,baseUV+texel).r));
    return lerp(lerp(taps.x,taps.y,f.x),lerp(taps.z,taps.w,f.x),f.y);
    #else
    float s=0;
    [unroll]for(int i=-1;i<=1;i++){
        [unroll]for(int j=-1;j<=1;j++)
            s+=step(hh,tex2D(_Sun41,uv+float2(i,j)*texel).r);
    }
    return s*.11111;
    #endif
}
float shadeGrey(float3 v){return dot(v,float3(.26,.62,.12));}
float3 desat42(float3 v,float s){return lerp(shadeGrey(v).xxx,v,s);}
float3 candles42(float3 p,float3 n,float3 eye,float sheen){
    #if defined(DUYE_FAST)
    return 0;
    #else
    #if defined(DUYE_BALANCED)
    const int count=4;
    #else
    const int count=12;
    #endif
    float light=0,shine=0;
    [unroll]for(int k=0;k<count;k++){
        float4 fire=_Embers42[k];
        float3 delta=fire.xyz-p;
        float dd=dot(delta,delta)+.08;
        float a=fire.w*saturate(1-dd*.009)/(1+dd*.32);
        float3 l=delta*rsqrt(dd);
        light+=a*(.35+.65*saturate(dot(l,n)));
        float reflection=saturate(dot(reflect(-eye,n),l));
        float spec=reflection*reflection;spec*=spec;spec*=spec;spec*=spec;
        shine+=a*spec;
    }
    light=light/(1+.43*light);
    return float3(1,.456,.21)*light+float3(1,.66,.38)*shine*sheen*3;
    #endif
}
sampler2D _HazeFalloff;
float3 air42(float3 c,float3 p,float2 uv,float vapor,float night){
    #if defined(DUYE_FAST)
    float3 falloff=tex2D(_HazeFalloff,uv).rgb;
    float haze=falloff.x/3+falloff.y*.5*vapor;
    #else
    float2 d=uv-.5;
    float m=dot(d,d);
    float haze=smoothstep(.05,.52,m)*(.19+.23*vapor);
    haze+=smoothstep(.55,1,uv.y)*(.09+.18*vapor);
    #endif
    haze+=.16*saturate(-p.y*.34)*vapor;
    float3 fog=lerp(float3(.34,.391,.425),float3(.19,.221,.274),night);
    if(p.z>285)fog=float3(.23,.17,.159);
    c=lerp(max(c,0),fog,saturate(haze));
    #if defined(DUYE_FAST)
    c*=falloff.z;
    #else
    c*=1-.54*smoothstep(.04,.59,m);
    #endif
    return max(.014,(c-.13)*1.065+.13);
}
