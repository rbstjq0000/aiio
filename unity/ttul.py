# 시험 dongS=ttul이 적은 ttul.txt를 그림이랑 목록으로. python -X utf8 ttul.py 폴더(ttul.txt 든 데) 나갈.png
import sys
from collections import deque
from PIL import Image
K=.15
def main(d, out):
    c={}
    for l in open(d+'/ttul.txt',encoding='utf8'):
        x,z,y,g,m=map(float,l.split()); c[(round(x/K),round(z/K))]=(y,g,m)
    xs=[k[0] for k in c]; zs=[k[1] for k in c]; x0,x1,z0,z1=min(xs),max(xs),min(zs),max(zs)
    s=max(1,min(8,1400//max(x1-x0+1,z1-z0+1))); im=Image.new('RGB',((x1-x0+1)*s,(z1-z0+1)*s),(25,25,30)); px=im.load()
    bad={}
    for k,(y,g,m) in c.items():
        b = g>.09 or m>0
        col=(230,60,50) if g>.09 else (240,170,40) if m else (110+int(min(y,1)*100),)*3
        if b: bad[k]=(y,g,m)
        for a in range(s):
            for e in range(s): px[(k[0]-x0)*s+a,(z1-k[1])*s+e]=col
    im.save(out); seen=set(); o=[]
    for k in bad:
        if k in seen: continue
        q=deque([k]); seen.add(k); l=[]
        while q:
            p=q.popleft(); l.append(p)
            for a in (-1,0,1):
                for e in (-1,0,1):
                    t=(p[0]+a,p[1]+e)
                    if t in bad and t not in seen: seen.add(t); q.append(t)
        g=max(bad[p][1] for p in l); mid=(sum(p[0] for p in l)*K/len(l),sum(p[1] for p in l)*K/len(l))
        w=((max(p[0] for p in l)-min(p[0] for p in l)+1)*K,(max(p[1] for p in l)-min(p[1] for p in l)+1)*K)
        o.append((len(l),mid,w,g,sum(1 for p in l if bad[p][2])))
    o.sort(key=lambda t:-t[0])
    print(d.split('/')[-2],'x',x0*K,x1*K,'z',z0*K,z1*K,'걸린 칸',len(bad),'덩이',len(o))
    for n,m,w,g,t in o[:int(sys.argv[3]) if len(sys.argv)>3 else 14]: print(f'  {n}칸 가운데 {m[0]:.1f}/{m[1]:.1f} 크기 {w[0]:.1f}x{w[1]:.1f} 발 묻힘 {g:.2f} 몸 걸림 {t}')
main(sys.argv[1], sys.argv[2])
