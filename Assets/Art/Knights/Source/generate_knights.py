"""
Knight sprite generator (blue = P1, red = P2).

Draws every frame with code, pixel by pixel (no anti-aliasing), so the art is
original and easy to tweak: change a palette colour or a pose number, re-run,
and re-import into Unity.

Frames are 64x64. Both knights are DRAWN facing right; the red knight is then
mirrored so it faces left (like P2 in the reference render). The feet sit at
GROUND, which is where the Unity pivot goes (see PIVOT_Y).
"""
import math
import os
import numpy as np
from PIL import Image, ImageDraw, ImageChops, ImageOps

W = H = 64
CX = 32          # horizontal centre of the character
GROUND = 58      # y of the bottom of the boots
PIVOT_Y = (H - GROUND) / H   # Unity pivot (fraction from the bottom)


def hexc(h, a=255):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (a,)


COMMON = dict(
    outline=hexc('#14121c'),
    skin=hexc('#f2c9a0'), skin_d=hexc('#c99870'),
    steel=hexc('#c9cfdb'), steel_l=hexc('#f4f7fb'), steel_d=hexc('#8a93a6'),
    gold=hexc('#f0b23a'), gold_d=hexc('#b9801f'),
    leather=hexc('#6a452a'), leather_d=hexc('#3a2616'),
    face_dark=hexc('#1f1a26'), cross=hexc('#f28a2a'),
    shadow=hexc('#000000', 90),
)
TEAMS = {
    'blue': dict(main=hexc('#3a63c4'), light=hexc('#6f9cf0'), dark=hexc('#27418a'),
                 deep=hexc('#1a2a5c'), arc=hexc('#e6f6ff'), arc2=hexc('#8fc4ff')),
    'red': dict(main=hexc('#c43a3a'), light=hexc('#f07a66'), dark=hexc('#8a2727'),
                deep=hexc('#4a1616'), arc=hexc('#fff1df'), arc2=hexc('#ffa58f')),
}


class Canvas:
    """Stack of parts. Each part gets a 1px dark outline against what is below."""

    def __init__(self, outline):
        self.img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        self.outline = outline

    def part(self, fn, outline=True):
        layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        fn(ImageDraw.Draw(layer))
        if outline:
            a = np.array(layer)[:, :, 3] > 0
            dil = a.copy()
            dil[1:, :] |= a[:-1, :]
            dil[:-1, :] |= a[1:, :]
            dil[:, 1:] |= a[:, :-1]
            dil[:, :-1] |= a[:, 1:]
            ring = dil & ~a
            ol = np.zeros((H, W, 4), dtype=np.uint8)
            ol[ring] = self.outline
            self.img = Image.alpha_composite(self.img, Image.fromarray(ol, 'RGBA'))
        self.img = Image.alpha_composite(self.img, layer)


def R(v):
    return int(round(v))


# ----------------------------------------------------------------- pieces
def draw_shadow(c, pal, step):
    def f(d):
        d.ellipse((CX - 13, GROUND - 3, CX + 13 + max(step, 0), GROUND + 2), fill=pal['shadow'])
    c.part(f, outline=False)


def draw_legs(c, pal, step, b):
    def back(d):
        x = CX - 6 - step // 2
        d.rectangle((x, 47, x + 3, 54), fill=pal['deep'])
        d.rectangle((x, 55, x + 4, GROUND - 1), fill=pal['leather_d'])
        d.rectangle((x, 55, x + 4, 55), fill=pal['leather'])

    def front(d):
        x = CX + 2 + step
        d.rectangle((x, 47, x + 3, 54), fill=pal['dark'])
        d.rectangle((x, 55, x + 6, GROUND - 1), fill=pal['leather_d'])
        d.rectangle((x, 55, x + 6, 55), fill=pal['leather'])
    c.part(back)
    c.part(front)


def draw_hood_tail(c, pal, lean, b):
    hx, hy = CX + 1 + lean, 25 + b

    def f(d):
        d.polygon([(hx - 6, hy), (hx - 12, hy + 8), (hx - 5, hy + 8)], fill=pal['dark'])
    c.part(f)


def draw_torso(c, pal, lean, b):
    top = 31 + b
    hl = lean // 2

    def f(d):
        pts = [(CX - 7 + lean, top), (CX + 7 + lean, top), (CX + 9 + hl, 47), (CX - 9 + hl, 47)]
        d.polygon(pts, fill=pal['main'])
        # shaded left third + lit right edge
        d.polygon([(CX - 7 + lean, top), (CX - 3 + lean, top), (CX - 3 + hl, 47), (CX - 9 + hl, 47)],
                  fill=pal['dark'])
        d.line([(CX + 6 + lean, top + 1), (CX + 8 + hl, 46)], fill=pal['light'], width=1)
        # gold hem + belt + buckle
        d.line([(CX - 9 + hl, 46), (CX + 9 + hl, 46)], fill=pal['gold_d'], width=1)
        d.rectangle((CX - 8 + hl, 41, CX + 8 + hl, 43), fill=pal['leather_d'])
        d.rectangle((CX + 1 + hl, 40, CX + 4 + hl, 44), fill=pal['gold'])
        d.rectangle((CX + 2 + hl, 41, CX + 3 + hl, 43), fill=pal['gold_d'])
        # centre trim
        d.line([(CX - 1 + lean, top + 1), (CX - 1 + hl, 40)], fill=pal['gold'], width=1)
    c.part(f)


def draw_head(c, pal, lean, b):
    hx, hy = CX + 1 + lean, 25 + b

    def f(d):
        d.ellipse((hx - 7, hy - 7, hx + 7, hy + 7), fill=pal['dark'])            # hood shadow
        d.ellipse((hx - 6, hy - 7, hx + 6, hy + 5), fill=pal['main'])            # hood body
        d.ellipse((hx - 4, hy - 6, hx + 1, hy - 3), fill=pal['light'])           # top highlight
        # face opening
        d.ellipse((hx + 1, hy - 3, hx + 8, hy + 4), fill=pal['face_dark'])
        d.ellipse((hx + 2, hy - 2, hx + 8, hy + 4), fill=pal['skin'])
        d.line([(hx + 3, hy + 4), (hx + 7, hy + 4)], fill=pal['skin_d'], width=1)
        # eyes
        d.rectangle((hx + 4, hy - 1, hx + 4, hy), fill=pal['face_dark'])
        d.rectangle((hx + 7, hy - 1, hx + 7, hy), fill=pal['face_dark'])
        # gold trim on the hood rim
        d.line([(hx + 1, hy - 4), (hx + 5, hy - 3)], fill=pal['gold'], width=1)
    c.part(f)


def draw_arm(c, pal, a, b, shoulder, hand):
    def f(d):
        d.line([shoulder, hand], fill=pal['main'], width=4)
        d.line([shoulder, hand], fill=pal['light'], width=1)
    c.part(f)


def draw_sword(c, pal, hand, ang_deg, reach=18):
    ang = math.radians(ang_deg)
    u = (math.cos(ang), math.sin(ang))
    v = (-u[1], u[0])
    hx, hy = hand

    def P(t, s=0.0):
        return (hx + u[0] * t + v[0] * s, hy + u[1] * t + v[1] * s)

    def f(d):
        # grip + pommel
        d.line([P(-2), P(2)], fill=pal['leather_d'], width=2)
        d.ellipse((P(-3)[0] - 1, P(-3)[1] - 1, P(-3)[0] + 1, P(-3)[1] + 1), fill=pal['gold'])
        # crossguard
        d.line([P(2.5, -3.2), P(2.5, 3.2)], fill=pal['gold'], width=2)
        # blade (tapered)
        d.polygon([P(3.5, -1.6), P(3.5, 1.6), P(reach - 2, 1.0), P(reach, 0), P(reach - 2, -1.0)],
                  fill=pal['steel'])
        d.line([P(4.5, -0.6), P(reach - 2, -0.4)], fill=pal['steel_l'], width=1)
        d.line([P(4.5, 1.0), P(reach - 3, 0.8)], fill=pal['steel_d'], width=1)
    c.part(f)

    def glove(d):
        d.rectangle((R(hx) - 1, R(hy) - 1, R(hx) + 1, R(hy) + 1), fill=pal['steel_d'])
        d.point((R(hx) - 1, R(hy) - 1), fill=pal['steel'])
    c.part(glove)


def draw_shield(c, pal, cx, cy, w, glint=False):
    """Heater shield centred on (cx, cy), w pixels wide."""
    hw = w / 2.0
    top, mid, bot = cy - 7, cy + 1, cy + 8

    def outer(d, inset):
        d.polygon([(cx - hw + inset, top + inset), (cx + hw - inset, top + inset),
                   (cx + hw - inset, mid), (cx, bot - inset * 1.4), (cx - hw + inset, mid)],
                  fill=outer.color)

    def f(d):
        outer.color = pal['steel']
        outer(d, 0)
        outer.color = pal['dark'] if w >= 7 else pal['steel_d']
        outer(d, 1.5 if w >= 7 else 1)
        if w >= 9:
            d.rectangle((R(cx) - 1, R(top) + 3, R(cx), R(bot) - 4), fill=pal['cross'])
            d.rectangle((R(cx - hw) + 3, R(cy) - 3, R(cx + hw) - 3, R(cy) - 2), fill=pal['cross'])
            d.point((R(cx) - 1, R(top) + 3), fill=pal['gold'])
        d.line([(R(cx - hw) + 1, R(top) + 1), (R(cx - hw) + 1, R(mid) - 1)], fill=pal['steel_l'], width=1)
    c.part(f)

    if glint:
        gx, gy = R(cx + hw - 1), R(top) + 1

        def g(d):
            for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1), (2, 0), (-2, 0), (0, 2), (0, -2)]:
                d.point((gx + dx, gy + dy), fill=pal['steel_l'])
        c.part(g, outline=False)


def draw_arc(c, pal, a0, a1, thick, center=(CX + 6, 34), radius=23):
    """Crescent slash effect between angles a0..a1 (degrees)."""
    if thick <= 0:
        return
    pts_out, pts_in, pts_glow = [], [], []
    n = 18
    for i in range(n + 1):
        t = i / n
        a = math.radians(a0 + (a1 - a0) * t)
        k = math.sin(math.pi * t) ** 0.8
        ro = radius
        ri = radius - thick * k
        rg = radius + 1.2 * k
        pts_out.append((center[0] + ro * math.cos(a), center[1] + ro * math.sin(a)))
        pts_in.append((center[0] + ri * math.cos(a), center[1] + ri * math.sin(a)))
        pts_glow.append((center[0] + rg * math.cos(a), center[1] + rg * math.sin(a)))
    poly = pts_out + pts_in[::-1]
    glow = pts_glow + pts_in[::-1]

    def f(d):
        d.polygon(glow, fill=pal['arc2'])
        d.polygon(poly, fill=pal['arc'])
    c.part(f, outline=False)


# ----------------------------------------------------------------- poses
def render(team, pose):
    pal = {**COMMON, **TEAMS[team]}
    c = Canvas(pal['outline'])
    b = pose.get('b', 0)
    lean = pose.get('lean', 0)
    step = pose.get('step', 0)
    t = pose.get('shield', 0.0)            # 0 = lowered at the back, 1 = raised in front
    glint = pose.get('glint', False)
    arc = pose.get('arc')                  # (a0, a1, thickness)

    sh_front = (CX + 7 + lean, 34 + b)     # sword-arm shoulder
    sh_back = (CX - 6 + lean, 34 + b)      # shield-arm shoulder

    draw_shadow(c, pal, step)

    # shield while lowered: edge-on, behind the body
    if t < 0.2:
        draw_arm(c, pal, 0, b, sh_back, (CX - 10, 43 + b))
        draw_shield(c, pal, CX - 12, 42 + b, 6)

    draw_hood_tail(c, pal, lean, b)
    draw_legs(c, pal, step, b)
    draw_torso(c, pal, lean, b)
    draw_head(c, pal, lean, b)

    # sword arm
    dx, dy = pose['hand']
    hand = (sh_front[0] + dx, sh_front[1] + dy)
    draw_arm(c, pal, 0, b, sh_front, hand)
    if arc:
        draw_arc(c, pal, *arc[:2], thick=arc[2])
    draw_sword(c, pal, hand, pose['ang'])

    # shield while raised / being raised: in front of the body
    if t >= 0.2:
        sx = (CX - 10) + 20 * t + lean
        sy = 42 - 5 * t + b
        w = R(6 + 4 * t)
        if t < 0.8:
            draw_arm(c, pal, 0, b, sh_back, (R(sx), R(sy)))
        draw_shield(c, pal, sx, sy, w, glint=glint)
    return c.img


IDLE = [
    dict(b=0, hand=(5, 4), ang=-55),
    dict(b=0, hand=(5, 4), ang=-52),
    dict(b=1, hand=(5, 4), ang=-49),
    dict(b=1, hand=(5, 4), ang=-52),
]

SWING = [
    dict(b=0, lean=-1, hand=(3, -2), ang=-100),                                    # anticipation
    dict(b=1, lean=-2, step=-1, hand=(-1, -5), ang=-135),                          # wind-up peak
    dict(b=0, lean=1, step=1, hand=(4, -3), ang=-80, arc=(-140, -88, 3)),          # swing starts
    dict(b=0, lean=2, step=2, hand=(5, 2), ang=-28, arc=(-105, -15, 6)),           # impact
    dict(b=1, lean=3, step=2, hand=(5, 8), ang=40, arc=(-50, 38, 4)),              # follow-through
    dict(b=0, lean=1, step=1, hand=(5, 6), ang=15),                                # recover
    dict(b=0, lean=0, hand=(5, 4), ang=-45),                                       # settle
]

SHIELD = [
    dict(b=0, lean=0, hand=(2, 9), ang=-5, shield=0.35),
    dict(b=1, lean=1, hand=(2, 10), ang=15, shield=0.7),
    dict(b=1, lean=1, hand=(2, 10), ang=25, shield=1.0, glint=True),   # lands + flash
    dict(b=1, lean=1, hand=(2, 10), ang=25, shield=1.0),               # steady hold (last frame stays)
]

ANIMS = [('idle', IDLE), ('swing', SWING), ('shield', SHIELD)]


def finalize(team, img):
    if team == 'red':                       # red faces left
        img = ImageOps.mirror(img)
        img = ImageChops.offset(img, 1, 0)  # re-centre after mirroring (pixel centres)
    return img


def build(out):
    frames = {}
    for team in TEAMS:
        os.makedirs(f'{out}/Sprites/{team.capitalize()}', exist_ok=True)
        for name, poses in ANIMS:
            lst = []
            for i, pose in enumerate(poses):
                img = finalize(team, render(team, pose))
                img.save(f'{out}/Sprites/{team.capitalize()}/{team}_{name}_{i:02d}.png')
                lst.append(img)
            frames[(team, name)] = lst
        # sprite sheet: one row per animation
        cols = max(len(p) for _, p in ANIMS)
        sheet = Image.new('RGBA', (cols * W, len(ANIMS) * H), (0, 0, 0, 0))
        for r, (name, _) in enumerate(ANIMS):
            for i, im in enumerate(frames[(team, name)]):
                sheet.paste(im, (i * W, r * H))
        os.makedirs(f'{out}/Sheets', exist_ok=True)
        sheet.save(f'{out}/Sheets/{team}_sheet.png')
    return frames


if __name__ == '__main__':
    import sys
    build(sys.argv[1] if len(sys.argv) > 1 else 'Knights')
    print('done; Unity pivot Y =', round(PIVOT_Y, 4))
