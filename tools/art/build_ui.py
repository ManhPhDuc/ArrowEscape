"""Turns the raw generated images into the UI art set, and draws the parts that must slice or crop cleanly.

Usage: python build_ui.py <raw folder> <output folder>      (needs pillow, numpy, scipy)
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

SUPERSAMPLE = 4


def rgb(code):
    return np.array([int(code[i:i + 2], 16) for i in (1, 3, 5)], dtype=float) / 255


def smoothstep(low, high, value):
    t = np.clip((value - low) / (high - low), 0, 1)
    return t * t * (3 - 2 * t)


def mix(a, b, t):
    return a + (b - a) * np.asarray(t)[..., None]


# ---------- image helpers: float arrays, height x width x (r, g, b, a) ----------

def load(path):
    return np.asarray(Image.open(path).convert("RGBA"), dtype=float) / 255


def save(pixels, path, opaque=False):
    data = (np.clip(pixels, 0, 1) * 255 + 0.5).astype(np.uint8)
    Image.fromarray(data[..., :3] if opaque else data).save(path, optimize=True)


def resize(pixels, width, height):
    """Resamples with premultiplied alpha, so colour under transparent pixels never leaks into the edge."""
    pre = pixels.copy()
    pre[..., :3] *= pre[..., 3:]
    planes = [Image.fromarray(pre[..., c].astype(np.float32)).resize((width, height), Image.LANCZOS) for c in range(4)]
    out = np.clip(np.stack([np.asarray(p, dtype=float) for p in planes], axis=-1), 0, 1)
    out[..., :3] = np.clip(out[..., :3] / np.maximum(out[..., 3:], 1e-4), 0, 1)
    return out


def over(top, bottom):
    ta, ba = top[..., 3:], bottom[..., 3:]
    alpha = ta + ba * (1 - ta)
    colour = top[..., :3] * ta + bottom[..., :3] * ba * (1 - ta)
    return np.concatenate([colour / np.maximum(alpha, 1e-6), alpha], axis=-1)


def solid(colour, alpha):
    return np.concatenate([np.broadcast_to(colour, alpha.shape + (3,)), alpha[..., None]], axis=-1)


# ---------- cutting generated images ----------

def clean(pixels, min_area=150):
    """Drops near-zero alpha haze and specks, makes near-opaque pixels opaque, and takes rim colour from inside the shape."""
    out = pixels.copy()
    alpha = np.clip((out[..., 3] * 255 - 10) / 235, 0, 1)
    labels, count = ndimage.label(alpha > 0)
    areas = ndimage.sum(alpha > 0.5, labels, range(1, count + 1))
    alpha[~np.isin(labels, 1 + np.flatnonzero(areas >= min_area))] = 0
    inside = ndimage.distance_transform_edt(alpha < 0.98, return_distances=False, return_indices=True)
    out[..., :3] = out[inside[0], inside[1], :3]
    out[..., 3] = alpha
    return out


def bounds(pixels):
    rows, cols = np.nonzero(pixels[..., 3] > 0.05)
    return cols.min(), rows.min(), cols.max() + 1, rows.max() + 1


def crop(pixels, box):
    x0, y0, x1, y1 = box
    return pixels[y0:y1, x0:x1]


def place(pixels, size, fit):
    """Scales so the longest side is `fit` and centres it on a transparent square."""
    height, width = pixels.shape[:2]
    scale = fit / max(width, height)
    art = resize(pixels, round(width * scale), round(height * scale))
    canvas = np.zeros((size, size, 4))
    y, x = (size - art.shape[0]) // 2, (size - art.shape[1]) // 2
    canvas[y:y + art.shape[0], x:x + art.shape[1]] = art
    return canvas


def cells(sheet, columns=3, rows=2):
    h, w = sheet.shape[0] // rows, sheet.shape[1] // columns
    return [sheet[r * h:(r + 1) * h, c * w:(c + 1) * w] for r in range(rows) for c in range(columns)]


def recolour_blue(pixels):
    """Maps the generated deep blue to a brighter cobalt that reads on white and on navy. Coral parts stay as they are."""
    light = pixels[..., :3] @ np.array([0.2126, 0.7152, 0.0722])
    stops = [0.02, 0.10, 0.19, 0.34, 0.80]
    ramp = np.stack([rgb(c) for c in ("#1F3DB8", "#2A50DC", "#3A66F2", "#5F8BFF", "#E6EEFF")])
    cobalt = np.stack([np.interp(light, stops, ramp[:, c]) for c in range(3)], axis=-1)
    out = pixels.copy()
    out[..., :3] = mix(pixels[..., :3], cobalt, pixels[..., 2] > pixels[..., 0])
    return out


def build_icons(raw, out):
    heart, heart_empty, clock, hint, freeze, _ = [clean(c) for c in cells(load(raw / "icons_a.png"))]
    pause, play, restart, sound_on, sound_off, _ = [recolour_blue(clean(c)) for c in cells(load(raw / "icons_b.png"))]

    heart = crop(heart, bounds(heart))
    heart_empty = crop(heart_empty, bounds(heart_empty))
    heart_empty = resize(heart_empty, heart.shape[1], heart.shape[0])
    for name, art, fit in (("heart", heart, 236), ("heart_empty", heart_empty, 236)):
        save(place(art, 256, fit), out / f"icon_{name}.png")

    for name, art, fit in (("clock", clock, 244), ("hint", hint, 244), ("freeze", freeze, 244),
                           ("pause", pause, 196), ("play", play, 204), ("restart", restart, 224)):
        save(place(crop(art, bounds(art)), 256, fit), out / f"icon_{name}.png")

    # Both loudspeakers keep one scale and one position, so toggling sound does not make the icon jump.
    boxes = [bounds(sound_on), bounds(sound_off)]
    width = max(b[2] - b[0] for b in boxes)
    for name, art, box in (("sound_on", sound_on, boxes[0]), ("sound_off", sound_off, boxes[1])):
        save(place(crop(art, (box[0], box[1], box[0] + width, box[3])), 256, 240), out / f"icon_{name}.png")


def cool_white_confetti(pixels):
    """The white confetti came out cream, which looks dirty on a white popup. Tints those separate pieces pale blue."""
    out = pixels.copy()
    labels, count = ndimage.label(out[..., 3] > 0)
    spread = out[..., :3].max(axis=-1) - out[..., :3].min(axis=-1)
    pale = 1 + np.flatnonzero(ndimage.mean(spread, labels, range(1, count + 1)) < 0.25)
    tinted = np.minimum(out[..., 2:3] ** 0.5 * 1.08, 1) * rgb("#C4D8FF")
    out[..., :3] = np.where(np.isin(labels, pale)[..., None], tinted, out[..., :3])
    return out


def level_crack(canvas):
    """The dark inside of the crack had a stray notch at its open end. Fills it from behind, in final 768 px coordinates."""
    n, size = SUPERSAMPLE, canvas.shape[0]
    patch = Image.new("L", (size * n, size * n))
    ImageDraw.Draw(patch).polygon([(x * n, y * n) for x, y in ((367, 172), (372, 177), (384, 212), (374, 250), (350, 250))], fill=255)
    alpha = np.asarray(patch.resize((size, size), Image.BOX), dtype=float) / 255
    return over(canvas, solid(rgb("#1B2850"), alpha))


def build_popup_art(raw, out):
    for name in ("art_win", "art_lose_hearts", "art_lose_time"):
        art = clean(load(raw / f"{name}.png"))
        if name == "art_win":
            art = cool_white_confetti(art)
        art = place(crop(art, bounds(art)), 768, 744)
        if name == "art_lose_hearts":
            art = level_crack(art)
        save(art, out / f"{name}.png")


# ---------- drawing with signed distances ----------

class Shape:
    """A rounded rectangle in final pixels, sampled on a supersampled canvas. `depth` is positive inside."""

    def __init__(self, canvas, box, radius):
        width, height = canvas
        x0, y0, x1, y1 = box
        step = 1 / SUPERSAMPLE
        y, x = np.mgrid[step / 2:height:step, step / 2:width:step]
        px, py = x - (x0 + x1) / 2, y - (y0 + y1) / 2
        qx, qy = np.abs(px) - (x1 - x0) / 2 + radius, np.abs(py) - (y1 - y0) / 2 + radius
        ox, oy = np.maximum(qx, 0), np.maximum(qy, 0)
        outside = np.hypot(ox, oy)
        self.depth = radius - outside - np.minimum(np.maximum(qx, qy), 0)
        corner = (qx > 0) & (qy > 0)
        facing = np.where(corner, oy / np.maximum(outside, 1e-6), (qy >= qx).astype(float))
        self.up = -np.sign(py) * facing      # 1 on the top edge, -1 on the bottom edge, 0 on the sides
        self.mask = (self.depth > 0).astype(float)

    def rim(self, start, end):
        """1 at `start` pixels inside the edge, falling smoothly to 0 at `end`."""
        return 1 - smoothstep(start, end, self.depth)


def downsample(pixels):
    n = SUPERSAMPLE
    pre = pixels.copy()
    pre[..., :3] *= pre[..., 3:]
    h, w = pre.shape[0] // n, pre.shape[1] // n
    pre = pre.reshape(h, n, w, n, 4).mean(axis=(1, 3))
    pre[..., :3] /= np.maximum(pre[..., 3:], 1e-6)
    return pre


def draw_plate(canvas, box, radius, face, light, shade, side, lip, bevel, shadow, gloss=0.0):
    """A raised plate: soft shadow, darker side below, and a face whose shading stays within `bevel` of the edge."""
    x0, y0, x1, y1 = box
    top = Shape(canvas, (x0, y0, x1, y1 - lip), radius)
    body = Shape(canvas, box, radius)
    blur, drop, strength = shadow
    fall = Shape(canvas, (x0 + 2, y0 + drop, x1 - 2, y1 + drop), radius).mask
    fall = ndimage.gaussian_filter(fall, blur * SUPERSAMPLE) * strength

    colour = np.broadcast_to(face, top.depth.shape + (3,))
    colour = mix(colour, light, top.rim(0, bevel) * np.clip(top.up, 0, 1))
    colour = mix(colour, shade, top.rim(0, bevel) * np.clip(-top.up, 0, 1))
    colour = mix(colour, np.ones(3), gloss * top.rim(2, 5) * smoothstep(0.5, 2, top.depth) * np.clip(top.up, 0, 1))

    lower = mix(np.broadcast_to(side, colour.shape), side * 0.86, body.rim(0, 5) * np.clip(-body.up, 0, 1))
    result = solid(rgb("#1E3A7A"), fall)
    result = over(np.concatenate([lower, body.mask[..., None]], axis=-1), result)
    return downsample(over(np.concatenate([colour, top.mask[..., None]], axis=-1), result))


def build_plates(out):
    white, ice, ice_side = rgb("#FFFFFF"), rgb("#E3ECFC"), rgb("#B4C7EC")
    # Every face is centred on its canvas, so a centred label or icon sits in the middle of the face, not of the shadow.
    plates = {
        "button_primary": dict(canvas=(256, 204), box=(12, 30, 244, 186), radius=70, face=rgb("#FFC42E"), light=rgb("#FFE07A"),
                               shade=rgb("#FFB014"), side=rgb("#E08A00"), lip=12, bevel=60, shadow=(6, 5, 0.30), gloss=0.75),
        "button_secondary": dict(canvas=(256, 204), box=(12, 30, 244, 186), radius=70, face=rgb("#E9F0FE"), light=white,
                                 shade=rgb("#D6E2FA"), side=rgb("#A6BBE6"), lip=12, bevel=60, shadow=(6, 5, 0.24), gloss=0.9),
        "button_round": dict(canvas=(208, 208), box=(24, 24, 184, 194), radius=80, face=rgb("#F7FAFF"), light=white,
                             shade=rgb("#DCE7FB"), side=ice_side, lip=10, bevel=64, shadow=(5, 4, 0.26), gloss=0.9),
        "panel_popup": dict(canvas=(320, 352), box=(32, 54, 288, 310), radius=60, face=rgb("#FAFCFF"), light=white,
                            shade=ice, side=ice_side, lip=12, bevel=44, shadow=(13, 14, 0.30)),
        "panel_hud": dict(canvas=(144, 128), box=(12, 19, 132, 115), radius=38, face=rgb("#FAFCFF"), light=white,
                          shade=ice, side=ice_side, lip=6, bevel=26, shadow=(5, 4, 0.22)),
    }
    for name, spec in plates.items():
        save(draw_plate(**spec), out / f"{name}.png")


def tile_field(width, height, pitch, radius, strength, seed):
    """Embossed rounded tiles on a centred grid. `strength(x, y)` sets how visible each tile is. Returns lighten, darken."""
    n, rng = 2, np.random.default_rng(seed)
    y, x = (np.mgrid[0:height * n, 0:width * n] + 0.5) / n
    gx, gy = (x - width / 2) / pitch + 0.5, (y - height / 2) / pitch + 0.5
    ix, iy = np.floor(gx).astype(int), np.floor(gy).astype(int)
    half = pitch * 0.5 - pitch * 0.035
    px, py = (gx - ix - 0.5) * pitch, (gy - iy - 0.5) * pitch
    qx, qy = np.abs(px) - half + radius, np.abs(py) - half + radius
    depth = radius - np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) - np.minimum(np.maximum(qx, qy), 0)
    jitter = rng.uniform(0.45, 1.0, (64, 64))[iy % 64, ix % 64]
    power = strength(ix * pitch / (width / 2), iy * pitch / (height / 2)) * jitter
    edge = np.exp(-np.clip(depth, 0, None) / (pitch * 0.05)) * (depth > 0)
    slope = np.clip(-py / half, -1, 1)
    lighten = power * (0.45 * smoothstep(0, 1.5, depth) + 0.55 * edge * np.clip(slope, 0, 1))
    darken = power * (0.5 * edge * np.clip(-slope, 0, 1)
                      + 0.5 * np.exp(-np.clip(-depth, 0, None) / (pitch * 0.02)) * (depth <= 0) * np.clip(-slope, 0, 1))
    return [p.reshape(height, n, width, n).mean(axis=(1, 3)) for p in (lighten, darken)]


def build_background(out):
    """The grid pitch makes seven whole tiles fit a 9:19.5 crop, and tiles also reach the corners of a 3:4 crop."""
    width, height = 1152, 2048
    strength = lambda x, y: smoothstep(0.75, 1.25, np.hypot(np.abs(x) * 0.95, np.abs(y) * 0.80)) * smoothstep(0.05, 0.5, np.abs(y))
    lighten, darken = tile_field(width, height, 135, 34, strength, seed=5)
    t = np.linspace(0, 1, height)[:, None].repeat(width, axis=1)
    colour = mix(np.broadcast_to(rgb("#E8F1FE"), (height, width, 3)), rgb("#D2DFF8"), t)
    colour = mix(colour, rgb("#FFFFFF"), lighten * 0.85)
    colour = mix(colour, rgb("#9DB6E8"), darken * 0.60)
    save(colour, out / "background.png", opaque=True)


def build_app_icon(raw, out):
    size = 1024
    y, x = (np.mgrid[0:size, 0:size] + 0.5) / size
    colour = mix(np.broadcast_to(rgb("#4C7BFF"), (size, size, 3)), rgb("#2442C4"), smoothstep(0, 1.05, y))
    colour = mix(colour, rgb("#6E97FF"), 0.55 * np.exp(-((x - 0.5) ** 2 + (y - 0.36) ** 2) / 0.09))
    lighten, darken = tile_field(size, size, 256, 62, lambda gx, gy: np.full_like(gx, 0.75, dtype=float), seed=11)
    colour = mix(colour, rgb("#8FB0FF"), lighten * 0.22)
    colour = mix(colour, rgb("#14256F"), darken * 0.40)
    save(colour, out / "app_icon_background.png", opaque=True)

    emblem = clean(load(raw / "app_icon.png"))
    emblem = crop(emblem, bounds(emblem))
    rows, cols = np.nonzero(emblem[..., 3] > 0.5)
    h, w = emblem.shape[:2]
    reach = np.hypot(rows - h / 2, cols - w / 2).max()
    safe_radius = 0.30 * size      # Android keeps only a circle of radius 33/108 in every launcher shape
    foreground = place(emblem, size, round(max(h, w) * safe_radius / reach))
    save(foreground, out / "app_icon_foreground.png")

    hero = place(emblem, size, 850)
    shadow = ndimage.gaussian_filter(np.roll(hero[..., 3], 26, axis=0), 22) * 0.45
    scene = np.concatenate([colour, np.ones((size, size, 1))], axis=-1)
    save(over(hero, over(solid(rgb("#0E1C5C"), shadow), scene)), out / "app_icon.png", opaque=True)


if __name__ == "__main__":
    raw_folder, out_folder = Path(sys.argv[1]), Path(sys.argv[2])
    out_folder.mkdir(parents=True, exist_ok=True)
    build_icons(raw_folder, out_folder)
    build_popup_art(raw_folder, out_folder)
    build_plates(out_folder)
    build_background(out_folder)
    build_app_icon(raw_folder, out_folder)
