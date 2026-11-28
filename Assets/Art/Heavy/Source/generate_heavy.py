"""
Heavy soldier sprite generator (blue = P1, red = P2).
Reuses the knight helpers: same 64x64 frames, outline, palette and feet pivot.
Drawn facing right; red is mirrored to face left. Same three animations as the knights
(idle / swing / shield) so it works with KnightAnimator and KnightVisualInput.

Run:  python3 generate_heavy.py <output folder>      (needs generate_knights.py beside it)
"""
import math
import os
import random
from PIL import Image

import generate_knights as gk
from generate_knights import W, H, CX, GROUND, Canvas, COMMON, TEAMS, hexc, R, finalize, draw_shadow


# ------------------------------------------------------------ pieces
def draw_legs(c, pal, step):
    def back(d):
        x = CX - 8 - step // 2
        d.rectangle((x, 46, x + 5, 54), fill=pal['steel_d'])
        d.line([(x, 46), (x, 54)], fill=pal['steel'])
        d.rectangle((x - 1, 55, x + 6, GROUND - 1), fill=pal['leather_d'])
        d.line([(x - 1, 55), (x + 6, 55)], fill=pal['leather'])

    def front(d):
        x = CX + 2 + step
        d.rectangle((x, 46, x + 5, 54), fill=pal['steel'])
        d.line([(x + 5, 46), (x + 5, 54)], fill=pal['steel_d'])
        d.line([(x + 1, 47), (x + 1, 52)], fill=pal['steel_l'])
        d.rectangle((x, 55, x + 8, GROUND - 1), fill=pal['leather_d'])
        d.line([(x, 55), (x + 8, 55)], fill=pal['leather'])
    c.part(back)
    c.part(front)


def draw_torso(c, pal, lean, b):
    hl = lean // 2
    top = 30 + b

    def f(d):
        d.polygon([(CX - 9 + lean, top), (CX + 9 + lean, top), (CX + 10 + hl, 47), (CX - 10 + hl, 47)],
                  fill=pal['steel'])
        d.polygon([(CX - 9 + lean, top), (CX - 4 + lean, top), (CX - 4 + hl, 47), (CX - 10 + hl, 47)],
                  fill=pal['steel_d'])
        d.line([(CX + 7 + lean, top + 1), (CX + 9 + hl, 45)], fill=pal['steel_l'])
        # team-colour tabard over the plate
        d.polygon([(CX - 3 + lean, top + 2), (CX + 4 + lean, top + 2), (CX + 5 + hl, 47), (CX - 4 + hl, 47)],
                  fill=pal['main'])
        d.polygon([(CX - 3 + lean, top + 2), (CX - 1 + lean, top + 2), (CX - 1 + hl, 47), (CX - 4 + hl, 47)],
                  fill=pal['dark'])
        d.line([(CX + 1 + lean, top + 3), (CX + 1 + hl, 46)], fill=pal['gold'])
        d.line([(CX - 10 + hl, 46), (CX + 10 + hl, 46)], fill=pal['gold_d'])
        # belt + buckle
        d.rectangle((CX - 10 + hl, 41, CX + 10 + hl, 43), fill=pal['leather_d'])
        d.rectangle((CX - 1 + hl, 40, CX + 3 + hl, 44), fill=pal['gold'])
        d.rectangle((CX + hl, 41, CX + 2 + hl, 43), fill=pal['gold_d'])
    c.part(f)


def draw_pauldron(c, pal, x, y):
    def f(d):
        d.ellipse((x - 4, y - 3, x + 4, y + 4), fill=pal['steel'])
        d.ellipse((x - 4, y + 1, x + 4, y + 4), fill=pal['steel_d'])
        d.line([(x - 2, y - 2), (x + 1, y - 2)], fill=pal['steel_l'])
        d.point((x, y + 1), fill=pal['gold'])
    c.part(f)


def draw_helm(c, pal, lean, b):
    hx, hy = CX + 1 + lean, 22 + b

    def plume(d):
        d.polygon([(hx - 2, hy - 7), (hx - 8, hy - 13), (hx - 14, hy - 10), (hx - 11, hy - 4), (hx - 6, hy - 3)],
                  fill=pal['main'])
        d.polygon([(hx - 2, hy - 7), (hx - 8, hy - 13), (hx - 6, hy - 8)], fill=pal['light'])
        d.polygon([(hx - 14, hy - 10), (hx - 11, hy - 4), (hx - 9, hy - 6)], fill=pal['dark'])
    c.part(plume)

    def helm(d):
        d.ellipse((hx - 8, hy - 8, hx + 8, hy + 8), fill=pal['steel_d'])
        d.ellipse((hx - 7, hy - 8, hx + 6, hy + 6), fill=pal['steel'])
        d.ellipse((hx - 5, hy - 7, hx, hy - 3), fill=pal['steel_l'])
        d.rectangle((hx + 1, hy - 1, hx + 8, hy + 1), fill=pal['face_dark'])        # visor slit
        d.line([(hx + 1, hy - 2), (hx + 8, hy - 2)], fill=pal['steel_d'])
        d.point((hx + 5, hy + 4), fill=pal['face_dark'])
        d.point((hx + 7, hy + 4), fill=pal['face_dark'])
        d.line([(hx + 3, hy + 2), (hx + 3, hy + 6)], fill=pal['steel_d'])            # cheek plate edge
    c.part(helm)


def draw_arm(c, pal, shoulder, hand):
    def f(d):
        d.line([shoulder, hand], fill=pal['steel_d'], width=5)
        d.line([shoulder, hand], fill=pal['steel'], width=3)
        d.line([shoulder, hand], fill=pal['steel_l'], width=1)
    c.part(f)


def draw_hammer(c, pal, hand, ang_deg, reach=17):
    ang = math.radians(ang_deg)
    u = (math.cos(ang), math.sin(ang))
    v = (-u[1], u[0])
    hx, hy = hand

    def P(t, s=0.0):
        return (hx + u[0] * t + v[0] * s, hy + u[1] * t + v[1] * s)

    def f(d):
        d.line([P(-3), P(reach)], fill=pal['leather'], width=2)
        d.line([P(-3, -0.8), P(reach - 2, -0.8)], fill=hexc('#8a5c38'), width=1)
        d.ellipse((P(-3)[0] - 1, P(-3)[1] - 1, P(-3)[0] + 1, P(-3)[1] + 1), fill=pal['gold'])
        d.polygon([P(reach - 5, -6), P(reach + 2, -6), P(reach + 2, 6), P(reach - 5, 6)], fill=pal['steel'])
        d.polygon([P(reach - 5, -6), P(reach + 2, -6), P(reach + 2, -3), P(reach - 5, -3)], fill=pal['steel_l'])
        d.polygon([P(reach - 5, 3), P(reach + 2, 3), P(reach + 2, 6), P(reach - 5, 6)], fill=pal['steel_d'])
        d.polygon([P(reach + 2, -1.5), P(reach + 5, 0), P(reach + 2, 1.5)], fill=pal['steel_l'])      # spike
        d.line([P(reach - 5, 0), P(reach + 1, 0)], fill=pal['gold_d'], width=1)                      # band
    c.part(f)

    def glove(d):
        d.rectangle((R(hx) - 2, R(hy) - 2, R(hx) + 2, R(hy) + 2), fill=pal['steel_d'])
        d.rectangle((R(hx) - 2, R(hy) - 2, R(hx) + 1, R(hy) + 1), fill=pal['steel'])
        d.point((R(hx) - 2, R(hy) - 2), fill=pal['steel_l'])
    c.part(glove)
    return P(reach + 2)


def dust(c, pts, seed):
    rnd = random.Random(seed)

    def f(d):
        for (x, y, r) in pts:
            col = rnd.choice([hexc('#cdbf9f'), hexc('#a89a7c'), hexc('#e6dcc3')])
            d.ellipse((x - r, y - r, x + r, y + r), fill=col)
    c.part(f, outline=False)


# ------------------------------------------------------------ pose renderer
def render(team, pose):
    pal = {**COMMON, **TEAMS[team]}
    c = Canvas(pal['outline'])
    b, lean, step = pose.get('b', 0), pose.get('lean', 0), pose.get('step', 0)
    t = pose.get('shield', 0.0)
    glint = pose.get('glint', False)
    arc = pose.get('arc')

    sh_front = (CX + 9 + lean, 34 + b)
    sh_back = (CX - 8 + lean, 34 + b)

    draw_shadow(c, pal, step + 2)

    if t < 0.2:                                         # shield on the back, edge-on
        gk.draw_arm(c, pal, 0, b, sh_back, (CX - 12, 43 + b))
        gk.draw_shield(c, pal, CX - 14, 42 + b, 7)

    draw_legs(c, pal, step)
    draw_pauldron(c, pal, CX - 9 + lean, 33 + b)
    draw_torso(c, pal, lean, b)
    draw_helm(c, pal, lean, b)

    dx, dy = pose['hand']
    hand = (sh_front[0] + dx, sh_front[1] + dy)
    draw_arm(c, pal, sh_front, hand)
    if arc:
        gk.draw_arc(c, pal, arc[0], arc[1], thick=arc[2], center=(CX + 8, 34), radius=25)
    if pose.get('dust'):
        # the hammer head lands about 22px along the handle from the hand
        a = math.radians(pose['ang'])
        px = R(hand[0] + 20 * math.cos(a)); py = min(R(hand[1] + 20 * math.sin(a)), GROUND - 1)
        dust(c, [(px - 2, py, 2), (px + 3, py - 2, 3), (px + 6, py + 1, 2), (px - 6, py - 3, 2), (px + 1, py - 6, 2)],
             pose.get('seed', 1))
    draw_hammer(c, pal, hand, pose['ang'])
    draw_pauldron(c, pal, sh_front[0], sh_front[1] - 1)

    if t >= 0.2:                                        # raised shield, in front
        sx = (CX - 10) + 22 * t + lean
        sy = 41 - 5 * t + b
        w = R(7 + 5 * t)
        if t < 0.8:
            gk.draw_arm(c, pal, 0, b, sh_back, (R(sx), R(sy)))
        gk.draw_shield(c, pal, sx, sy, w, glint=glint)
    return c.img


IDLE = [
    dict(b=0, hand=(5, 6), ang=-58),
    dict(b=0, hand=(5, 6), ang=-56),
    dict(b=1, hand=(5, 6), ang=-54),
    dict(b=1, hand=(5, 6), ang=-56),
]

SWING = [
    dict(b=0, lean=-1, hand=(3, -1), ang=-105),                                             # lift
    dict(b=1, lean=-3, step=-1, hand=(-2, -6), ang=-150),                                   # wind-up peak, head behind
    dict(b=0, lean=1, step=1, hand=(4, -5), ang=-98, arc=(-150, -92, 4)),                   # swing starts
    dict(b=0, lean=2, step=2, hand=(3, 0), ang=-40, arc=(-115, -25, 7)),                    # smash comes down
    dict(b=2, lean=2, step=2, hand=(4, 8), ang=50, arc=(-45, 40, 4), dust=True, seed=3),    # IMPACT
    dict(b=1, lean=2, step=2, hand=(4, 9), ang=54, dust=True, seed=5),                      # hold
    dict(b=0, lean=0, hand=(5, 6), ang=-50),                                                # settle
]

SHIELD = [
    dict(b=0, lean=0, hand=(2, 9), ang=10, shield=0.35),
    dict(b=1, lean=1, hand=(2, 10), ang=28, shield=0.7),
    dict(b=1, lean=1, hand=(2, 10), ang=38, shield=1.0, glint=True),
    dict(b=1, lean=1, hand=(2, 10), ang=38, shield=1.0),
]
ANIMS = [('idle', IDLE), ('swing', SWING), ('shield', SHIELD)]


def build(out):
    sheets = {}
    for team in TEAMS:
        folder = f'{out}/Sprites/{team.capitalize()}'
        os.makedirs(folder, exist_ok=True)
        rows = []
        for name, poses in ANIMS:
            row = []
            for i, pose in enumerate(poses):
                img = finalize(team, render(team, pose))
                img.save(f'{folder}/heavy_{team}_{name}_{i:02d}.png')
                row.append(img)
            rows.append(row)
        sheet = Image.new('RGBA', (7 * W, 3 * H), (0, 0, 0, 0))
        for r, row in enumerate(rows):
            for i, im in enumerate(row):
                sheet.paste(im, (i * W, r * H))
        os.makedirs(f'{out}/Sheets', exist_ok=True)
        sheet.save(f'{out}/Sheets/heavy_{team}_sheet.png')
        sheets[team] = rows
    return sheets


if __name__ == '__main__':
    import sys
    build(sys.argv[1] if len(sys.argv) > 1 else 'Heavy')
    print('done')
