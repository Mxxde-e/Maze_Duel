"""
Chest + powerup sprite generator.

  Chest      32x32  chest_closed_00..01 (idle shimmer), chest_open_00..04 (opening, last frame holds)
  Powerups   24x24  powerup_heal_00..03, powerup_shield_00..03 (floating, glowing icons)
  Effects    64x64  shield_bubble_00..03 (loops around a player), heal_burst_00..05 (plays once)

Effects are 64x64 with the feet at y=58, the same as the fighters, so they line up when placed
at the player's position with the same pivot.

Run:  python3 generate_pickups.py <output folder>
"""
import math
import os
import random
import numpy as np
from PIL import Image, ImageDraw


def hexc(h, a=255):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (a,)


OUT = hexc('#14121c')
WOOD_D, WOOD, WOOD_L = hexc('#4a2812'), hexc('#6e3f20'), hexc('#8f5a2e')
GOLD, GOLD_D, GOLD_L = hexc('#f0b23a'), hexc('#b9801f'), hexc('#ffe38a')
DARK = hexc('#1b1020')
GLOW = hexc('#ffd45a')


def outline(im, color=OUT):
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


# ------------------------------------------------------------------ chest
def chest(state, sparkle=0):
    """state: 'closed', or an opening step 0..4. 32x32, base bottom at y=27."""
    im = Image.new('RGBA', (32, 32), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)

    def body():
        d.rectangle((5, 15, 26, 27), fill=WOOD)
        d.rectangle((5, 15, 7, 27), fill=WOOD_D)                      # shaded left
        d.rectangle((5, 26, 26, 27), fill=WOOD_D)                     # bottom shadow
        for x in (11, 16, 21):                                        # plank seams
            d.line([(x, 17), (x, 25)], fill=WOOD_D)
        d.line([(8, 16), (25, 16)], fill=WOOD_L)                      # lit top edge
        for x in (7, 23):                                             # gold straps
            d.rectangle((x, 15, x + 2, 27), fill=GOLD)
            d.line([(x + 2, 15), (x + 2, 27)], fill=GOLD_D)
            d.point((x, 16), fill=GOLD_L)
        d.rectangle((5, 24, 6, 27), fill=GOLD_D)                      # corner feet
        d.rectangle((25, 24, 26, 27), fill=GOLD_D)

    def lock(y0):
        d.rectangle((14, y0, 17, y0 + 5), fill=GOLD)
        d.rectangle((14, y0, 17, y0), fill=GOLD_L)
        d.rectangle((15, y0 + 2, 16, y0 + 3), fill=DARK)

    def lid_closed(dy=0):
        d.ellipse((5, 5 + dy, 26, 17 + dy), fill=WOOD_L)
        d.rectangle((5, 11 + dy, 26, 15 + dy), fill=WOOD_L)
        d.rectangle((5, 11 + dy, 7, 15 + dy), fill=WOOD)
        d.line([(9, 7 + dy), (22, 7 + dy)], fill=hexc('#b8793f'))
        for x in (7, 23):
            d.rectangle((x, 8 + dy, x + 2, 15 + dy), fill=GOLD)
            d.line([(x + 2, 8 + dy), (x + 2, 15 + dy)], fill=GOLD_D)
        d.rectangle((5, 14 + dy, 26, 15 + dy), fill=GOLD_D)            # gold rim at the join
        d.line([(5, 14 + dy), (26, 14 + dy)], fill=GOLD)

    if state == 'closed':
        body()
        lid_closed()
        lock(13)
        # idle shimmer travelling along the gold rim
        sx = 8 + sparkle * 9
        for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]:
            d.point((sx + dx, 14 + dy), fill=hexc('#fff6c8'))
        return outline(im)

    step = state
    if step == 0:                                     # cracking: lid pops up, light leaks out
        body()
        d.rectangle((6, 14, 25, 15), fill=GLOW)
        lid_closed(dy=-2)
        for x in (10, 15, 20):
            d.point((x, 13), fill=GOLD_L)
        return outline(im)

    if step == 1:                                     # lid tilting up at the back
        d.polygon([(6, 12), (25, 12), (23, 3), (8, 3)], fill=WOOD)         # lid, inner face
        d.polygon([(6, 12), (25, 12), (24, 9), (7, 9)], fill=WOOD_D)
        for x in (9, 22):
            d.line([(x, 12), (x + (1 if x < 15 else -1), 4)], fill=GOLD_D)
        body()
        d.ellipse((6, 12, 25, 17), fill=DARK)
        d.ellipse((8, 13, 23, 16), fill=GLOW)
        return outline(im)

    # steps 2..4: lid thrown back, treasure light pouring out
    lift = {2: 0, 3: 1, 4: 2}[step]
    d.polygon([(7, 13), (24, 13), (23, 2 - lift // 2), (8, 2 - lift // 2)], fill=WOOD_D)
    d.polygon([(7, 13), (24, 13), (23, 10), (8, 10)], fill=hexc('#3a1f0d'))
    d.line([(9, 4), (22, 4)], fill=WOOD)
    body()
    d.ellipse((6, 12, 25, 17), fill=DARK)
    d.ellipse((7, 13, 24, 16), fill=GLOW)
    d.ellipse((10, 13, 21, 15), fill=GOLD_L)
    # light rays / sparkles above the open chest
    rnd = random.Random(30 + step)
    for _ in range(4 + step * 2):
        x = rnd.randint(9, 22)
        y = rnd.randint(4, 11)
        d.point((x, y), fill=rnd.choice([GOLD_L, GLOW, hexc('#ffffff')]))
    for x in (13, 16, 19):
        d.line([(x, 12), (x, 8 - step)], fill=hexc('#ffe9a0'))
    return outline(im)


# ------------------------------------------------------------------ powerup icons
def halo(d, cx, cy, r, color):
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=color)


def icon_heal(i):
    im = Image.new('RGBA', (24, 24), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    bob = [0, -1, -1, 0][i]
    r = [10, 11, 11, 10][i]
    halo(d, 12, 12 + bob, r, hexc('#ff6a7a', 60))
    halo(d, 12, 12 + bob, r - 3, hexc('#ff6a7a', 55))
    red, red_d, red_l = hexc('#e63950'), hexc('#a82038'), hexc('#ff9aa8')
    y = 2 + bob
    heart = Image.new('RGBA', (24, 24), (0, 0, 0, 0))
    h = ImageDraw.Draw(heart)
    h.ellipse((3, 4 + y - 2, 12, 13 + y - 2), fill=red)
    h.ellipse((11, 4 + y - 2, 20, 13 + y - 2), fill=red)
    h.polygon([(3, 10 + y - 2), (20, 10 + y - 2), (11.5, 21 + y - 2)], fill=red)
    h.polygon([(3, 10 + y - 2), (11, 10 + y - 2), (11.5, 21 + y - 2), (8, 17 + y - 2)], fill=red_d)   # shaded left-bottom
    h.ellipse((5, 5 + y - 2, 8, 8 + y - 2), fill=red_l)                                              # shine
    h.rectangle((10, 8 + y - 2, 13, 15 + y - 2), fill=hexc('#ffffff'))                                # plus sign
    h.rectangle((7, 11 + y - 2, 16, 12 + y - 2), fill=hexc('#ffffff'))
    heart = outline(heart)
    im = Image.alpha_composite(im, heart)
    d = ImageDraw.Draw(im)
    sx, sy = [(19, 4), (20, 6), (18, 5), (19, 3)][i]
    for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]:
        d.point((sx + dx, sy + dy + bob), fill=hexc('#fff6c8'))
    return im


def icon_shield(i):
    im = Image.new('RGBA', (24, 24), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    bob = [0, -1, -1, 0][i]
    r = [10, 11, 11, 10][i]
    halo(d, 12, 12 + bob, r, hexc('#5ac8ff', 60))
    halo(d, 12, 12 + bob, r - 3, hexc('#5ac8ff', 55))
    y = bob
    sh = Image.new('RGBA', (24, 24), (0, 0, 0, 0))
    s = ImageDraw.Draw(sh)
    s.polygon([(4, 3 + y), (19, 3 + y), (19, 12 + y), (11.5, 22 + y), (4, 12 + y)], fill=GOLD)
    s.polygon([(6, 5 + y), (17, 5 + y), (17, 12 + y), (11.5, 19 + y), (6, 12 + y)], fill=hexc('#2f7bd6'))
    s.polygon([(6, 5 + y), (11, 5 + y), (11, 19 + y), (6, 12 + y)], fill=hexc('#4f9cf2'))          # lit half
    s.line([(7, 6 + y), (7, 10 + y)], fill=hexc('#bfe3ff'))                                          # shine
    # star emblem
    cx, cy = 12, 11 + y
    for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1), (0, 2), (0, -2), (2, 0), (-2, 0)]:
        s.point((cx + dx, cy + dy), fill=hexc('#fff6c8'))
    s.point((cx + 1, cy + 1), fill=GOLD_L)
    s.point((cx - 1, cy - 1), fill=GOLD_L)
    sh = outline(sh)
    im = Image.alpha_composite(im, sh)
    d = ImageDraw.Draw(im)
    sx, sy = [(20, 5), (21, 7), (19, 6), (20, 4)][i]
    for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]:
        d.point((sx + dx, sy + dy + bob), fill=hexc('#e8f8ff'))
    return im


# ------------------------------------------------------------------ effects (64x64, feet at y=58)
def shield_bubble(i):
    im = Image.new('RGBA', (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    pulse = [0, 1, 1, 0][i]
    cx, cy, rx, ry = 32, 37, 21 + pulse, 24 + pulse
    box = (cx - rx, cy - ry, cx + rx, cy + ry)
    d.ellipse(box, fill=hexc('#7fd0ff', 42))
    d.ellipse((cx - rx + 3, cy - ry + 3, cx + rx - 3, cy + ry - 3), fill=hexc('#a8e2ff', 22))
    d.ellipse(box, outline=hexc('#8fdcff', 200), width=2)
    d.ellipse((cx - rx + 2, cy - ry + 2, cx + rx - 2, cy + ry - 2), outline=hexc('#ffffff', 90), width=1)
    # glossy highlight, upper left
    for a in range(205, 252, 3):
        t = math.radians(a)
        x, y = cx + (rx - 4) * math.cos(t), cy + (ry - 4) * math.sin(t)
        d.rectangle((x, y, x + 1, y + 1), fill=hexc('#ffffff', 190))
    # small sparkle that travels around the rim
    t = math.radians([20, 110, 200, 290][i])
    sx, sy = int(cx + rx * math.cos(t)), int(cy + ry * math.sin(t))
    for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]:
        d.point((sx + dx, sy + dy), fill=hexc('#ffffff'))
    # soft floor glow
    d.ellipse((cx - 15, 55, cx + 15, 60), fill=hexc('#7fd0ff', 55))
    return im


def heal_burst(i):
    im = Image.new('RGBA', (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    fade = [255, 255, 235, 200, 140, 70][i]
    # expanding ring on the floor
    r = 6 + i * 4.5
    d.ellipse((32 - r, 56 - r * 0.35, 32 + r, 56 + r * 0.35), outline=hexc('#7dff8a', fade), width=2)
    if i < 5:
        d.ellipse((32 - r + 3, 56 - r * 0.35 + 1, 32 + r - 3, 56 + r * 0.35 - 1), fill=hexc('#7dff8a', max(fade // 5, 0)))
    # rising plus signs and sparkles
    rnd = random.Random(5)
    for k in range(14):
        x = 12 + rnd.randint(0, 40)
        y0 = 56 - rnd.randint(0, 10)
        y = int(y0 - (i * 7 + k * 2) - 4)
        if y < 4:
            continue
        col = rnd.choice([hexc('#9dffa6', fade), hexc('#ffffff', fade), hexc('#7dff8a', fade)])
        if k % 3 == 0:                                   # big plus sign
            for dx, dy in [(0, 0), (1, 0), (-1, 0), (2, 0), (-2, 0), (0, 1), (0, -1), (0, 2), (0, -2)]:
                d.point((x + dx, y + dy), fill=col)
        elif k % 3 == 1:                                 # small plus sign
            for dx, dy in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]:
                d.point((x + dx, y + dy), fill=col)
        else:                                            # sparkle
            d.point((x, y), fill=col)
            d.point((x + 1, y), fill=col)
    return im


# ------------------------------------------------------------------ build
def build(out):
    sets = {
        'Chest': ([chest('closed', 0), chest('closed', 1)] + [chest(s) for s in range(5)],
                  ['chest_closed_00', 'chest_closed_01'] + [f'chest_open_{s:02d}' for s in range(5)]),
        'Powerups': ([icon_heal(i) for i in range(4)] + [icon_shield(i) for i in range(4)],
                     [f'powerup_heal_{i:02d}' for i in range(4)] + [f'powerup_shield_{i:02d}' for i in range(4)]),
        'Effects': ([shield_bubble(i) for i in range(4)] + [heal_burst(i) for i in range(6)],
                    [f'shield_bubble_{i:02d}' for i in range(4)] + [f'heal_burst_{i:02d}' for i in range(6)]),
    }
    os.makedirs(f'{out}/Sheets', exist_ok=True)
    result = {}
    for folder, (imgs, names) in sets.items():
        os.makedirs(f'{out}/Sprites/{folder}', exist_ok=True)
        for im, n in zip(imgs, names):
            im.save(f'{out}/Sprites/{folder}/{n}.png')
        w, h = imgs[0].size
        cols = 7 if folder != 'Powerups' else 4
        rows = math.ceil(len(imgs) / cols)
        sheet = Image.new('RGBA', (cols * w, rows * h), (0, 0, 0, 0))
        for k, im in enumerate(imgs):
            sheet.paste(im, ((k % cols) * w, (k // cols) * h))
        sheet.save(f'{out}/Sheets/{folder.lower()}_sheet.png')
        result[folder] = imgs
    return result


if __name__ == '__main__':
    import sys
    build(sys.argv[1] if len(sys.argv) > 1 else 'Pickups')
    print('done')
