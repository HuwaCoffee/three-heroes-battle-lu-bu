Shader "Dusk/Firewheel" {
SubShader {
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off ZTest Always Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 3.0
        #include "UnityCG.cginc"
        float _FireClock;
        struct Input { float4 pos:POSITION; float4 data:COLOR; float2 uv:TEXCOORD0; };
        struct Pixel { float4 pos:SV_POSITION; float4 data:COLOR; float2 uv:TEXCOORD0; };
        Pixel vert(Input v){
            Pixel o;o.pos=UnityObjectToClipPos(v.pos);o.data=v.data;o.uv=v.uv;return o;
        }
        float hash(float2 p){
            float3 q=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
            q+=dot(q,q.yzx+33.33);
            return frac((q.x+q.y)*q.z);
        }
        float cloud(float2 p){
            float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
            return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),
                        lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
        }
        float2 twist(float2 p,float a){
            float s,c;sincos(a,s,c);
            return float2(p.x*c-p.y*s,p.x*s+p.y*c);
        }
        // UV lives on the ground plane. Continuous Cartesian noise avoids a seam at the angle wrap.
        fixed4 frag(Pixel i):SV_Target{
            float2 p=i.uv;
            float t=_FireClock,seed=6.28318*i.data.x,flash=i.data.z;
            float r=length(p);
            if(r>1.48)discard;
            float2 spin=twist(p,seed-t*2.45+1.9*(r-1.));
            float2 uv=spin*5.-.8*t;
            float noise=.56*cloud(uv)+.29*cloud(uv*2.7+t*2.1)+.15*cloud(uv*6.1-t*3.);
            float a=atan2(spin.y,spin.x+.00001);
            float three=.5+.5*sin(3.*a+noise*1.15);
            float fork=.5+.5*cos(7.*a+3.*t+noise*7.);
            float rim=r-.91+(noise-.49)*.082;
            float arc=abs(rim+.012*sin(a*9.+t*5.));
            float core=exp2(-arc*88.)*(.73+.47*three);
            float veil=exp2(-abs(rim)*9.)*(.39+.67*three);
            float jet=saturate((noise-.22)*1.77)*(.48*three+.4*fork+.14);
            float edge=rim>0 ? .095+.39*jet : .043+.3*three;
            float plasma=saturate(1.-abs(rim)/edge);
            float tongue=saturate((plasma+noise*.55-.43)*1.62);
            float braid=abs(r-.73-.07*cos(3.*a+noise*2.));
            float strand=exp2(-braid*99.)*smoothstep(.42,.87,three);
            float sparks=pow(saturate(three),18.)*exp2(-abs(rim-.02)*16.);
            float inner=exp2(-abs(r-.65)*4.)*.082;
            float heat=saturate(core+.48*tongue+.44*strand+.56*sparks+.26*flash);
            float alpha=core+veil*.49+tongue*(.57+.25*three)+strand*.82+sparks*.52+inner;
            float3 col=lerp(float3(.95,.185,.018),float3(1.,.56,.065),saturate(heat*1.8));
            col=lerp(col,float3(1.,.97,.73),smoothstep(.44,1.,heat));
            col+=float3(0,.08,.08)*i.data.y;
            return float4(col,saturate(alpha)*i.data.w);
        }
        ENDCG
    }
}
}
