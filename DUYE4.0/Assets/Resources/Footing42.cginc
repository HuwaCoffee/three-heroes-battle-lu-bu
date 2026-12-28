// Use the same elevation field as combat and picking. Lit area is a single
// continuous floor, so the contact point can be found directly at each vertex.
float _Wastes42;
sampler2D _Heights42;
float floor42(float2 xz){
    float2 uv=(xz+float2(136,160))/float2(128,208);
    return tex2Dlod(_Heights42,float4(uv,0,0)).r*4;
}
float3 foot42(float3 p,float2 legacy,float h){
    if(_Wastes42<.5)return float3(p.x+p.y*legacy.x,h,p.z+p.y*legacy.y);
    float y=floor42(p.xz);
    p.xz+=float2(.63,-.43)*max(0,p.y-y);
    p.y=floor42(p.xz)+h+.029;
    return p;
}