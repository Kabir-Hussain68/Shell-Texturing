Shader "Custom/ShellShader"
{
    SubShader
    {
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off

            CGPROGRAM
            #pragma vertex vertexShader
            #pragma fragment fragmentShader

            #include "UnityPBSLighting.cginc"
            #include "AutoLight.cginc"

            struct vertexData
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct vertexOutput
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            float _ShellCount;
            float _ShellIndex;
            float _ShellHeight;
            float _DistanceAttenuation;
            float _Density;
            float _NoiseMin;
            float _NoiseMax;
            float _Thickness;
            float _Curvature;
            float _DisplacementStrength;
            float _OcclusionAttenuation;
            float _OcclusionBias;
            float4 _ShellColor;
            float3 _ShellDirection;

            float hash(uint n)
            {
                // Integer hash code taken from Hugo Elias
                n = (n << 13U) ^ n;
                n = n * (n * n * 15731U + 789221U) + 1376312589U;
                return float(n & 0x7fffffffU) / float(0x7fffffff);
            }

            vertexOutput vertexShader(vertexData v)
            {
                vertexOutput output;

                float t = _ShellIndex / _ShellCount;
                t = pow(t, _DistanceAttenuation);

                v.vertex.xyz += v.normal * _ShellHeight * t;

                float k = pow(t, _Curvature);
                v.vertex.xyz += _ShellDirection * k * _DisplacementStrength;

                output.normal = normalize(UnityObjectToWorldNormal(v.normal));
                output.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                output.pos = UnityObjectToClipPos(v.vertex);
                output.uv = v.uv;

                return output;
            }

            float4 fragmentShader(vertexOutput i) : SV_TARGET
            {
                float2 newUV = i.uv * _Density;
                float2 localUV = frac(newUV) * 2 - 1;
                float localDistanceFromCenter = length(localUV);

                uint2 tid = (uint2)newUV;
                uint seed = tid.x + 100 * tid.y + 100 * 10;

                float h = _ShellIndex / _ShellCount;
                float rand = lerp(_NoiseMin, _NoiseMax, hash(seed));

                bool outsideThickness = localDistanceFromCenter > (_Thickness * (rand - h));
                if (outsideThickness && _ShellIndex > 0)
                    discard;

                float ndotl = DotClamped(i.normal, _WorldSpaceLightPos0.xyz) * 0.5f + 0.5f;
                ndotl = ndotl * ndotl;

                float ambientOcclusion = pow(h, _OcclusionAttenuation);
                ambientOcclusion += _OcclusionBias;
                ambientOcclusion = saturate(ambientOcclusion);

                return float4(_ShellColor.rgb * ndotl * ambientOcclusion, 1.0);
            }
            ENDCG
        }
    }
}