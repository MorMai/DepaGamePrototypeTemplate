// Design Kit · Portal Ripple
// A see-through overlay on the doorway: rings start at the frame and travel toward the middle,
// with a soft glow along the edge. Purely visual; tune it on the material.
Shader "Design Kit/Portal Ripple"
{
    Properties
    {
        _Color ("Ring Color", Color) = (0.75, 0.95, 1, 1)
        _EdgeColor ("Edge Glow Color", Color) = (1, 0.85, 0.35, 1)
        _Rings ("Rings", Range(1, 12)) = 4
        _Speed ("Speed (rings per second)", Range(0, 4)) = 0.8
        _Strength ("Ring Strength", Range(0, 1)) = 0.45
        _EdgeWidth ("Edge Glow Width", Range(0.01, 0.3)) = 0.08
        _Reach ("How far rings reach inward", Range(0.1, 1)) = 0.7
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "PortalRipple"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _EdgeColor;
                float _Rings;
                float _Speed;
                float _Strength;
                float _EdgeWidth;
                float _Reach;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = i.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // 0 at the frame, 1 in the middle of the doorway.
                float2 e = min(i.uv, 1.0 - i.uv) * 2.0;
                float d = min(e.x, e.y);
                // Rings travel from the edge (d = 0) toward the middle.
                float wave = sin((d * _Rings - _Time.y * _Speed) * 6.2831853);
                float ring = smoothstep(0.55, 1.0, wave) * _Strength * saturate(1.0 - d / _Reach);
                float edge = 1.0 - smoothstep(0.0, _EdgeWidth, d);
                half3 color = lerp(_Color.rgb, _EdgeColor.rgb, saturate(edge));
                float alpha = saturate(ring + edge * 0.85);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
