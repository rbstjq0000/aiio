# 문방구에서 파는 것 포장 여덟 가지랑 값표, 병아리 상자 글씨: python -X utf8 labels5.py. 이름이랑 그림은 전부 새로 지은 것
import os, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
def word(d, xy, s, size, fill, w=0, line=None, a='mm'): d.text(xy, s, font=font(size), fill=fill, anchor=a, stroke_width=w, stroke_fill=line or fill)
def tilt(im, xy, s, size, fill, deg, w=0, line=None):
    t = Image.new('RGBA', (size * (len(s) + 2), size * 2), (0, 0, 0, 0)); word(ImageDraw.Draw(t), (t.width / 2, t.height / 2), s, size, fill, w, line); t = t.rotate(deg, resample=Image.BICUBIC, expand=True); im.paste(t, (int(xy[0] - t.width / 2), int(xy[1] - t.height / 2)), t)
def turn(im, xy, s): t = Image.new('RGBA', (180, 180), (0, 0, 0, 0)); word(ImageDraw.Draw(t), (90, 90), s, 104, '#ffffff', 3); t = t.rotate(-90); im.paste(t, (xy[0] - 90, int(xy[1] - 90)), t)
W, H = 512, 700; im = new(W * 4, H * 2 + 200, '#ffffff'); d = ImageDraw.Draw(im); O = lambda k: (k % 4 * W, k // 4 * H)
# 0 달대롱: 빨간 줄무늬 띠에 크림색
x, y = O(0); d.rectangle((x, y, x + W, y + H), fill='#fbf3dc'); [d.rectangle((x + i * 43, y, x + i * 43 + 21, y + 92), fill='#d9232e') for i in range(12)]; [d.rectangle((x + i * 43, y + H - 60, x + i * 43 + 21, y + H), fill='#d9232e') for i in range(12)]
word(d, (x + W / 2, y + 190), '달대롱', 150, '#d9232e', 5, '#d9232e'); word(d, (x + W / 2, y + 290), '쭉 빨아 먹는 딸기맛', 38, '#6a3a34')
cx, cy = x + 256, y + 440; d.ellipse((cx - 92, cy - 88, cx + 92, cy + 88), fill='#ffd9b8', outline='#7a3a2a', width=6); d.pieslice((cx - 98, cy - 100, cx + 98, cy + 70), 180, 360, fill='#5a2a1c'); d.ellipse((cx - 46, cy - 4, cx - 28, cy + 20), fill='#2a1a16'); d.ellipse((cx + 28, cy - 4, cx + 46, cy + 20), fill='#2a1a16'); d.ellipse((cx - 14, cy + 32, cx + 14, cy + 60), fill='#c8303a'); d.line((cx, cy + 46, cx + 150, cy + 130), fill='#f08aa0', width=14); [d.ellipse((cx + s * 66 - 18, cy + 18, cx + s * 66 + 18, cy + 44), fill='#ffb0a0') for s in (-1, 1)]
# 1 쫀쫀이: 초록 머리띠, 아래는 주황 속이 비침
x, y = O(1); d.rectangle((x, y, x + W, y + H), fill='#e8872c'); [d.rectangle((x + 40 + i * 54, y + 190, x + 40 + i * 54 + 44, y + H - 40), fill=('#f09a3a', '#e07c22')[i % 2]) for i in range(8)]; [d.line((x + 40 + i * 54 + 14, y + 200, x + 40 + i * 54 + 12, y + H - 50), fill='#ffc070', width=5) for i in range(8)]
d.rectangle((x, y, x + W, y + 180), fill='#1f8a3c'); d.rectangle((x, y + 168, x + W, y + 184), fill='#ffe04a'); word(d, (x + W / 2, y + 84), '쫀쫀이', 136, '#ffe04a', 9, '#0c4a1e'); d.ellipse((x + 330, y + 500, x + 490, y + 660), fill='#fff6d8', outline='#1f8a3c', width=8); word(d, (x + 410, y + 560), '구워도', 42, '#1f6a30', 1); word(d, (x + 410, y + 608), '맛있다', 42, '#1f6a30', 1)
# 2 빨노초파: 가로로 긴 껍질을 세로로 그림
x, y = O(2); d.rectangle((x, y, x + W, y + H), fill='#f8f4ea'); d.rectangle((x, y, x + W, y + 60), fill='#d6222c'); d.rectangle((x, y + H - 60, x + W, y + H), fill='#d6222c')
for i, (s, c) in enumerate((('빨', '#d8202c'), ('노', '#f0b41a'), ('초', '#1f9a48'), ('파', '#1f6ac8'))): cy = y + 138 + i * 142; d.ellipse((x + 256 - 118, cy - 66, x + 256 + 118, cy + 66), fill=c, outline='#ffffff', width=8); turn(im, (x + 256, cy), s)
# 3 삑삑이: 분홍 비닐
x, y = O(3); d.rectangle((x, y, x + W, y + H), fill='#ffc6da'); [d.polygon([(x + i * 80 - 60, y), (x + i * 80 - 20, y), (x + i * 80 + 60, y + H), (x + i * 80 + 20, y + H)], fill='#ffb2cc') for i in range(8)]; d.ellipse((x + 76, y + 170, x + 436, y + 530), fill='#ffffff', outline='#e23a7a', width=14); d.ellipse((x + 216, y + 400, x + 296, y + 480), fill='#e23a7a'); word(d, (x + 256, y + 300), '삑삑이', 112, '#e23a7a', 4); word(d, (x + 256, y + 90), '소리 나는 사탕', 52, '#a81e52', 2); word(d, (x + 256, y + 612), '불어 보세용', 52, '#a81e52', 2)
# 4 두근초코 뚜껑
x, y = O(4); d.rectangle((x, y, x + W, y + H), fill='#8fd0ea'); [d.ellipse((x + (i * 97) % W - 14, y + (i * 161) % H - 14, x + (i * 97) % W + 14, y + (i * 161) % H + 14), fill='#c4e8f4') for i in range(40)]; word(d, (x + 256, y + 210), '두근', 150, '#ffffff', 10, '#7a3a1c'); word(d, (x + 256, y + 372), '초코', 150, '#fff0b0', 10, '#7a3a1c'); word(d, (x + 256, y + 500), '숟가락으로 떠먹기', 40, '#5a2a18', 1)
# 5 후후풍선 상자
x, y = O(5); d.rectangle((x, y, x + W, y + H), fill='#2a58b8'); d.rectangle((x + 24, y + 24, x + W - 24, y + H - 24), outline='#ffe04a', width=10)
for cx, cy, r, c in ((170, 400, 110, '#ff6a8a'), (340, 330, 92, '#7ae0c0'), (330, 520, 104, '#ffd050')): d.ellipse((x + cx - r, y + cy - r, x + cx + r, y + cy + r), fill=c); d.ellipse((x + cx - r * .5, y + cy - r * .6, x + cx - r * .1, y + cy - r * .2), fill='#ffffff')
word(d, (x + 256, y + 124), '후후풍선', 104, '#ffe04a', 7, '#12285e'); word(d, (x + 256, y + 648), '짜서 뭉쳐서 후', 42, '#ffffff', 1)
# 6 뿡뿡탄: 은색 봉지
x, y = O(6); d.rectangle((x, y, x + W, y + H), fill='#c4c9ce'); [d.line((x, y + i * 9, x + W, y + i * 9 + 5), fill='#d6dade', width=3) for i in range(78)]
for cx, cy, r in ((160, 430, 84), (256, 380, 104), (356, 430, 84), (210, 490, 80), (306, 490, 80)): d.ellipse((x + cx - r - 9, y + cy - r - 9, x + cx + r + 9, y + cy + r + 9), fill='#1c1c20')
for cx, cy, r in ((160, 430, 84), (256, 380, 104), (356, 430, 84), (210, 490, 80), (306, 490, 80)): d.ellipse((x + cx - r, y + cy - r, x + cx + r, y + cy + r), fill='#d8d64a')
[d.line((x + 200 + s * 56, y + 392, x + 236 + s * 56, y + 420), fill='#1c1c20', width=12) or d.line((x + 236 + s * 56, y + 392, x + 200 + s * 56, y + 420), fill='#1c1c20', width=12) for s in (0, 1.4)]; d.arc((x + 200, y + 440, x + 316, y + 530), 190, 350, fill='#1c1c20', width=12); word(d, (x + 256, y + 150), '뿡뿡탄', 140, '#1c1c20', 6); word(d, (x + 256, y + 640), '코 막고 던질 것', 50, '#1c1c20', 2)
# 7 시원껌: 노랑 초록
x, y = O(7); d.rectangle((x, y, x + W, y + H), fill='#f2dc3a'); d.polygon([(x, y + 420), (x + W, y + 250), (x + W, y + H), (x, y + H)], fill='#2f9a4a'); tilt(im, (x + 256, y + 200), '시원껌', 130, '#1a6a34', 12, 6, '#ffffff'); d.ellipse((x + 156, y + 420, x + 356, y + 620), fill='#ffffff'); word(d, (x + 256, y + 520), '박하', 82, '#2f9a4a', 3)
# 값표: 100, 200, 300, 500, 병아리 글씨
y = H * 2
for i, s in enumerate(('100원', '200원', '300원', '500원')): d.rectangle((i * 256, y, i * 256 + 256, y + 200), fill='#fbf7ea'); d.rectangle((i * 256 + 10, y + 10, i * 256 + 246, y + 190), outline='#d23a2c', width=6); word(d, (i * 256 + 128, y + 100), s, 84, '#d2281e', 3)
d.rectangle((1024, y, 2048, y + 200), fill='#d6b07a'); tilt(im, (1340, y + 100), '병아리', 150, '#1c1a20', 2, 5); tilt(im, (1790, y + 106), '오백원', 118, '#c8281e', -2, 4); save(im, 'goods.png')
