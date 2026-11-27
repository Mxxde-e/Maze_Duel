"""
Mage + fireball sprite generator. Reuses the knight helpers so the mage matches
the knights' proportions, outline, palette and feet position (same pivot).

Run:  python3 generate_mage.py <output folder>
Needs generate_knights.py in the same folder.
"""
import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw

import generate_knights as gk
from generate_knights import W, H, CX, GROUND, Canvas, COMMON, TEAMS, hexc, R, finalize, draw_shadow

FIRE = dict(
    halo=hexc('#ff8a2a', 90), red=hexc('#d8321e'), orange=hexc('#ff7a1f'),
    yellow=hexc('#ffc93a'), core=hexc('#fff3b8'), dark=hexc('#5a1408'),
)


# ------------------------------------------------------------ mage pieces
def draw_boots(c, pal, step):
    def f(d):
        bx = CX - 6 - step // 2
        fx = CX + 3 + step
        d.rectangle((bx, 55, bx + 5, GROUND - 1), fill=pal['leather_d'])
        d.rectangle((fx, 55, fx + 6, GROUND - 1), fill=pal['leather_d'])
        d.line([(bx, 55), (bx + 5, 55)], fill=pal['leather'])
        d.line([(fx, 55), (fx + 6, 55)], fill=pal['leather'])
    c.part(f)


def draw_back_sleeve(c, pal, lean, b):
    def f(d):
        d.polygon([(CX - 6 + lean, 33 + b), (CX - 10 + lean // 2, 45), (CX - 4 + lean // 2, 47), (CX - 3 + lean, 35 + b)],
                  fill=pal['dark'])
        d.rectangle((CX - 9 + lean // 2, 44, CX - 5 + lean // 2, 46), fill=pal['skin'])
    c.part(f)


def draw_robe(c, pal, lean, b):
    hl = lean // 2
    top = 31 + b

    def f(d):
        pts = [(CX - 7 + lean, top), (CX + 7 + lean, top), (CX + 8 + hl, 42),
               (CX + 11 + hl, 55), (CX - 11 + hl, 55), (CX - 8 + hl, 42)]
        d.polygon(pts, fill=pal['main'])
        d.polygon([(CX - 7 + lean, top), (CX - 3 + lean, top), (CX - 3 + hl, 55),
                   (CX - 11 + hl, 55), (CX - 8 + hl, 42)], fill=pal['dark'])
        d.line([(CX + 6 + lean, top + 1), (CX + 8 + hl, 42), (CX + 10 + hl, 53)], fill=pal['light'])
        d.line([(CX - 11 + hl, 54), (CX + 11 + hl, 54)], fill=pal['gold'])      # hem trim
        d.line([(CX - 11 + hl, 55), (CX + 11 + hl, 55)], fill=pal['gold_d'])
        d.rectangle((CX - 8 + hl, 41, CX + 8 + hl, 42), fill=pal['gold_d'])    # sash
        d.rectangle((CX + 1 + hl, 40, CX + 4 + hl, 44), fill=pal['gold'])      # knot
        d.rectangle((CX + 2 + hl, 41, CX + 3 + hl, 43), fill=pal['gold_d'])
        d.line([(CX + 3 + hl, 45), (CX + 4 + hl, 51)], fill=pal['gold'], width=2)   # tassel
        d.line([(CX - 1 + lean, top + 1), (CX - 1 + hl, 40)], fill=pal['gold'])      # front trim
    c.part(f)


def draw_mage_head(c, pal, lean, b):
    hx, hy = CX + 1 + lean, 27 + b

    def face(d):
        d.ellipse((hx - 5, hy - 5, hx + 7, hy + 5), fill=pal['skin'])
        d.rectangle((hx + 3, hy - 1, hx + 3, hy), fill=pal['face_dark'])
        d.rectangle((hx + 6, hy - 1, hx + 6, hy), fill=pal['face_dark'])
        d.point((hx + 7, hy + 1), fill=pal['skin_d'])
        # white beard
        d.polygon([(hx - 3, hy + 2), (hx + 6, hy + 3), (hx + 5, hy + 8), (hx + 1, hy + 10), (hx - 2, hy + 7)],
                  fill=pal['steel_l'])
        d.line([(hx - 1, hy + 6), (hx + 3, hy + 8)], fill=pal['steel'])
        d.line([(hx + 1, hy + 3), (hx + 5, hy + 3)], fill=pal['steel_d'])
    c.part(face)

    def hat(d):
        d.ellipse((hx - 10, hy - 8, hx + 10, hy - 3), fill=pal['dark'])            # brim
        d.line([(hx - 8, hy - 6), (hx + 8, hy - 6)], fill=pal['main'])
        d.polygon([(hx - 6, hy - 6), (hx - 5, hy - 14), (hx - 12, hy - 18), (hx - 2, hy - 17),
                   (hx + 3, hy - 10), (hx + 6, hy - 6)], fill=pal['main'])          # bent cone
        d.polygon([(hx - 6, hy - 6), (hx - 5, hy - 14), (hx - 12, hy - 18), (hx - 7, hy - 13), (hx - 3, hy - 6)],
                  fill=pal['dark'])
        d.line([(hx - 6, hy - 7), (hx + 5, hy - 7)], fill=pal['gold'])            # band
        d.point((hx - 1, hy - 11), fill=pal['gold'])
        d.point((hx + 1, hy - 9), fill=pal['gold'])
    c.part(hat)


def draw_arm(c, pal, shoulder, hand):
    def f(d):
        d.line([shoulder, hand], fill=pal['main'], width=4)
        d.line([shoulder, hand], fill=pal['light'], width=1)
    c.part(f)


def draw_staff(c, pal, hand, ang_deg, below=16, above=13):
    ang = math.radians(ang_deg)
    u = (math.cos(ang), math.sin(ang))
    v = (-u[1], u[0])
    hx, hy = hand
    base = (hx - u[0] * below, hy - u[1] * below)
    top = (hx + u[0] * above, hy + u[1] * above)

    def f(d):
        d.line([base, top], fill=pal['leather'], width=2)
        d.line([(base[0] - 1, base[1]), (top[0] - 1, top[1])], fill=hexc('#8a5c38'), width=1)
        # gold cradle under the orb
        d.line([(top[0] - v[0] * 2.2, top[1] - v[1] * 2.2), (top[0] + v[0] * 2.2, top[1] + v[1] * 2.2)],
               fill=pal['gold'], width=1)
        for s in (-2.4, 2.4):
            d.line([(top[0] + v[0] * s, top[1] + v[1] * s),
                    (top[0] + u[0] * 3 + v[0] * s * 1.2, top[1] + u[1] * 3 + v[1] * s * 1.2)],
                   fill=pal['gold_d'], width=1)
    c.part(f)

    def glove(d):
        d.rectangle((R(hx) - 1, R(hy) - 1, R(hx) + 1, R(hy) + 1), fill=pal['skin'])
        d.point((R(hx) - 1, R(hy) + 1), fill=pal['skin_d'])
    c.part(glove)
    return (top[0] + u[0] * 3, top[1] + u[1] * 3)   # orb centre


def draw_orb(c, centre, r, halo, flick):
    cx, cy = R(centre[0]), R(centre[1])
    if halo:
        def h(d):
            d.ellipse((cx - r - halo, cy - r - halo, cx + r + halo, cy + r + halo), fill=FIRE['halo'])
        c.part(h, outline=False)

    def f(d):
        d.polygon([(cx - r + 1, cy - r + 1), (cx + r - 1, cy - r + 1), (cx + 1, cy - r - flick),
                   (cx - 1, cy - r - flick + 1)], fill=FIRE['red'])                     # flame tongue
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=FIRE['orange'])
        d.ellipse((cx - r + 1, cy - r + 1, cx + r - 1, cy + r - 1), fill=FIRE['yellow'])
        d.ellipse((cx - r + 2, cy - r + 2, cx + r - 2, cy + r - 2), fill=FIRE['core'])
    c.part(f)


def sparks(c, centre, radius, n, seed):
    rnd = random.Random(seed)

    def f(d):
        for _ in range(n):
            a = rnd.uniform(0, math.tau)
            dist = rnd.uniform(radius * 0.6, radius)
            x, y = R(centre[0] + dist * math.cos(a)), R(centre[1] + dist * math.sin(a))
            d.point((x, y), fill=rnd.choice([FIRE['yellow'], FIRE['orange'], FIRE['core']]))
    c.part(f, outline=False)


def flash(c, centre):
    cx, cy = R(centre[0]), R(centre[1])

    def f(d):
        for dx, dy, ln in [(1, 0, 7), (-1, 0, 5), (0, 1, 5), (0, -1, 6), (1, 1, 4), (1, -1, 5), (-1, 1, 3), (-1, -1, 3)]:
            d.line([(cx, cy), (cx + dx * ln, cy + dy * ln)], fill=FIRE['core'], width=1)
        d.ellipse((cx - 2, cy - 2, cx + 2, cy + 2), fill=FIRE['core'])
    c.part(f, outline=False)


def render_mage(team, pose):
    pal = {**COMMON, **TEAMS[team]}
    c = Canvas(pal['outline'])
    b, lean, step = pose.get('b', 0), pose.get('lean', 0), pose.get('step', 0)
    draw_shadow(c, pal, step)
    draw_boots(c, pal, step)
    draw_back_sleeve(c, pal, lean, b)
    draw_robe(c, pal, lean, b)
    draw_mage_head(c, pal, lean, b)

    shoulder = (CX + 7 + lean, 34 + b)
    hand = (shoulder[0] + pose['hand'][0], shoulder[1] + pose['hand'][1])
    draw_arm(c, pal, shoulder, hand)
    orb = draw_staff(c, pal, hand, pose['ang'])
    draw_orb(c, orb, pose.get('orb', 3), pose.get('halo', 2), pose.get('flick', 3))
    if pose.get('sparks'):
        sparks(c, orb, pose['orb'] + pose.get('halo', 2) + 3, pose['sparks'], pose.get('seed', 1))
    if pose.get('flash'):
        flash(c, orb)
    return c.img, orb


MAGE_IDLE = [
    dict(b=0, hand=(5, 7), ang=-90, orb=3, halo=2, flick=3, sparks=1, seed=1),
    dict(b=0, hand=(5, 7), ang=-89, orb=3, halo=3, flick=4, sparks=2, seed=2),
    dict(b=1, hand=(5, 7), ang=-88, orb=3, halo=2, flick=3, sparks=1, seed=3),
    dict(b=1, hand=(5, 7), ang=-89, orb=3, halo=3, flick=2, sparks=2, seed=4),
]

MAGE_CAST = [
    dict(b=0, lean=-1, hand=(3, 3), ang=-108, orb=3, halo=2, flick=3),                          # raise staff
    dict(b=1, lean=-2, hand=(1, 0), ang=-125, orb=4, halo=3, flick=4, sparks=4, seed=11),       # charge
    dict(b=1, lean=-1, hand=(3, -1), ang=-105, orb=5, halo=4, flick=5, sparks=7, seed=12),      # peak charge
    dict(b=0, lean=2, step=1, hand=(4, 1), ang=-38, orb=4, halo=3, flick=3, flash=True),        # RELEASE (spawn fireball)
    dict(b=0, lean=2, step=1, hand=(4, 3), ang=-30, orb=3, halo=2, flick=2, sparks=3, seed=14),  # follow-through
    dict(b=0, lean=1, hand=(5, 6), ang=-80, orb=3, halo=2, flick=3),                            # recover
]
CAST_RELEASE_FRAME = 3


# ------------------------------------------------------------ fireball
def outline_img(im, color):
    a = np.array(im)[:, :, 3] > 0
    dil = a.copy()
    dil[1:, :] |= a[:-1, :]
    dil[:-1, :] |= a[1:, :]
    dil[:, 1:] |= a[:, :-1]
    dil[:, :-1] |= a[:, 1:]
    ring = dil & ~a
    ol = np.zeros(im.size[::-1] + (4,), dtype=np.uint8)
    ol[ring] = color
    return Image.alpha_composite(Image.fromarray(ol, 'RGBA'), im)


def fireball_fly(i):
    """32x32, travels to the right; the ball is at (24,16) and the flame trails left."""
    im = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 24, 16
    j = [(0, 1, -1), (1, -1, 0), (-1, 0, 1), (0, -1, 1)][i]       # per-frame flicker offsets
    # trail: red -> orange -> yellow, tapered, with flickering tongues
    d.polygon([(cx, cy - 6), (cx - 7, cy - 7 + j[0]), (cx - 13, cy - 4 + j[1]), (cx - 20 + j[2], cy - 1),
               (cx - 25 + j[1], cy), (cx - 20 + j[0], cy + 2), (cx - 13, cy + 4 + j[2]), (cx - 7, cy + 7 + j[1]),
               (cx, cy + 6)], fill=FIRE['red'])
    d.polygon([(cx, cy - 5), (cx - 7, cy - 5 + j[1]), (cx - 13, cy - 2 + j[0]), (cx - 17 + j[2], cy),
               (cx - 13, cy + 2 + j[1]), (cx - 7, cy + 5 + j[0]), (cx, cy + 5)], fill=FIRE['orange'])
    d.polygon([(cx, cy - 3), (cx - 6, cy - 2), (cx - 10 + j[0], cy), (cx - 6, cy + 2), (cx, cy + 3)], fill=FIRE['yellow'])
    # ball
    d.ellipse((cx - 6, cy - 6, cx + 6, cy + 6), fill=FIRE['orange'])
    d.ellipse((cx - 5, cy - 5, cx + 5, cy + 5), fill=FIRE['yellow'])
    d.ellipse((cx - 3, cy - 3, cx + 3, cy + 3), fill=FIRE['core'])
    d.point((cx + 2, cy - 4), fill=(255, 255, 255, 255))
    # embers
    rnd = random.Random(40 + i)
    for _ in range(3):
        d.point((cx - rnd.randint(10, 22), cy + rnd.randint(-6, 6)), fill=FIRE['yellow'])
    return outline_img(im, hexc('#6a1a0c'))


def fireball_explode(i):
    """48x48 burst centred at (24,24)."""
    im = Image.new('RGBA', (48, 48), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx = cy = 24
    clear = (0, 0, 0, 0)
    rnd = random.Random(70 + i)

    def disc(r, col):
        d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=col)

    if i == 0:
        disc(8, FIRE['red']); disc(7, FIRE['orange']); disc(5, FIRE['yellow']); disc(3, FIRE['core'])
    elif i == 1:
        disc(13, FIRE['red']); disc(11, FIRE['orange']); disc(8, FIRE['yellow']); disc(4, FIRE['core'])
    elif i == 2:
        disc(17, FIRE['red']); disc(14, FIRE['orange']); disc(10, FIRE['yellow']); disc(5, FIRE['core'])
    elif i == 3:
        disc(20, FIRE['red']); disc(17, clear); disc(15, FIRE['orange']); disc(11, clear); disc(9, FIRE['yellow'])
    elif i == 4:
        disc(22, FIRE['red']); disc(20, clear); disc(12, FIRE['orange']); disc(9, clear)
    else:
        pass
    n = [0, 4, 8, 12, 12, 8][i]
    for _ in range(n):
        a = rnd.uniform(0, math.tau)
        dist = rnd.uniform(10 + i * 2, 18 + i * 2)
        x, y = R(cx + dist * math.cos(a)), R(cy + dist * math.sin(a))
        d.rectangle((x, y, x + (1 if i < 4 else 0), y + (1 if i < 4 else 0)), fill=rnd.choice([FIRE['yellow'], FIRE['orange'], FIRE['core']]))
    im = outline_img(im, hexc('#6a1a0c')) if i < 4 else im
    if i >= 4:
        arr = np.array(im).astype(float)
        arr[:, :, 3] *= [0.8, 0.5][i - 4]
        im = Image.fromarray(arr.astype(np.uint8), 'RGBA')
    return im


# ------------------------------------------------------------ build
def build(out):
    muzzle = None
    sheets = {}
    for team in TEAMS:
        folder = f'{out}/Sprites/{team.capitalize()}'
        os.makedirs(folder, exist_ok=True)
        rows = []
        for name, poses in (('idle', MAGE_IDLE), ('cast', MAGE_CAST)):
            row = []
            for i, pose in enumerate(poses):
                img, orb = render_mage(team, pose)
                if team == 'blue' and name == 'cast' and i == CAST_RELEASE_FRAME:
                    muzzle = orb
                img = finalize(team, img)
                img.save(f'{folder}/mage_{team}_{name}_{i:02d}.png')
                row.append(img)
            rows.append(row)
        sheet = Image.new('RGBA', (6 * W, 2 * H), (0, 0, 0, 0))
        for r, row in enumerate(rows):
            for i, im in enumerate(row):
                sheet.paste(im, (i * W, r * H))
        os.makedirs(f'{out}/Sheets', exist_ok=True)
        sheet.save(f'{out}/Sheets/mage_{team}_sheet.png')
        sheets[team] = rows

    fdir = f'{out}/Sprites/Fireball'
    os.makedirs(fdir, exist_ok=True)
    fly = [fireball_fly(i) for i in range(4)]
    boom = [fireball_explode(i) for i in range(6)]
    for i, im in enumerate(fly):
        im.save(f'{fdir}/fireball_fly_{i:02d}.png')
    for i, im in enumerate(boom):
        im.save(f'{fdir}/fireball_explode_{i:02d}.png')
    fs = Image.new('RGBA', (6 * 48, 32 + 48), (0, 0, 0, 0))
    for i, im in enumerate(fly):
        fs.paste(im, (i * 48, 0))
    for i, im in enumerate(boom):
        fs.paste(im, (i * 48, 32))
    fs.save(f'{out}/Sheets/fireball_sheet.png')

    # where the orb is at the release frame, relative to the feet pivot, in Unity units (PPU 32)
    fwd = (muzzle[0] - CX) / 32.0
    up = (GROUND - muzzle[1]) / 32.0
    print(f'muzzle: forward {fwd:.2f} units, up {up:.2f} units (orb at pixel {muzzle[0]:.0f},{muzzle[1]:.0f})')
    return sheets, fly, boom


if __name__ == '__main__':
    import sys
    build(sys.argv[1] if len(sys.argv) > 1 else 'Mage')
