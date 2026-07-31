Shader "Custom/TriplanarCamo" {
    Properties {
        _Color ("Base Color (When No Camo)", Color) = (1,1,1,1)
        _MainTex ("Camouflage Texture", 2D) = "white" {}
        _TextureScale ("Texture Scale", Float) = 1.0
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        fixed4 _Color;
        sampler2D _MainTex;
        float _TextureScale;
        
        float4 _MainTex_TexelSize; 

        struct Input {
            float3 worldNormal;
            float3 worldPos; 
            INTERNAL_DATA
        };

        void surf (Input IN, inout SurfaceOutputStandard o) {
            float3 localPos = mul(unity_WorldToObject, float4(IN.worldPos, 1.0)).xyz;
            
            float3 localNormal = abs(mul((float3x3)unity_WorldToObject, IN.worldNormal));
            
            float3 blend = localNormal / dot(localNormal, 1.0);

            float2 uvX = float2(-localPos.z, localPos.y) * _TextureScale;
            float2 uvY = float2(localPos.x, -localPos.z) * _TextureScale;
            float2 uvZ = float2(localPos.x, localPos.y) * _TextureScale;

            float4 colX = tex2D(_MainTex, uvX);
            float4 colY = tex2D(_MainTex, uvY);
            float4 colZ = tex2D(_MainTex, uvZ);

            float3 finalCamo = colX.rgb * blend.x + colY.rgb * blend.y + colZ.rgb * blend.z;

            if (_MainTex_TexelSize.z <= 2.0) 
            {
                o.Albedo = _Color.rgb;
            }
            else 
            {
                o.Albedo = finalCamo;
            }

            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
