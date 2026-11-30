// Design Kit · Portal Mask
// Draws nothing you can see. Where the doorway is visible it (1) writes a stencil number and
// (2) pushes the depth back to "far away", so the Portal Interior objects with the same number
// can draw there even though the start room's floor and walls are in front of them.
Shader "Design Kit/Portal Mask"
{
    Properties
    {
        _StencilRef ("Stencil Ref (one per door)", Range(1, 255)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct Attributes { float4 positionOS : POSITION; };
        struct Varyings { float4 positionCS : SV_POSITION; };
        Varyings vert(Attributes i)
        {
            Varyings o;
            o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
            return o;
        }
        ENDHLSL

        // 1. Mark the visible part of the doorway (normal depth test: the player in front still hides it).
        Pass
        {
            Name "PortalMark"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ColorMask 0
            ZWrite Off
            ZTest LEqual
            Cull Off
            Stencil { Ref [_StencilRef] Comp Always Pass Replace }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }

        // 2. Inside the marked area, clear the depth to the far plane.
        Pass
        {
            Name "PortalDepthClear"
            Tags { "LightMode" = "UniversalForward" }
            ColorMask 0
            ZWrite On
            ZTest Always
            Cull Off
            Stencil { Ref [_StencilRef] Comp Equal }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(Varyings i, out float depth : SV_Depth) : SV_Target
            {
            #if UNITY_REVERSED_Z
                depth = 0;
            #else
                depth = 1;
            #endif
                return 0;
            }
            ENDHLSL
        }
    }
}
