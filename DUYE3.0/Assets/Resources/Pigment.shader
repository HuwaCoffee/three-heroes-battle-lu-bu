Shader "Dusk/Pigment" {
Properties { _MainTex("Pigment",2D)="white"{} }
SubShader {
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off ZTest Always Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma target 3.0
        #include "UnityCG.cginc"
        #include "VigilLight.cginc"
        sampler2D _MainTex;
        float4 _CastFoot;
        float4 _MainTex_TexelSize;
        float _Matte;
        float4 _HeroReveal;
        struct V {float4 p:POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;};
        struct F {float4 p:SV_POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;float2 screen:TEXCOORD1;};
        F vert(V v){
            F f; f.c=v.c;f.uv=v.uv;f.screen=v.p.xy;
            if(_CastFoot.w>1.5){
                float h=(_CastFoot.y-v.p.y);
                v.p.y=_CastFoot.y+h*.205;
                v.p.x+=h*lerp(.52,.83,_SkyGrade.x)*(1.-.33*_SkyGrade.y);
            }
            f.p=UnityObjectToClipPos(v.p);return f;
        }
        fixed4 frag(F f):SV_Target{
            fixed4 col=tex2D(_MainTex,f.uv);
            col.a=lerp(col.a,smoothstep(.50,.91,col.a),_Matte);
            clip(col.a-.07);
            if(_CastFoot.w>1.5){
                float length=saturate((_CastFoot.y-f.screen.y)/max(1.,_CastFoot.z));
                return fixed4(.061,.048,.074,col.a*_InkFinish.z*(1.-length*.72)*f.c.a);
            }
            if(_HeroReveal.z>0){
                float2 d=(f.screen-_HeroReveal.xy)*_HeroReveal.zw;
                col.a*=lerp(.24,1.,smoothstep(.15,1.,dot(d,d)));
            }
            bool hit=f.c.g<.01 && f.c.r>.99;
            if(_SkyGrade.z>.001){
                float who=saturate(_CastFoot.w);
                float3 rgb=col.rgb;
                if(who>.5){
                    float2 stepUV=max(abs(_MainTex_TexelSize.xy),abs(float2(ddx(f.uv.x),ddy(f.uv.y)))*.92);
                    float4 a=tex2D(_MainTex,f.uv+stepUV*float2(-1.,-.28));
                    float4 b=tex2D(_MainTex,f.uv+stepUV*float2(1.,.18));
                    float4 c=tex2D(_MainTex,f.uv+stepUV*float2(0.,1.));
                    float4 d=tex2D(_MainTex,f.uv-stepUV*float2(.15,1.));
                    float3 mean=(rgb*2.+a.rgb*a.a+b.rgb*b.a+c.rgb*c.a+d.rgb*d.a)/(2.+a.a+b.a+c.a+d.a);
                    float shade=pigmentValue(mean);
                    float band=(floor(shade*6.)+smoothstep(.18,.82,frac(shade*6.)))/6.;
                    float outline=saturate(1.-min(min(a.a,b.a),min(c.a,d.a)));
                    float crease=smoothstep(.07,.28,shade-pigmentValue(rgb));
                    float3 drawn=lerp(rgb,mean,.17)+(band-shade)*.26;
                    drawn=lerp(drawn,float3(.108,.066,.056),.27*crease+.57*outline);
                    drawn-=max(0.,shade-.62)*.32;
                    drawn+=(paper(floor(f.uv*_MainTex_TexelSize.zw))-.5)*.051;
                    float rim=(1.-c.a)*.25+(1.-a.a)*.15;
                    drawn+=lerp(float3(1.,.8,.53),float3(.57,.75,1.),_SkyGrade.y)*rim;
                    if(_CastFoot.w>1.125){
                        float shoulder=smoothstep(.07,.78,(_CastFoot.y-f.screen.y)/max(_CastFoot.z,1.));
                        float3 edge=lerp(float3(.96,.77,.45),float3(.76,.85,1.),_SkyGrade.y);
                        drawn+=edge*((.122+.285*shoulder)*outline+.059*shoulder);
                        drawn+=.047*rgb;
                    }
                    rgb=lerp(rgb,drawn,_InkFinish.y);
                }
                col.rgb=printed(rgb,f.screen,who);
                if(who>.5)col.rgb=lerp(col.rgb,col.rgb*1.052-.009,.76);
            }
            if(hit)return fixed4(lerp(col.rgb,fixed3(1,.891,.68),.48),col.a);
            return col*min(1,f.c);
        }
        ENDCG
    }
}
}
