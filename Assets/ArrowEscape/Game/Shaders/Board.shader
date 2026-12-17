// The board panel in one quad: soft shadow, rounded card, a dot per cell, frost while time is frozen and a ripple on a win.
// Drawn on a unit quad that BoardView scales to the card plus Margin on every side.
Shader "ArrowEscape/Board"
{
    Properties
    {
        _Card ("Card", Color) = (1, 1, 1, 1)
        _Dot ("Dot", Color) = (0.8, 0.85, 0.92, 1)
        _Shadow ("Shadow", Color) = (0.35, 0.47, 0.68, 0.35)
        _Ice ("Ice", Color) = (0.35, 0.78, 0.98, 1)
    }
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

            static const float Corner = 0.6;
            static const float Margin = 0.8; // room for the shadow, same as BoardView.ShadowMargin

            fixed4 _Card, _Dot, _Shadow, _Ice;
            float4 _Size;   // xy: cells, zw: half size of the card
            float _Frost;   // 0..1
            float _Ripple;  // radius in cells, negative when off

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(vertex);
                o.uv = (uv * 2 - 1) * (_Size.zw + Margin); // from the board centre, in cells
                return o;
            }

            float card(float2 p)
            {
                float2 q = abs(p) - _Size.zw + Corner;
                return length(max(q, 0)) + min(max(q.x, q.y), 0) - Corner;
            }

            fixed4 over(fixed4 top, fixed4 under)
            {
                float a = top.a + under.a * (1 - top.a);
                return fixed4((top.rgb * top.a + under.rgb * under.a * (1 - top.a)) / max(a, 1e-4), a);
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv;
                float pixel = length(float2(ddx(p.x), ddy(p.x)));
                float d = card(p);

                fixed4 color = _Card;

                // Frost grows in from the edge with a jagged front.
                float jag = abs(frac((p.x + p.y) * 1.7) - 0.5) + abs(frac((p.x - p.y) * 1.3) - 0.5);
                float frost = _Frost * saturate(1 + d / (0.45 + 0.3 * jag));
                float rim = _Frost * smoothstep(-0.13 - pixel, -0.13 + pixel, d);
                color.rgb = lerp(color.rgb, _Ice.rgb, saturate(frost * 0.6 + rim * 0.55 + _Frost * 0.07));

                float2 cell = p + _Size.xy * 0.5;
                float2 inside = step(0, cell) * step(cell, _Size.xy);
                float2 centre = floor(cell) + 0.5 - _Size.xy * 0.5;
                float wave = _Ripple < 0 ? 0 : saturate(1 - abs(length(centre) - _Ripple) / 2.2);
                float dotSize = 0.05 + 0.28 * wave;
                float spot = saturate(0.5 - (length(p - centre) - dotSize) / pixel) * inside.x * inside.y;
                fixed3 spotColor = lerp(_Dot.rgb, 0.62 + 0.38 * cos(6.28318 * (length(centre) * 0.08 + float3(0.55, 0.75, 0.0))), wave);
                color.rgb = lerp(color.rgb, spotColor, spot);

                color.a = saturate(0.5 - d / pixel);
                fixed4 shadow = _Shadow;
                float fall = saturate(1 - (card(p + float2(0, 0.14)) + 0.1) / 0.55);
                shadow.a *= fall * fall;
                return over(color, shadow);
            }
            ENDCG
        }
    }
}
