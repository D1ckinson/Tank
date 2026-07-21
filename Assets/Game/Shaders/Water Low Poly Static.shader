Shader "Custom/WaterLowPolyTextureFoam"
{
    Properties
    {
        _WaterColor ("Water Color", Color) = (0.2, 0.4, 0.8, 0.8)
        _DeepColor ("Deep Water Color", Color) = (0.05, 0.1, 0.3, 1.0)
        _DepthFactor ("Depth Darkness Speed", Range(0.01, 5.0)) = 1.0
        
        [Header(Foam Settings)]
        _FoamTex ("Foam Texture (Black & White)", 2D) = "white" {}
        _FoamColor ("Foam Color", Color) = (1, 1, 1, 1)
        _FoamWidth ("Foam Area Width", Range(0.01, 3.0)) = 0.5
        _FoamCutoff ("Foam Sharpness", Range(0.01, 1.0)) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Lambert alpha:fade

        UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

        struct Input
        {
            float2 uv_FoamTex;
            float4 screenPos;
        };

        fixed4 _WaterColor;
        fixed4 _DeepColor;
        float _DepthFactor;

        sampler2D _FoamTex;
        fixed4 _FoamColor;
        float _FoamWidth;
        float _FoamCutoff;

        void surf (Input IN, inout SurfaceOutput o)
        {
            float screenDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(IN.screenPos)));
            float waterDepth = IN.screenPos.w;
            float depthDiff = screenDepth - waterDepth;
            if (depthDiff < 0) depthDiff = 0;

            float depthLerp = saturate(depthDiff / _DepthFactor);
            fixed4 finalColor = lerp(_WaterColor, _DeepColor, depthLerp);

            float foamTexValue = tex2D(_FoamTex, IN.uv_FoamTex).r;

            float foamMask = saturate(1.0 - (depthDiff / _FoamWidth));

            float finalFoam = step(_FoamCutoff, foamTexValue * foamMask);

            finalColor = lerp(finalColor, _FoamColor, finalFoam);

            o.Albedo = finalColor.rgb;
            o.Alpha = finalColor.a;
        }
        ENDCG
    }
    FallBack "Transparent/VertexLit"
}
