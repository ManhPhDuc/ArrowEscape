// Chevrons that run along the exit path of a hinted arrow. Drawn on a unit quad scaled to one cell by _Length cells.
Shader "ArrowEscape/Hint"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Length;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(vertex);
                o.uv = float2(uv.x - 0.5, uv.y * _Length); // across and along, in cells
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float across = abs(i.uv.x);
                float along = i.uv.y;
                float pixel = length(float2(ddx(i.uv.y), ddy(i.uv.y))) + length(float2(ddx(i.uv.x), ddy(i.uv.x)));

                float stripe = abs(frac((along + across - _Time.y * 2.2) / 0.5) - 0.5) * 0.5;
                float chevron = saturate(0.5 - (stripe - 0.07) / pixel) * saturate(0.5 - (across - 0.2) / pixel);
                float glow = 1 - smoothstep(0.05, 0.42, across);
                float ends = smoothstep(0, 0.3, along) * smoothstep(0, 0.8, _Length - along);
                return fixed4(_Color.rgb, ends * max(chevron * 0.85, glow * 0.22));
            }
            ENDCG
        }
    }
}
