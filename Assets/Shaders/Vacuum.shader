Shader "Custom/VacuumFixed"
{
    Properties
    {
        _SuctionPoint("Suction Point", Vector) = (0,0,0,0)
        _Radius("Radius", Float) = 3.0
        _Strength("Strength", Float) = 0.0
        _FalloffPower("Falloff Power", Float) = 2.0
        _BaseColor("Base Color", Color) = (1, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float3 _SuctionPoint;
                float _Radius;
                float _Strength;
                float _FalloffPower;
                float4 _BaseColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                // 1. Отримуємо позицію вертекса у Світі
                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);

                // 2. Рахуємо вектор від вертекса до дула пилосмока
                float3 dir = _SuctionPoint - worldPos;
                float dist = length(dir);

                // --- ЗАПОБІЖНИКИ ВІД ПРОЗОРОСТІ (NaN) ---
                float safeDist = max(0.0001, dist);
                float safeRadius = max(0.0001, _Radius);

                // 3. Розрахунок маски сили
                float mask = saturate(1.0 - (safeDist / safeRadius));
                float falloff = pow(mask, max(0.01, _FalloffPower));

                // 4. Робимо зміщення (тільки у Світових координатах)
                float3 displacement = (dir / safeDist) * falloff * _Strength;
                float3 finalWorldPos = worldPos + displacement;

                // 5. Переводимо фінальну позицію у простір екрану
                output.positionCS = TransformWorldToHClip(finalWorldPos);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Просте освітлення для об'єму
                float3 lightDir = _MainLightPosition.xyz;
                float ndotl = saturate(dot(normalize(input.normalWS), lightDir));
                return _BaseColor * (ndotl * 0.8 + 0.2);
            }
            ENDHLSL
        }

        // Цей пас потрібен, щоб тінь теж деформувалася, а не висіла у повітрі
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            CBUFFER_START(UnityPerMaterial)
                float3 _SuctionPoint; float _Radius; float _Strength; float _FalloffPower; float4 _BaseColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);
                float3 dir = _SuctionPoint - worldPos;
                float dist = length(dir);
                float mask = saturate(1.0 - (dist / max(0.0001, _Radius)));
                float falloff = pow(mask, max(0.01, _FalloffPower));
                float3 finalWorldPos = worldPos + (normalize(dir + 0.0001) * falloff * _Strength);
                output.positionCS = TransformWorldToHClip(finalWorldPos);
                return output;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}