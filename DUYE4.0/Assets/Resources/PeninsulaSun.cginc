// Baked sun occlusion, local iron braziers and drifting breaks in the cloud.
sampler2D _Sun41;
float4 _Embers42[12];
float _Cot42;
float shade41(float3 p,float bias){
    float2 texel=1.0/3840.0;
    float2 uv=(6*(p.xz+float2(.73,-.51)*p.y+float2(320,256))+.5)*texel;
    float hh=((p.y+5+bias)*11)/255;
    float s=0;
    [unroll]for(int i=-1;i<=1;i++){
        [unroll]for(int j=-1;j<=1;j++)
            s+=step(hh,tex2D(_Sun41,uv+float2(i,j)*texel).r);
    }
    return s*.11111;
}
float shadeGrey(float3 v){return dot(v,float3(.26,.62,.12));}
float3 desat42(float3 v,float s){return lerp(shadeGrey(v).xxx,v,s);}
float3 candles42(float3 p,float3 n,float3 eye,float sheen){
    float light=0,shine=0;
    [unroll]for(int k=0;k<12;k++){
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
}
float3 air42(float3 c,float3 p,float2 uv,float vapor,float night){
    float2 d=uv-.5;
    float m=dot(d,d);
    float haze=smoothstep(.05,.52,m)*(.19+.23*vapor);
    haze+=smoothstep(.55,1,uv.y)*(.09+.18*vapor);
    haze+=.16*saturate(-p.y*.34)*vapor;
    float3 fog=lerp(float3(.34,.391,.425),float3(.19,.221,.274),night);
    if(p.z>285)fog=float3(.23,.17,.159);
    c=lerp(max(c,0),fog,saturate(haze));
    c*=1-.54*smoothstep(.04,.59,m);
    return max(.014,(c-.13)*1.065+.13);
}
