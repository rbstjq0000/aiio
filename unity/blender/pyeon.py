# 편 나누는 창 그림(Resources/Pyeon). 게임에서 찍어 둔 손이랑 얼굴(img/pyeon. 다시 찍기는 시험 dongS=pyson;pyGot=폴더)에 먹선을 두르고 붙임
# python -X utf8 blender/pyeon.py  (unity 폴더에서)
import os
from PIL import Image, ImageChops, ImageDraw, ImageFilter
A, B = 'blender/img/pyeon/', 'Assets/Resources/Pyeon/'; INK = (51, 34, 31, 255); os.makedirs(B, exist_ok=True)
def rd(n): return Image.open(A + 'py_' + n + '.png').convert('RGBA')
def seon(im, w=9, pad=None):      # 둘레에 먹선
    pad = w + 4 if pad is None else pad; c = Image.new('RGBA', (im.width + 2 * pad, im.height + 2 * pad)); c.paste(im, (pad, pad)); a = c.split()[3]; d = a
    for _ in range(w // 2): d = d.filter(ImageFilter.MaxFilter(5)) if _ % 2 == 0 else d.filter(ImageFilter.MaxFilter(3))
    d = d.filter(ImageFilter.GaussianBlur(1.4)).point(lambda v: max(0, min(255, int((v - 90) * 3.2)))); o = Image.new('RGBA', c.size, INK); o.putalpha(d); o.alpha_composite(c); return o
def son(n, bot, rot=0):      # 손목 아래는 둥글게 자름
    im = rd(n); m = Image.new('L', im.size, 0); ImageDraw.Draw(m).rectangle((0, 0, im.width, bot), fill=255); im.putalpha(ImageChops.multiply(im.split()[3], m)); im = im.crop(im.getbbox()); im = seon(im)
    return im.rotate(rot, Image.BICUBIC, expand=True) if rot else im
def kan(im, s=256):      # 네모 칸 가운데에
    im = im.crop(im.getbbox()); k = (s - 4) / max(im.size); im = im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS); c = Image.new('RGBA', (s, s)); c.alpha_composite(im, ((s - im.width) // 2, (s - im.height) // 2)); return c
def eol(n, s): im = rd('eol_' + n); im = im.crop(im.getbbox()); im = seon(im, 8); k = s / im.height; return im.resize((round(im.width * k), s), Image.LANCZOS)
def hwa(w, h, c, rot):      # 통통한 화살표
    K = 4; im = Image.new('RGBA', (w * K, h * K)); d = ImageDraw.Draw(im); W, H = w * K, h * K; p = [(H * .08, H * .30), (W - H * .62, H * .30), (W - H * .62, H * .06), (W - H * .06, H * .5), (W - H * .62, H * .94), (W - H * .62, H * .70), (H * .08, H * .70)]; d.polygon(p, fill=c); im = im.resize((w, h), Image.LANCZOS); return seon(im, 9).rotate(rot, Image.BICUBIC, expand=True)
def bu(c, im, x, y, rot=0):
    if rot: im = im.rotate(rot, Image.BICUBIC, expand=True)
    c.alpha_composite(im, (round(x - im.width / 2), round(y - im.height / 2)))
def jul(im, h): return im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
H = {'badak': son('badak', 588), 'deung': son('deung', 588), 'gawi': son('gawi2', 660), 'bawi': son('bawi2', 590), 'garik': son('garik', 640, -90)}
for n, im in H.items(): kan(im).save(B + n + '.png')
NO, PA, BB = (255, 205, 74, 255), (88, 146, 236, 255), (236, 104, 84, 255)
kan(hwa(220, 170, (255, 255, 255, 255), 180)).save(B + 'oen.png'); kan(hwa(220, 170, (255, 255, 255, 255), 0)).save(B + 'oreun.png')
def pan(): return Image.new('RGBA', (456, 304))
c = pan(); bu(c, jul(H['badak'], 250), 138, 156, 12); bu(c, jul(H['deung'], 250), 318, 156, -12); c.save(B + 'deden.png')
c = pan(); bu(c, hwa(112, 88, PA, 180), 62, 170); bu(c, hwa(112, 88, BB, 0), 394, 170); bu(c, eol('soon', 262), 228, 158); c.save(B + 'gakja.png')
c = pan(); bu(c, eol('deok', 214), 104, 128, 5); bu(c, eol('hyun', 214), 352, 128, -5); bu(c, jul(H['bawi'], 138), 184, 226, -14); bu(c, jul(H['gawi'], 158), 272, 218, 14); c.save(B + 'daepyo.png')
c = pan(); [bu(c, eol(n, 158), x, y, r) for n, x, y, r in (('bora', 84, 92, 18), ('min', 212, 84, -10), ('dong', 348, 96, -22), ('boy', 142, 212, -14), ('eun', 290, 214, 12))]; c.save(B + 'amu.png')
