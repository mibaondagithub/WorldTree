Shader "WorldTree/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Wash); SAMPLER(sampler_Wash);
            TEXTURE2D(_Cloudscape); SAMPLER(sampler_Cloudscape);
            TEXTURE2D(_Firmament); SAMPLER(sampler_Firmament);
            TEXTURE2D(_LowSea); SAMPLER(sampler_LowSea);
            TEXTURE2D(_HighSea); SAMPLER(sampler_HighSea);
            float4 _Sea;
            float4 _Air;
            half3 distanceWash(float g, float2 uv)
            {
                float strip = g-3.0*floor(g/3.0);
                float2 q = float2(.003+.994*uv.x, (2.-strip+.02+.96*uv.y)/3.);
                half3 low=SAMPLE_TEXTURE2D(_LowSea,sampler_LowSea,q).rgb;
                half3 high=SAMPLE_TEXTURE2D(_HighSea,sampler_HighSea,q).rgb;
                return lerp(low,high,step(2.5,g));
            }
            float _PaperMap, _ClockWT, _Canal, _CrownDusk;
            struct V { float4 clip:SV_POSITION; float3 ray:TEXCOORD0; };
            V vert(float4 p:POSITION)
            {
                V o; o.clip=TransformObjectToHClip(p.xyz); o.ray=p.xyz; return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 d=normalize(i.ray);
                half y=saturate(d.y);
                half3 zenith=lerp(half3(.22,.67,.84),half3(.21,.38,.66),_Canal);
                half3 sky=lerp(_Air.rgb,zenith,smoothstep(-.04,.6,y));
                float2 p=d.xz/(max(d.y,0.0)+.14)*.11+float2(_ClockWT*.002,0);
                half4 cloud=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,p);
                half4 edge=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,p*2.8-float2(0,_ClockWT*.001));
                half ink=SAMPLE_TEXTURE2D(_Wash,sampler_Wash,i.clip.xy*(1.0/512.0)).a-.5;
                half billow=cloud.r*.69+cloud.b*.24+edge.r*.17;
                half cover=smoothstep(.51,.7,billow)*smoothstep(.0,.18,y);
                half3 mist=lerp(half3(.87,.9,.96),half3(1,.99,.9),saturate((billow-.5)*4.5));
                sky=lerp(sky,mist,cover*.9);
                half sun=saturate(dot(d,normalize(float3(.49,.43,.78))));
                sky+=half3(1,.79,.44)*(.34*pow(sun,18)+.56*pow(sun,500));
                half3 stars=lerp(half3(.12,.17,.29),half3(.23,.34,.44),saturate(.4-d.y));
                stars+=half3(.28,.21,.33)*cloud.r*edge.b*.63;
                // A reflected cylindrical panorama around the 3D islands. Clouds drift independently above.
                float lon = atan2(d.x,d.z) * .31830989 + .247;
                float u=1-abs(2*frac(lon)-1);
                float h=saturate(.156+d.y*1.24);
                half3 painted=SAMPLE_TEXTURE2D(_Cloudscape,sampler_Cloudscape,float2(u,h)).rgb;
                painted*=lerp(half3(1,.997,.978),half3(.81,.93,1),_Canal);
                half fade=smoothstep(-.14,.04,d.y)*(1-smoothstep(.54,.80,d.y));
                sky=lerp(sky,painted,fade*.95);
                float2 uv=i.clip.xy/_ScreenParams.xy;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y=1-uv.y;
                #endif
                uv.x=(uv.x-.5)*min(1.,_ScreenParams.x/_ScreenParams.y*.5)+.5;
                half3 night=SAMPLE_TEXTURE2D(_Firmament,sampler_Firmament,uv).rgb;
                sky=lerp(sky,night*.91+stars*.21,max(_PaperMap,_CrownDusk*smoothstep(-.16,.32,d.y)));
                if(_Sea.w>.0001)
                {
                    // A painted horizon stays fixed on the compass as the camera moves.
                    // The close floating islands, tree and all traversable surfaces are 3D.
                    float panorama=atan2(d.x,d.z)*.15915494+.29;
                    float2 grad=float2(1.-abs(2.*frac(panorama)-1.),saturate(.43+d.y*1.62));
                    half3 shore=lerp(distanceWash(_Sea.x,grad),distanceWash(_Sea.y,grad),_Sea.z);
                    float fadeH=smoothstep(-.29,-.17,d.y)*(1.-smoothstep(.232,.375,d.y));
                    sky=lerp(sky,lerp(_Air.rgb,shore,.96),fadeH*_Sea.w);
                }
                return half4(saturate(sky+ink*.038),1);
            }
            ENDHLSL
        }
    }
}
