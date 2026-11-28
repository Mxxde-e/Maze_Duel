"""Code-authored Heavy and Mage art matching the Knight remaster.
64x64 cells, four directional rows, feet pivot at (0.5, 6/64).
Heavy columns: idle4 walk6 swing7 shield4. Mage: idle4 walk6 cast6 idle4.
Run beside generate_knight_v2.py: uv run --with pillow python generate_heavy_mage_v2.py OUTPUT
"""
from PIL import Image,ImageDraw,ImageOps
from pathlib import Path
import math,sys
from generate_knight_v2 import PALETTES,O,STEEL,LIGHT,SHADE,GOLD

def draw(kind,team,direction,action,f):
    if direction=='left':return ImageOps.mirror(draw(kind,team,'right',action,f))
    im=Image.new('RGBA',(64,64));d=ImageDraw.Draw(im)
    main,light,dark=PALETTES[team];side=direction=='right';back=direction=='up'
    phase=f*math.tau/6 if action=='walk' else 0;stride=round(math.sin(phase)*3);bob=int((action=='walk' and f%3==1) or (action=='idle' and f%4==2))
    def poly(points,fill):d.polygon(points,fill=fill);d.line(points+[points[0]],fill=O)
    def rect(box,fill,outline=None):d.rectangle(box,fill=fill,outline=outline)
    d.ellipse((18,55,46,60),fill=(0,0,0,70))
    # Dark cape behind the body, and individually alternating greaves/boots.
    poly([(21,27+bob),(41,27+bob),(45,51),(37,54),(21,52),(18,48)],dark)
    for leg,x in enumerate((25,35)):
        dy=round(math.sin(phase+leg*math.pi)*2);dx=(stride if leg==0 else -stride) if side else 0;x+=dx
        poly([(x-2,43+bob),(x+4,43+bob),(x+4,53+dy),(x-2,53+dy)],SHADE if kind=='heavy' else dark)
        if kind=='heavy':rect((x-1,47,x+3,50),STEEL);d.line([(x,48),(x+2,48)],fill=LIGHT)
        poly([(x-3,53+dy),(x+4,53+dy),(x+6,57+dy),(x+6,59+dy),(x-3,59+dy)],'#253040')
        rect((x-1,54+dy,x+3,56+dy),'#a7b6c8' if kind=='heavy' else '#896247')
    if kind=='heavy':
        # Broad layered plate, high pauldrons and chainmail; larger silhouette than Knight.
        poly([(22,26+bob),(40,26+bob),(45,33+bob),(42,45+bob),(22,45+bob),(18,33+bob)],STEEL)
        poly([(22,29+bob),(27,29+bob),(26,42+bob),(22,42+bob)],SHADE)
        poly([(29,28+bob),(36,28+bob),(40,35+bob),(36,41+bob),(29,40+bob)],'#c2d1e1')
        d.line([(30,30+bob),(36,30+bob),(39,35+bob)],fill=LIGHT)
        for y in (36,40,44):d.line([(23,y+bob),(40,y+bob)],fill=SHADE)
        poly([(17,25+bob),(25,24+bob),(28,28+bob),(25,34+bob),(17,34+bob),(14,30+bob)],'#b3c3d6')
        d.line([(17,27+bob),(24,26+bob),(26,29+bob)],fill=LIGHT,width=2)
        poly([(38,24+bob),(46,25+bob),(49,30+bob),(46,34+bob),(39,34+bob),(36,28+bob)],SHADE)
        d.line([(40,26+bob),(45,27+bob),(47,30+bob)],fill=STEEL,width=2)
        rect((22,43+bob,42,46+bob),'#2d2630',O);rect((29,43+bob,35,46+bob),GOLD);rect((31,44+bob,33,45+bob),'#5f452d')
        # Solid helmet with a narrow visor and segmented crown.
        poly([(24,12+bob),(29,9+bob),(37,9+bob),(42,14+bob),(43,25+bob),(38,29+bob),(25,28+bob),(21,23+bob)],STEEL)
        poly([(24,14+bob),(28,11+bob),(30,11+bob),(27,24+bob),(24,25+bob),(23,21+bob)],SHADE)
        d.line([(28,11+bob),(35,11+bob),(40,14+bob)],fill=LIGHT,width=2)
        if back:
            d.line([(32,12+bob),(32,26+bob)],fill=LIGHT);d.line([(36,13+bob),(37,24+bob)],fill=SHADE)
            poly([(26,29+bob),(39,29+bob),(41,45+bob),(34,50+bob),(25,46+bob)],main)
            d.line([(29,31+bob),(28,45+bob)],fill=light);d.line([(36,32+bob),(38,45+bob)],fill=dark)
        else:
            rect((29 if side else 25,18+bob,42 if side else 39,21+bob),'#111a28',O)
            d.line([(31 if side else 27,19+bob),(40 if side else 37,19+bob)],fill='#f3ca83')
            poly([(26,22+bob),(40,22+bob),(37,28+bob),(28,28+bob)],'#71879f')
            for x in (29,32,35):d.line([(x,24+bob),(x,26+bob)],fill='#27364c')
        poly([(29,10+bob),(30,5+bob),(35,3+bob),(41,5+bob),(36,8+bob),(35,12+bob)],main)
        d.line([(32,6+bob),(36,4+bob),(39,5+bob)],fill=light)
        # Large tower shield and a broad sword.
        raised=action=='shield';sx=20+(7 if side and raised else 2 if raised else 0);sy=39+bob+round(math.sin(phase))
        poly([(sx-7,sy-10),(sx+7,sy-10),(sx+8,sy+6),(sx,sy+12),(sx-8,sy+6)],STEEL)
        poly([(sx-5,sy-8),(sx+5,sy-8),(sx+6,sy+5),(sx,sy+9),(sx-6,sy+5)],main)
        d.line([(sx-3,sy-6),(sx-3,sy+4)],fill=light,width=2)
        d.line([(sx,sy-6),(sx,sy+6)],fill=GOLD,width=2);d.line([(sx-3,sy-1),(sx+3,sy-1)],fill=GOLD,width=2)
        hx,hy=44,38+bob-round(math.sin(phase)*2)
        rect((hx-2,hy-2,hx+2,hy+2),STEEL,O)
        angle=[-125,-105,-65,-15,30,65,45][f] if action=='swing' else (-60 if side else -75 if back else 50)
        if raised:angle=-85
        a=math.radians(angle);vx,vy=math.cos(a),math.sin(a);nx,ny=-vy,vx
        base=(hx+vx*3,hy+vy*3);tip=(hx+vx*19,hy+vy*19)
        poly([(round(base[0]+nx*3),round(base[1]+ny*3)),(round(tip[0]),round(tip[1])),(round(base[0]-nx*3),round(base[1]-ny*3))],STEEL)
        d.line([(round(base[0]),round(base[1])),(round(tip[0]),round(tip[1]))],fill=LIGHT,width=2)
        d.line([(round(hx+vx*3+nx*5),round(hy+vy*3+ny*5)),(round(hx+vx*3-nx*5),round(hy+vy*3-ny*5))],fill=GOLD,width=2)
        if action=='swing' and f in (2,3,4):d.arc((13,11,62,57),-100+f*28,-35+f*28,fill=light,width=3)
    else:
        # Split robe exposes the moving boots, with substantial fabric folds and embroidered trim.
        poly([(24,26+bob),(39,26+bob),(43,39+bob),(45,53),(35,54),(32,49),(29,54),(19,53),(22,38+bob)],main)
        poly([(24,29+bob),(28,29+bob),(25,50),(21,51)],dark)
        poly([(34,29+bob),(37,30+bob),(41,51),(36,51)],light)
        d.line([(20,52),(28,53),(32,48),(36,53),(44,52)],fill=GOLD)
        d.line([(29,31+bob),(29,43+bob)],fill=GOLD);d.line([(35,32+bob),(38,47)],fill=dark)
        rect((23,38+bob,40,41+bob),'#503847',O);rect((30,38+bob,34,42+bob),GOLD);rect((31,39+bob,33,41+bob),'#ad613b')
        poly([(21,27+bob),(26,26+bob),(29,30+bob),(25,35+bob),(19,33+bob)],dark)
        d.line([(21,28+bob),(25,28+bob),(27,30+bob)],fill=GOLD)
        poly([(37,26+bob),(43,28+bob),(45,33+bob),(39,35+bob),(35,30+bob)],dark)
        d.line([(39,28+bob),(42,29+bob)],fill=GOLD,width=2)
        # Head is visible only in forward/side views; back view shows hood and hat stitching.
        poly([(26,16+bob),(38,16+bob),(40,24+bob),(36,29+bob),(28,29+bob),(24,24+bob)],dark)
        if not back:
            rect((31 if side else 27,19+bob,39 if side else 37,25+bob),'#edc59b',O)
            rect((35 if side else 28,21+bob,36 if side else 29,21+bob),'#332839')
            if not side:rect((35,21+bob,36,21+bob),'#332839')
            poly([(28,25+bob),(37,25+bob),(35,32+bob),(31,34+bob)],'#d5dce8')
            d.line([(31,27+bob),(32,31+bob)],fill='#f5f4ed')
        # Tall bent hat, gold band and small star.
        poly([(20,18+bob),(26,15+bob),(29,5+bob),(28,2+bob),(37,5+bob),(40,15+bob),(45,18+bob),(40,21+bob),(24,21+bob)],main)
        poly([(29,5+bob),(32,7+bob),(30,15+bob),(26,16+bob)],light)
        poly([(35,7+bob),(38,14+bob),(40,17+bob),(35,17+bob)],dark)
        d.line([(25,17+bob),(39,17+bob)],fill=GOLD,width=2)
        d.point((34,10+bob),fill='#fff0a2');d.point((33,11+bob),fill=GOLD);d.point((35,11+bob),fill=GOLD)
        # Staff follows an actual casting pose; the orb brightens around the release frame.
        casting=action=='swing';lean=[-2,-3,0,4,5,1][f] if casting else round(math.sin(phase))
        sx=45+lean;hy=38+bob
        poly([(40,31+bob),(44,33+bob),(sx,hy),(sx-3,hy+2),(39,36+bob)],main)
        rect((sx-2,hy-1,sx+1,hy+2),'#efc89c',O)
        d.line([(sx,53),(sx,21+bob)],fill=O,width=4);d.line([(sx,52),(sx,21+bob)],fill='#9a653b',width=2)
        d.line([(sx-1,27+bob),(sx+1,27+bob)],fill=GOLD,width=2)
        r=5 if casting and f in (2,3) else 3
        d.ellipse((sx-r-2,18+bob-r-2,sx+r+2,18+bob+r+2),fill=(255,158,45,45))
        d.ellipse((sx-r,18+bob-r,sx+r,18+bob+r),fill='#c96e26',outline=O)
        d.ellipse((sx-r+1,18+bob-r+1,sx+r-1,18+bob+r-1),fill='#ffd269')
        d.ellipse((sx-1,16+bob,sx+1,19+bob),fill='#fff7d1')
        if casting and f in (1,2,3):
            for dx,dy in ((-7,-4),(6,-6),(8,3),(-6,5)):
                d.line([(sx+dx,18+bob+dy),(sx+dx+1,18+bob+dy)],fill='#ffe6a6')
        if back:d.line([(30,29+bob),(28,44)],fill=light);d.line([(34,30+bob),(38,48)],fill=dark)
    return im

def build(out):
    out=Path(out);out.mkdir(parents=True,exist_ok=True)
    for kind in ('heavy','mage'):
        counts=(4,6,7,4) if kind=='heavy' else (4,6,6,4)
        for team in PALETTES:
            sheet=Image.new('RGBA',(sum(counts)*64,256))
            for row,direction in enumerate(('down','left','right','up')):
                col=0
                for action,count in zip(('idle','walk','swing','shield'),counts):
                    for f in range(count):sheet.paste(draw(kind,team,direction,action,f),(col*64,row*64));col+=1
            sheet.save(out/f'{team}_{kind}_v2.png')
    review=Image.new('RGBA',(6*64,8*64),'#151c29')
    for k,kind in enumerate(('heavy','mage')):
        for row,direction in enumerate(('down','left','right','up')):
            for f in range(6):review.alpha_composite(draw(kind,'blue',direction,'walk',f),(f*64,(k*4+row)*64))
    review.resize((768,1024),Image.Resampling.NEAREST).save(out/'heavy_mage_walk_review.png')
if __name__=='__main__':build(sys.argv[1])

