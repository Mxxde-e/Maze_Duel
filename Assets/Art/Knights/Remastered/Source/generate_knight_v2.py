"""Deterministic 64px Knight remaster: four directions, idle/walk/swing/shield.
Rebuild: uv run --with pillow generate_knight_v2.py <output-folder>
Rows: down, left, right, up. Columns: idle x4, walk x6, swing x7, shield x4.
Feet pivot stays (0.5, 6/64), matching the original Knight assets.
"""
from PIL import Image, ImageDraw, ImageOps
from pathlib import Path
import math,sys
S=64
O='#101623'; STEEL='#9baec2'; LIGHT='#e9f4fc'; SHADE='#4c617b'; GOLD='#e5ad4b'
PALETTES={'blue':('#315dba','#6baff5','#182f66'),'red':('#b93948','#ff8b78','#581e36')}
def render(team,direction,action,frame):
    if direction=='left': return ImageOps.mirror(render(team,'right',action,frame))
    im=Image.new('RGBA',(S,S)); d=ImageDraw.Draw(im)
    main,light,dark=PALETTES[team]
    walk=action=='walk'; phase=frame*math.tau/6 if walk else 0
    stride=round(math.sin(phase)*3) if walk else 0
    bob=(frame%3==1) if walk else (frame%4==2 and action=='idle')
    b=int(bob); up=direction=='up'; side=direction=='right'
    def poly(p,fill,outline=O): d.polygon(p,fill=fill);d.line(p+[p[0]],fill=outline,width=1)
    def rect(box,fill,outline=None): d.rectangle(box,fill=fill,outline=outline)
    d.ellipse((20,55,45,60),fill=(0,0,0,65))
    # back cape, with faceted folds
    poly([(24,29+b),(39,29+b),(43,50+b),(37,53+b),(24,51+b),(20,49+b)],dark)
    poly([(25,30+b),(34,32+b),(35,50+b),(26,49+b)],main)
    d.line([(23,49+b),(29,51+b),(37,52+b),(42,49+b)],fill=GOLD)
    # alternating planted and lifted legs
    for leg,x in enumerate((26,35)):
        dy=round(math.sin(phase+(leg*math.pi))*2) if walk and not side else 0
        dx=(stride if leg==0 else -stride) if side else 0
        x+=dx
        poly([(x-2,43+b),(x+3,43+b),(x+3,52+dy),(x-2,52+dy)],SHADE if leg else STEEL)
        rect((x-1,46+b,x+2,48+b),LIGHT if leg==0 else STEEL)
        poly([(x-2,52+dy),(x+3,52+dy),(x+5,56+dy),(x+5,58+dy),(x-3,58+dy)],'#263141')
        rect((x-1,53+dy,x+2,55+dy),'#75849a')
        d.line([(x-2,58+dy),(x+5,58+dy)],fill='#b1c2d5')
    # segmented breastplate and pauldrons
    poly([(24,29+b),(39,29+b),(42,34+b),(39,43+b),(25,43+b),(21,34+b)],STEEL)
    poly([(24,31+b),(28,31+b),(27,41+b),(24,41+b)],SHADE)
    poly([(29,31+b),(36,31+b),(38,36+b),(35,40+b),(29,39+b)],'#c5d4e5')
    d.line([(30,32+b),(35,32+b),(37,35+b)],fill=LIGHT)
    rect((29,35+b,33,42+b),main); d.line([(31,35+b),(31,40+b)],fill=GOLD)
    poly([(21,29+b),(27,28+b),(28,33+b),(22,35+b),(19,33+b)],STEEL)
    d.line([(21,30+b),(25,29+b),(27,32+b)],fill=LIGHT)
    poly([(37,28+b),(43,29+b),(45,33+b),(40,35+b),(36,33+b)],SHADE)
    d.line([(39,30+b),(42,31+b)],fill='#b5c9de')
    rect((24,42+b,39,45+b),'#3c2c2e',O);rect((30,42+b,34,45+b),GOLD);rect((31,43+b,33,44+b),'#7d562b')
    # helmet, cheek plates, visor and plume
    poly([(24,15+b),(29,11+b),(36,11+b),(41,15+b),(42,24+b),(38,29+b),(25,28+b),(21,23+b)],STEEL)
    poly([(24,16+b),(27,13+b),(31,12+b),(29,23+b),(25,26+b),(23,22+b)],SHADE)
    d.line([(26,15+b),(30,12+b),(35,12+b),(39,15+b)],fill=LIGHT,width=1)
    if up:
        poly([(28,14+b),(36,14+b),(38,24+b),(32,27+b),(27,23+b)],'#7f94ad')
        d.line([(32,14+b),(32,26+b)],fill=LIGHT)
        poly([(28,28+b),(36,28+b),(40,45+b),(33,49+b),(25,46+b)],main)
        d.line([(31,31+b),(29,43+b)],fill=light); d.line([(36,33+b),(37,45+b)],fill=dark)
    elif side:
        poly([(31,17+b),(41,17+b),(44,20+b),(41,25+b),(31,26+b)],'#1b2638')
        rect((34,19+b,42,20+b),'#ecb671');rect((40,20+b,42,22+b),'#f8d8a2')
        poly([(31,22+b),(36,23+b),(40,24+b),(38,28+b),(31,27+b)],STEEL)
        d.line([(32,23+b),(37,25+b)],fill=LIGHT)
    else:
        poly([(25,18+b),(39,18+b),(40,23+b),(36,26+b),(28,26+b),(24,23+b)],'#182436')
        rect((27,20+b,37,21+b),'#e7b36c');rect((28,20+b,29,20+b),'#fff1bc');rect((35,20+b,36,20+b),'#fff1bc')
        poly([(25,23+b),(30,24+b),(32,27+b),(35,24+b),(39,23+b),(37,28+b),(27,28+b)],STEEL)
        d.line([(32,24+b),(32,27+b)],fill=LIGHT)
    poly([(30,12+b),(31,7+b),(35,5+b),(40,7+b),(37,10+b),(35,15+b)],main)
    d.line([(33,8+b),(36,6+b),(39,7+b)],fill=light)
    # shield, arm and small crest
    raised=action=='shield'; sx=22 if not side else 23; sy=37+b
    if raised: sx+=7 if side else 4; sy-=3
    armstep=round(math.sin(phase)*2) if walk else 0
    poly([(21,34+b),(25,35+b),(25,40+b+armstep),(21,40+b+armstep)],SHADE)
    sy+=armstep
    poly([(sx-7,sy-7),(sx,sy-9),(sx+7,sy-7),(sx+6,sy+3),(sx,sy+9),(sx-6,sy+3)],'#b88b43')
    poly([(sx-5,sy-5),(sx,sy-7),(sx+5,sy-5),(sx+4,sy+2),(sx,sy+6),(sx-4,sy+2)],main)
    poly([(sx-4,sy-4),(sx-1,sy-5),(sx-1,sy+3),(sx-3,sy+1)],light)
    d.line([(sx,sy-4),(sx,sy+3)],fill=GOLD,width=2);d.line([(sx-2,sy-1),(sx+3,sy-1)],fill=GOLD)
    # sword hand and animated weapon arc
    hx=42; hy=36+b-armstep
    poly([(40,33+b),(44,34+b),(45,hy+2),(41,hy+3)],STEEL)
    rect((hx-1,hy-1,hx+2,hy+2),'#d8ac82',O)
    angle=(-55 if side else (55 if not up else -70))
    if action=='swing': angle=[-120,-100,-65,-15,35,65,45][frame]
    if raised: angle=-80
    a=math.radians(angle); vx,vy=math.cos(a),math.sin(a); nx,ny=-vy,vx
    base=(hx+vx*3,hy+vy*3); tip=(hx+vx*19,hy+vy*19)
    blade=[(round(base[0]+nx*2),round(base[1]+ny*2)),(round(tip[0]),round(tip[1])),(round(base[0]-nx*2),round(base[1]-ny*2))]
    poly(blade,STEEL);d.line([(round(base[0]),round(base[1])),(round(tip[0]),round(tip[1]))],fill=LIGHT)
    d.line([(round(hx+vx*3+nx*4),round(hy+vy*3+ny*4)),(round(hx+vx*3-nx*4),round(hy+vy*3-ny*4))],fill=GOLD,width=2)
    if action=='swing' and frame in (2,3,4):
        d.arc((15,14,61,56),-100+frame*27,-40+frame*27,fill=light,width=2)
    return im

def build(out):
    out=Path(out);out.mkdir(parents=True,exist_ok=True)
    sequences=[('idle',4),('walk',6),('swing',7),('shield',4)]
    for team in PALETTES:
        sheet=Image.new('RGBA',(64*21,64*4))
        for row,direction in enumerate(('down','left','right','up')):
            col=0
            for action,count in sequences:
                for frame in range(count):sheet.paste(render(team,direction,action,frame),(col*64,row*64));col+=1
        sheet.save(out/f'{team}_knight_v2.png')
    # Contact sheet for reviewing code-authored art, independent of Unity.
    preview=Image.new('RGBA',(64*6,64*4),'#151c29')
    for y,direction in enumerate(('down','left','right','up')):
        for x in range(6):preview.alpha_composite(render('blue',direction,'walk',x),(x*64,y*64))
    preview.resize((768,512),Image.Resampling.NEAREST).save(out/'knight_walk_review.png')
if __name__=='__main__':build(sys.argv[1])
