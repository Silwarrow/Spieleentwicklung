
Shader "Custom/Terrain"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _MainTex_ST;

                const static int maxColorCount = 8;
                const static float epsilon = 1E-4;

                int baseColorCount;
                float3 baseColors[maxColorCount];
                float baseStartHeights[maxColorCount];
                float baseBlends[maxColorCount];

                float minHeight;
                float maxHeight;


            CBUFFER_END //groups variables

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;  //worldPosition
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);

                return OUT;
            }

            float inverseLerp(float a, float b, float value){
                return saturate((value-a)/(b-a));
                }

            half4 frag(Varyings IN) : SV_Target   //gets called for every pixel that is visible, surf()
            {
                 // Start with black instead of white
                half4 c = half4(0, 0, 0, 1);


                float heightPercent = inverseLerp(minHeight, maxHeight, IN.positionWS.y);
                for (int i = 0; i < baseColorCount; i++){
                    float drawStrength = inverseLerp(-baseBlends[i]/2 - epsilon, baseBlends[i]/2, heightPercent - baseStartHeights[i]); //gives us 0 when below start height and 1 when above uhh just cool math to blend shii, man i aint einstein
                    c.rgb = c.rgb * (1-drawStrength) + baseColors[i] * drawStrength;

                  }

                //c.rgb = heightPercent;


                //
                Light mainLight = GetMainLight();

                float3 normal = normalize(IN.normalWS);
                float lighting = saturate(dot(normal, mainLight.direction));

                c.rgb *= lighting * mainLight.color + SampleSH(normal);

                return c;
            }
            
            ENDHLSL
        }
    }
}
