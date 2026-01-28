Shader "Custom/LaserCut"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _MainTex("Albedo", 2D) = "white" {}
        _Cutoff("Cutoff Progress", Range(0, 1)) = 0.0
        _EdgeColor("Burn Edge Color", Color) = (2, 0.5, 0, 1) // Сяючий помаранчевий
        _EdgeWidth("Edge Width", Range(0, 0.2)) = 0.05
        _NoiseTex("Noise Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            sampler2D _MainTex;
            sampler2D _NoiseTex;

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Cutoff;
                float4 _EdgeColor;
                float _EdgeWidth;
            CBUFFER_END

            Varyings vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target {
                float noise = tex2D(_NoiseTex, input.uv).r;
                
                // Якщо шум менше за прогрес відсікання — видаляємо піксель
                clip(noise - _Cutoff);

                half4 col = tex2D(_MainTex, input.uv) * _BaseColor;

                // Ефект розжареного краю
                if (noise - _Cutoff < _EdgeWidth) {
                    return col + _EdgeColor * 2.0; // Додаємо світіння
                }

                return col;
            }
            ENDHLSL
        }
    }
}
