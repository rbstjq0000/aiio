# 시험 창 둘을 나란히 구경하는 창. 시험이 돌고 있으면 화면이 저절로 들어옴. 최소화해 두면 그대로 있음(저절로 안 올라옴)
#   왼쪽 단추: 그 칸 크게 보기(다시 누르면 두 칸). 오른쪽 단추: 그 칸 지금 화면이랑 앞 4초를 Builds/이야기/이상한 데 에 저장
import socket, threading, time, io, os, collections, tkinter as tk
from PIL import Image, ImageTk, ImageDraw, ImageFont
POK = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'Builds', '이야기', '이상한 데'); N = 8
jpg = {}; seen = {}; geul = {}; film = {i: collections.deque() for i in range(N)}; isang = collections.deque(maxlen=40); su = collections.Counter(); al = ['', 0]
s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM); s.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 1 << 22)
try: s.bind(('127.0.0.1', 47301))
except OSError: raise SystemExit('이미 떠 있음')
def deut():
    while True:
        try: b = s.recv(65535)
        except OSError: continue
        k, n, b = b[0:1], b[1], b[2:]; now = time.time()
        if n >= N: continue
        if k == b'H': jpg[n] = b; seen[n] = now; f = film[n]; f.append((now, b)); [f.popleft() for _ in range(len(f)) if now - f[0][0] > 4.2]
        elif k == b'J': geul[n] = (b.decode('utf-8', 'replace').strip(), now)
        elif k == b'I': t = b.decode('utf-8', 'replace'); isang.appendleft((time.strftime('%H:%M:%S'), n + 1, t)); su[t.split(' ')[0]] += 1
threading.Thread(target=deut, daemon=True).start()
def font(z):
    for f in ('malgun.ttf', 'NanumGothic.ttf'):
        try: return ImageFont.truetype(f, z)
        except OSError: pass
    return ImageFont.load_default()
F, G = font(14), font(13); r = tk.Tk(); r.title('CCTV'); r.geometry('1290x520'); r.configure(bg='#14161a'); c = tk.Label(r, bd=0, bg='#14161a'); c.pack(fill='both', expand=True); keun = [-1]; cur = [None]; cell = {}
def kan(n, w, h):
    now = time.time(); im = None
    if n in jpg and now - seen[n] < 6:
        try: im = Image.open(io.BytesIO(jpg[n])).convert('RGB').resize((w, h))
        except Exception: im = None
    g, t = geul.get(n, ('', 0)); live = now - t < 8
    if im is None: im = Image.new('RGB', (w, h), (28, 31, 36)); d = ImageDraw.Draw(im); d.text((w / 2, h / 2), '그림 없이 도는 중' if live else '쉬는 중', font=F, fill=(120, 126, 136), anchor='mm')
    d = ImageDraw.Draw(im); m = f'{n + 1}  {g if live else ""}'; x = d.textlength(m, font=F); d.rectangle((0, 0, x + 14, 22), fill=(16, 18, 22)); d.text((7, 2), m, font=F, fill=(236, 238, 242)); return im
def geurim():
    if r.state() == 'iconic': r.after(500, geurim); return
    W, H = max(300, c.winfo_width()), max(200, c.winfo_height()); im = Image.new('RGB', (W, H), (20, 22, 26)); cell.clear()
    if keun[0] >= 0:
        w = min(W, H * 16 // 9); h = w * 9 // 16; im.paste(kan(keun[0], w, h), ((W - w) // 2, (H - h) // 2)); cell[keun[0]] = (0, 0, W, H)
    else:
        w = (W - 4) // 2; h = min(w * 9 // 16, H - 60); w = min(w, h * 16 // 9); x0 = (W - w * 2 - 4) // 2
        for i in range(2): x = x0 + i * (w + 4); im.paste(kan(i, w, h), (x, 0)); cell[i] = (x, 0, x + w, h)
        d = ImageDraw.Draw(im); now = time.time(); q = h + 8; d.text((10, q), '다른 애들  ' + ('   '.join(f'{n + 1} {g}' for n, (g, t) in sorted(geul.items()) if n > 1 and now - t < 8) or '없음'), font=F, fill=(160, 168, 180)); q += 24
        d.text((10, q), '잡힌 것  ' + ('없음' if not su else '   '.join(f'{k} {v}' for k, v in su.most_common(6))), font=F, fill=(250, 208, 120)); q += 24
        for t, n, m in list(isang):
            if q > H - 18: break
            d.text((10, q), f'{t}  {n}번  {m}'[:int(W / 7)], font=G, fill=(200, 204, 212)); q += 18
    if time.time() - al[1] < 2.5: d = ImageDraw.Draw(im); x = d.textlength(al[0], font=F); d.rectangle(((W - x) / 2 - 14, H - 46, (W + x) / 2 + 14, H - 16), fill=(250, 208, 120)); d.text((W / 2, H - 31), al[0], font=F, fill=(20, 22, 26), anchor='mm')
    cur[0] = ImageTk.PhotoImage(im); c.configure(image=cur[0]); r.after(120, geurim)
def eodi(e): return next((n for n, (a, b, x, y) in cell.items() if a <= e.x < x and b <= e.y < y), -1)
def keuge(e): n = eodi(e); keun[0] = -1 if keun[0] >= 0 else n
def jjik(e):
    n = eodi(e); f = list(film[n]) if n >= 0 else []
    if not f: return
    os.makedirs(POK, exist_ok=True); p = os.path.join(POK, time.strftime('CCTV_%m%d_%H%M%S_') + f'{n + 1}번'); open(p + '_지금.jpg', 'wb').write(f[-1][1]); k = [f[int(i * (len(f) - 1) / 15)] for i in range(16)]; im = Image.new('RGB', (1920, 1080)); [im.paste(Image.open(io.BytesIO(b)).convert('RGB').resize((480, 270)), (i % 4 * 480, i // 4 * 270)) for i, (_, b) in enumerate(k)]; im.save(p + '_앞4초.jpg', quality=86); open(p + '.txt', 'w', encoding='utf-8').write(geul.get(n, ('',))[0] + '\n' + '\n'.join(f'{t} {m}번 {x}' for t, m, x in isang)); al[:] = ['찍음. 뭐가 이상한지 채팅에 한마디만', time.time()]
c.bind('<Button-1>', keuge); c.bind('<Button-3>', jjik); geurim(); r.mainloop()
