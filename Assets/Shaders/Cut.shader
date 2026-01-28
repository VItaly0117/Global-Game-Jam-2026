Shader "Custom/VacuumSliceMaster"
{
    Properties
    {
        [Header(Base)]
        _BaseColor("Color", Color) = (1,1,1,1)
        _MainTex("Albedo", 2D) = "white" {}

        [Header(Vacuum Settings)]
        _SuctionPoint("Suction Point (World)", Vector) = (0,0,0,0)
        _Radius("Vacuum Radius", Float) = 5.0
        _Strength("Vacuum Strength", Float) = 0.0
        _FalloffPower("Falloff Power", Float) = 2.0

        [Header(Slice Settings)]
        _SliceNormal("Slice Normal", Vector) = (0, 1, 0, 0)
        _SlicePoint("Slice Point", Vector) = (0, 0, 0, 0)
        _EdgeColor("Edge Burn Color", Color) = (2, 0.5, 0, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off 

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 worldPos : TEXCOORD1; float2 uv : TEXCOORD0; float3 normalWS : NORMAL; };

            sampler2D _MainTex;
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor; float3 _SuctionPoint; float _Radius; float _Strength; float _FalloffPower;
                float3 _SliceNormal; float3 _SlicePoint; float4 _EdgeColor;
            CBUFFER_END

            Varyings vert(Attributes input) {
                Varyings output;
                float3 wPos = TransformObjectToWorld(input.positionOS.xyz);

                // --- ЛОГІКА ВАКУУМУ ---
                float3 dir = _SuctionPoint - wPos;
                float dist = length(dir);
                float mask = saturate(1.0 - (dist / max(0.001, _Radius)));
                float falloff = pow(mask, _FalloffPower);
                wPos += (dir / max(0.001, dist)) * falloff * _Strength;

                output.worldPos = wPos;
                output.positionCS = TransformWorldToHClip(wPos);
                output.uv = input.uv;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target {
                // --- ЛОГІКА РОЗРІЗУ ---
                float dotProduct = dot(input.worldPos - _SlicePoint, _SliceNormal);
                if (dotProduct > 0) discard;

                half4 col = tex2D(_MainTex, input.uv) * _BaseColor;
                if (dotProduct > -0.04) return _EdgeColor * 3.0; // Сяючий зріз

                return col;
            }
            ENDHLSL
        }
    }
}
