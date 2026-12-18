# UI art: where every image came from

> **Tóm tắt tiếng Việt.** Icon, hình minh họa trong popup và biểu tượng app được tạo bằng AI qua Yonsepo, model `gpt-image-2.6`, ngày 18/12/2026. Nút, khung và nền được vẽ bằng script. Prompt không nêu tên game, thương hiệu hay họa sĩ nào, và không tải lên ảnh tham chiếu. Đã yêu cầu tạo 9 ảnh và loại 3. Phần dưới giữ nguyên tiếng Anh vì các prompt được viết bằng tiếng Anh.

The icons, the popup illustrations and the app icon emblem in `Assets/ArrowEscape/Art/UI/` are **AI generated**. They were made on 18 December 2026 through Yonsepo (`https://yonsepo.tech/v1`, an OpenAI-style image API) with the model `gpt-image-2.6`. Buttons, panels and backgrounds were drawn by a script, because they have to slice and crop cleanly.

No existing game, brand or artist was named in a prompt, and no reference image was uploaded.

## Overview

| Image | Source | Edited afterwards |
| --- | --- | --- |
| `icon_heart`, `icon_heart_empty`, `icon_clock`, `icon_hint`, `icon_freeze` | AI, sheet A | Cut out, edges cleaned, scaled to 256 px. The empty heart was resized to match the full heart exactly. |
| `icon_pause`, `icon_play`, `icon_restart`, `icon_sound_on`, `icon_sound_off` | AI, sheet B | Same, and the blue was remapped to a brighter cobalt so it reads on white and on navy. Both loudspeakers share one scale and position. |
| `art_win` | AI | Edges cleaned, scaled to 768 px. Cream confetti tinted pale blue. |
| `art_lose_hearts` | AI | Edges cleaned, scaled to 768 px. A stray notch at the top of the crack filled in. |
| `art_lose_time` | AI | Edges cleaned, scaled to 768 px. |
| `app_icon_foreground` | AI | Edges cleaned, scaled to fit the Android safe circle. |
| `app_icon_background` | Drawn by script | |
| `app_icon` | AI emblem on the script-drawn background | Soft shadow added under the emblem. |
| `background` | Drawn by script | |
| `button_primary`, `button_secondary`, `button_round`, `panel_popup`, `panel_hud` | Drawn by script | |

"Edges cleaned" means: faint leftover haze removed, and the colour of half-transparent edge pixels taken from inside the shape, so no light or dark halo shows.

## Settings

All requests: `POST /images/generations`, `quality: high`, `output_format: png`, `n: 1`. Transparent background came straight from the API. Nine images were requested in total, all from `gpt-image-2.6`.

Three results were not used:

- The first app icon emblem, a straight diagonal arrow leaving a frame, looked like the common "open in a new window" symbol. The second one shows a bent arrow, like the arrows in the game.
- Two generated backgrounds. The shapes sat only in the outer corners and were cut off on tall phones or on tablets. The script version keeps its tiles visible in every crop from 9:19.5 to 3:4.

## Prompts of the shipped images

### Icon sheet A, 1536x1024, transparent

Order: heart, empty heart, clock, hint, freeze, and a star that is not used.

```text
A sheet of six separate game icons on a fully transparent background, arranged in a tidy grid of three columns and two rows, every icon the same visual size, centred in its cell, with wide empty space between icons.
Top row, left to right: 1) a full plump heart in coral red. 2) the same heart shape, same size, but empty: a hollow pale grey-blue (#AEBBD6) heart socket with a thick raised rounded rim and a slightly darker recessed flat centre. 3) a round clock with a thick deep navy rim, clean white face, two thick rounded hands in coral red showing ten past ten, no tick marks, no numerals, and one small rounded button on top like a stopwatch.
Bottom row, left to right: 4) a glowing-yellow light bulb, solid warm yellow (#FFC233) rounded glass with a soft highlight and a short deep navy screw base. 5) a chunky six-armed snowflake in saturated sky blue (#22A7F0), very thick rounded arms with short thick branches, solid, not thin. 6) a chunky rounded five-pointed star in warm yellow (#FFC233).
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

### Icon sheet B, 1536x1024, transparent

Order: pause, play, restart, sound on, sound off, and a home symbol that is not used.

```text
A sheet of six separate game control icons on a fully transparent background, arranged in a tidy grid of three columns and two rows, every icon the same visual size and visual weight, centred in its cell, with wide empty space between icons. All icons are one single colour family: rich cobalt blue (#3257E0), slightly lighter at the top and slightly deeper at the bottom.
Top row, left to right: 1) pause symbol: two thick vertical rounded bars. 2) play symbol: one thick triangle with generously rounded corners pointing right. 3) restart symbol: one thick circular arrow, an almost closed ring with a single big rounded triangular arrowhead, turning clockwise.
Bottom row, left to right: 4) sound on: a chunky simple loudspeaker facing right with two thick rounded curved sound waves. 5) sound off: exactly the same chunky loudspeaker facing right, same size and place, with a thick rounded coral red (#FF5A52) X mark to its right instead of waves. 6) home symbol: a simple chunky rounded house with a small door cut-out.
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

### `art_win`, 1024x1024, transparent

```text
A single celebratory illustration for a puzzle game victory popup, on a fully transparent background. A large plump five-pointed star in warm yellow (#FFC233) in the centre, and four chunky short rounded arrows bursting outward from behind it in four directions: a blue (#2F7BF6) arrow pointing right, an orange (#FF8A2A) arrow pointing up, a magenta (#E23D9A) arrow pointing left, a green (#2DBE6C) arrow pointing down. Between them a few small rounded confetti dots and short capsule pieces in the same colours and in white. Balanced, symmetrical, compact composition that fills the frame with a small even margin, nothing cut off.
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

### `art_lose_hearts`, 1024x1024, transparent

```text
A single illustration for a puzzle game popup shown when the player has no lives left, on a fully transparent background. One large plump coral red (#FF5A52) heart in the centre, with a clean zigzag crack running from the top notch down to the middle, the two halves slightly apart but still joined at the bottom, and one small pale blue-white adhesive bandage placed diagonally across the crack. Two small broken-off rounded coral chips float just beside the crack. Gentle and sympathetic mood, not sad or violent. No face. Compact composition that fills the frame with a small even margin, nothing cut off.
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

### `art_lose_time`, 1024x1024, transparent

```text
A single illustration for a puzzle game popup shown when time has run out, on a fully transparent background. One large chunky hourglass standing upright in the centre, with thick rounded deep navy (#1B2A4E) top and bottom caps and two thick navy side posts, two plump bulbs of solid opaque pale icy blue (#CFE4FB) glass with a soft highlight. The upper bulb is completely empty and all the sand, warm yellow (#FFC233), lies as a rounded heap in the lower bulb. The whole glass is opaque, nothing is see-through. No face. Compact composition that fills the frame with a small even margin, nothing cut off.
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

### App icon emblem, 1024x1024, transparent

```text
A single app icon emblem for a puzzle game about arrows leaving a board, on a fully transparent background. The hero is one very bold, very thick, warm yellow (#FFC233) arrow whose body is a fat rounded tube that bends like a path on a grid: it starts at the lower left, runs to the right, makes one right-angle turn with a rounded corner, then shoots straight up, ending in a huge rounded triangular arrowhead pointing up. Behind it is a chunky white rounded-square frame with very light cool blue shading, hollow in the middle. The arrow's lower part lies inside the frame, and its upper part smashes through the top side of the frame, right of the middle, so the arrowhead is completely outside and above the frame. The frame's top side is snapped open there, with two short broken rounded ends bent slightly outward and two small rounded white chips flying off. The arrow overlaps in front of the frame and takes up most of the picture. Big, simple, instantly readable, only two colours. Balanced, compact composition, about square overall, whole emblem visible with a small even margin, nothing cut off.
Style: original interface art for a calm, premium casual puzzle game. Soft dimensional shapes like polished satin vinyl, chunky and rounded, with clean even bevels, a slim glossy highlight near the upper left edge, gentle shading toward the bottom, soft neutral light from above. Confident saturated colours, deep navy (#1B2A4E) for dark details. Front view, perfectly upright, centred, simple bold silhouettes that stay readable when very small. No outlines drawn around shapes, no cast shadow, no glow, no sparkles, no ground, no text, no letters, no numbers, no watermark.
```

## Making the set again

`tools/art/generate.py` sends one prompt to the API and reads the key from the environment variable `YONSEPO_API_KEY`. `tools/art/build_ui.py` cuts the generated images and draws everything else. It expects `icons_a.png`, `icons_b.png`, `art_win.png`, `art_lose_hearts.png`, `art_lose_time.png` and `app_icon.png` in the raw folder. The raw images are not in the repository, and a new request with the same prompt gives a similar image, not the same one.
