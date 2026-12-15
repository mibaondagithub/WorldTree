Shader "WorldTree/Pigment"
{
    Properties
    {
        _BaseColor("Pigment",Color) = (1,1,1,1)
        _Glow("Gilding",Range(0,1)) = 0
        _Drift("Sway", Range(0,1)) = 0
        [HideInInspector] _ViewOpacity("Camera visibility",Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ WT_SIGHT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Wash);
            SAMPLER(sampler_Wash);
            float4 _Air, _Feet;
            float _PaperMap;
            float _ClockWT;
            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half _Glow, _Drift, _ViewOpacity;
            CBUFFER_END
            struct A { float4 p : POSITION; half3 n : NORMAL; half4 c : COLOR; };
            struct V { float4 clip : SV_POSITION; float3 pos : TEXCOORD0; half3 n : TEXCOORD1; half3 col : COLOR; float3 local : TEXCOORD2; };
            V vert(A a)
            {
                V o;
                o.pos = TransformObjectToWorld(a.p.xyz);
                float phase = _ClockWT*1.9 + o.pos.x*0.53 + o.pos.z*0.25;
                o.pos.xz += _Drift * saturate(a.c.a) * float2(sin(phase)+0.4*sin(phase*1.8),cos(phase)) * 0.14;
                o.clip = TransformWorldToHClip(o.pos);
                o.col = _BaseColor.rgb * a.c.rgb;
                o.n = TransformObjectToWorldNormal(a.n);
                o.local = a.p.xyz;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                #if defined(WT_SIGHT)
                float paperDot=frac(52.982 * frac(dot(i.clip.xy,float2(.06711056,.00583715))));
                clip(_ViewOpacity - lerp(.0001,.9999,paperDot));
                #endif
                float dist=length(_WorldSpaceCameraPos.xyz-i.pos);
                half3 n=normalize(i.n+half3(.00001,.00003,.00008));
                half3 v=normalize(_WorldSpaceCameraPos.xyz-i.pos);
                half3 light=half3(.42,.78,.46);
                half sun=dot(n, light);
                float2 uv=i.local.xz + float2(i.local.y*.46,-i.local.y*.92);
                half4 paper=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,uv*.066);
                half4 bloom=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,uv*.013+float2(.47,.25));
                half grit=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,i.clip.xy*(1.0/512.0)).a-.5;
                half grain=paper.r-.5;
                half pool=(bloom.b-.5)*.12+(bloom.r-.5)*.15;
                half mask=smoothstep(-.12,.18,sun+grain*.42+pool);
                half3 cool=half3(.69,.77,.91)+n.y*.075;
                half3 warm=half3(1.09,1.05,.98)+n.y*.06;
                half3 rgb=i.col * lerp(cool,warm,.27*sun+.19+.55*mask);
                rgb*=1.0+pool+grain*.145+(paper.g-.5)*.044;
                rgb+=half3(.032,.048,.075)*(1.0-mask);
                half rim=pow(saturate(1.0-abs(dot(n,v))),3);
                rgb+=rim*saturate(sun+.11)*half3(.135,.11,.048);
                rgb=lerp(rgb,i.col*_Glow+half3(.07,.055,.034),_Glow);
                half fog = (1-exp2(-.00875*max(0,dist-10)))*max(.0,1-_PaperMap);
                fog=saturate(fog + (paper.b-.5)*fog*.115 + smoothstep(72,238,dist)*.31);
                rgb=lerp(rgb,_Air.rgb,fog);
                float2 paw=(i.pos.xz-_Feet.xz)*float2(1.68,1.51);
                half shade=exp2(-dot(paw,paw)*2.28)*saturate(1-abs(i.pos.y-_Feet.y)*6.3);
                float2 battle=float2(i.pos.x+3, min(abs(i.pos.z-3),abs(i.pos.z-51)));
                float2 tablet=battle-float2(6.,0.);
                half anchors=(exp2(-dot(battle,battle)*2.15)*.53+exp2(-dot(tablet,tablet)*1.5)*.7)
                             *saturate((.49-i.pos.y)*2.4);
                if(i.pos.z>1000 && _PaperMap<.5)
                {
                    float2 local=float2(i.pos.x,i.pos.z-1024.);
                    local-=floor(local/float2(44.,22.)+.5)*float2(44.,22.);
                    float2 d=float2(abs(local.x)-3.09,local.y-2.84);
                    float stain=exp2(-dot(d,d)*.76);
                    float2 support=float2(abs(local.x)-4.76,local.y-2.84);
                    float pillar=exp2(-dot(support,support)*1.44);
                    float inkGrad=abs(i.pos.y-clamp(floor((i.pos.z-1024.)/22.+.5),0.,7.)*6.6);
                    anchors=saturate((.48-inkGrad)*2.5)*(.81*stain+.62*pillar);
                }
                rgb*=1.0-saturate(shade+anchors)*half3(.56,.48,.37);
                rgb+=grit*.042;
                return half4(saturate(rgb),1);
            }
            ENDHLSL
        }
    }
}
