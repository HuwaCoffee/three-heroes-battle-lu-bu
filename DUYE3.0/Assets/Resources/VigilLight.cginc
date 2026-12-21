#ifndef DUYE_VIGIL
#define DUYE_VIGIL
// Raw positions before the battle camera's zoom, shared by the ground mesh and cropped cels.
float4 _SkyGrade;           // day to dusk, night, colour strength, cloud drift
float4 _ViewGround;
float4 _LightPlace[6];     // xy, inverse radius, energy
float4 _LightTint[6];
float4 _InkFinish;
float pigmentValue(float3 c){return dot(c,float3(.286,.599,.115));}
float paper(float2 p){
    float3 v=frac(p.xyx*float3(.1031,.103,.0973));
    v+=dot(v,v.yzx+33.33);
    return frac((v.x+v.y)*v.z);
}
float3 printed(float3 c,float2 q,float figure){
    float d=_SkyGrade.x,n=_SkyGrade.y;
    float2 ground=(q-_ViewGround.xy)*float2(1.,1.47);
    float shade=saturate(.56+.24*sin(ground.x*.0091+ground.y*.0041+_SkyGrade.w)
                        +.17*cos(ground.y*.008-ground.x*.0032+_SkyGrade.w*.62));
    float y=pigmentValue(c);
    float3 wash=lerp(float3(.059,.072,.088),float3(.031,.056,.11),n);
    float3 ivory=lerp(float3(1.07,1.005,.91),float3(1.01,.83,.677),d);
    ivory=lerp(ivory,float3(.80,.873,.988),n);
    float3 steel=lerp(float3(.69,.78,.835),float3(.568,.665,.87),n);
    // Compressed highlights and a cool shadow wash match the value range of the painted walls.
    float3 pigment=lerp(y.xxx,c,lerp(.84,.74,figure));
    pigment*=lerp(steel,ivory,smoothstep(.07,.82,y+.14*shade));
    pigment+=wash*(1.-saturate(1.55*y))*.79;
    pigment*=lerp(.88,1.09,shade);
    float3 light=0;
    [unroll] for(int i=0;i<6;i++){
        float2 a=(q-_LightPlace[i].xy)*float2(1.,1.18)*_LightPlace[i].z;
        float falloff=saturate(1.-dot(a,a));
        light+=_LightTint[i].rgb*(_LightPlace[i].w*falloff*falloff);
    }
    float2 edge=(q-float2(640,350))*float2(.00131,.00177);
    pigment*=1.-.155*smoothstep(.28,1.32,dot(edge,edge));
    pigment+=min(light,.79)*(.22+pigment*.84)*_InkFinish.x;
    float haze=smoothstep(310.,-122.,q.y);
    pigment=lerp(pigment,lerp(float3(.70,.674,.57),float3(.35,.42,.54),n),haze*.143*(1.-figure*.64));
    // Overcast iron sky. Warm shafts rake across cold stone in world coordinates.
    float lum=pigmentValue(pigment);
    float3 mineral=lerp(float3(.057,.079,.102),float3(.036,.054,.089),n);
    float3 dayMid=lerp(float3(.32,.335,.35),float3(.39,.279,.236),d);
    float3 middle=lerp(dayMid,float3(.247,.296,.355),n);
    float3 peak=lerp(float3(.91,.831,.734),float3(.85,.878,.945),n);
    float l=saturate(lum*(1.06+.08*n));
    float3 grade=lerp(mineral,middle,smoothstep(.03,.58,l));
    grade=lerp(grade,peak,smoothstep(.48,.98,l));
    float3 cloth=pigment-lum;
    float shaft=smoothstep(.52,.9,shade);
    float3 land=grade+cloth*lerp(.44,.40,n);
    land*=.89+.165*shaft;
    land+=float3(.075,.045,.021)*shaft*(1.-n)*smoothstep(.18,.7,y);
    land+=float3(.066,.041,.016)*light;
    float3 person=lerp(pigment,c,.51)+cloth*.104;
    person*=1.019;
    return lerp(c,lerp(land,person,figure),_SkyGrade.z);
}
#endif
