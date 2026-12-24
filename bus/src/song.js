// 노래 일곱 곡. 전부 새로 지었다.
// 적는 법: 음이름+옥타브+길이. d54 = 높은 레를 네 칸. r은 쉼. 한 곡은 여덟 마디씩 네 토막
const N={c:0,d:2,e:4,f:5,g:7,a:9,b:11};
export const midi=s=>{const m=/^([a-g])([#b]?)(\d)$/.exec(s);return N[m[1]]+(m[2]==='#'?1:m[2]==='b'?-1:0)+(+m[3]+1)*12};
const parse=(s,div,id)=>{const out=[];let t=0;for(const bar of s.split('|')){const t0=t;for(const w of bar.trim().split(/\s+/)){if(!w)continue;const m=/^(r|[a-g][#b]?\d)(\d+)$/.exec(w);if(!m)throw new Error(id+' 음표 '+w);const d=+m[2];if(m[1]!=='r')out.push([t,d,midi(m[1])]);t+=d}if(t-t0!==div)throw new Error(id+' 마디 길이 '+(t-t0)+' ≠ '+div+' : '+bar)}return[out,t/div]};
const Q={'':[0,4,7],m:[0,3,7],7:[0,4,7,10],maj7:[0,4,7,11],m7:[0,3,7,10],9:[0,4,7,10,14],maj9:[0,4,7,11,14],m9:[0,3,7,10,14],6:[0,4,7,9],m6:[0,3,7,9],sus4:[0,5,7],'7sus4':[0,5,7,10],'9sus4':[0,5,7,10,14],add9:[0,4,7,14],dim:[0,3,6,9]};
export const chord=s=>{const m=/^([A-G])([#b]?)([^/]*)(?:\/([A-G])([#b]?))?$/.exec(s),pc=(a,b)=>(N[a.toLowerCase()]+(b==='#'?1:b==='b'?11:0))%12,r=pc(m[1],m[2]),q=Q[m[3]];if(!q)throw new Error('화음 '+s);return{s,r,pcs:q.map(i=>(r+i)%12),bass:m[4]?pc(m[4],m[5]):r}};
/* on: 토막마다 켜는 악기. p 깔개 b 밑음 g 기타 a 펼침 c 안내 선율 n 종 d 북 l 주선율 */
export const SONGS={
 morning:{n:'아침밥',bpm:98,div:16,beats:4,lead:'marimba',l2:'flute',on:['pbgl','pbgladn','pbcLadg','pal'],
  gt:[['b',0],['s',4],['b2',8],['s',12],['s',14]],bs:'0 6 8 14',ar:'0 . 2 . 3 . 4 . 3 . 2 . 3 . 4 .',dr:[{D:'0 10',T:'4 12',S:'0 2 4 6 8 10 12 14'},{D:'0 6 10',T:'4 12 15',S:'0 2 4 6 8 10 12 14'}],
  ch:['C|Am7|Dm7|G7sus4 G7|Em7|A7|Dm7 G7|C','C|Am7|F|G7|Cmaj7|A7|Dm7 G7|C','Fmaj7|G|Em7|Am7|Dm7|G7|C|C7','Fmaj7|Em7|Dm7|Cmaj7|Fmaj7|Em7|Dm7 G7sus4|C'],
  m:['g44 e52 g52 a54 g52 e52|c54 d52 e52 c56 r2|a44 d52 f52 a54 g52 f52|e54 d52 b42 d56 r2|g44 e52 g52 b54 a52 g52|e54 c#52 e52 a56 r2|f54 e52 d52 b44 d52 e52|c58 r4 g44',
   'g44 e52 g52 a54 g52 e52|c54 d52 e52 g56 r2|a54 f52 a52 c64 a52 f52|g54 f52 d52 b46 r2|c54 e52 g52 b54 a52 g52|a54 e52 c#52 g54 f52 e52|d54 f52 a52 g54 f52 d52|c58 r8',
   'a56 g52 f54 c54|b46 d52 g58|g56 e52 b44 d54|c512 e54|f56 e52 d54 a44|b44 d54 f54 a54|g512 e54|c58 a#48','a48 c58|b48 g48|f48 a48|g412 r4|a48 c58|b48 d58|c58 b48|c512 r4']},
 field:{n:'밭매기',bpm:104,div:12,beats:4,lead:'flute',l2:'marimba',on:['bgl','pbglda','pbcLadn','pbal'],
  gt:[['b',0],['s',3],['s',5],['b2',6],['s',9],['s',11]],bs:'0 5 6 11',ar:'0 2 3 4 3 2 0 2 3 4 3 2',dr:[{D:'0 6',T:'3 9',S:'0 2 3 5 6 8 9 11'},{D:'0 5 6',T:'3 9 11',S:'0 2 3 5 6 8 9 11'}],
  ch:['G|G|C|G|Em7|A7|D|D7','G|G7/B|C|Cm|G/D|D7|G|G','C|D/C|Bm7|Em7|Am7|D7|G|G7','Cmaj7|Bm7|Am7|G|Cmaj7|Bm7|Am7 D7|G'],
  m:['b42 d51 g53 b52 a51 g53|e52 d51 b43 d56|c52 e51 g53 a52 g51 e53|d52 b41 g43 b46|e52 g51 b53 a52 g51 e53|c#52 e51 a53 g52 e51 c#53|d53 f#53 a53 c63|b52 a51 f#53 d56',
   'b42 d51 g53 b52 a51 g53|f52 g51 d53 b46|c52 e51 g53 c62 b51 a53|g52 d#51 c53 g56|b52 g51 d53 g52 b51 d63|c62 a51 f#53 d52 f#51 a53|g59 r3|r12',
   'e56 g56|f#56 a56|f#53 d53 b46|g53 f#53 e56|c53 e53 a56|f#53 a53 c66|b59 g53|f56 d56','g49 b43|a46 f#46|e49 g43|d412|g46 b46|d56 f#56|e56 c56|b412']},
 dusk:{n:'노을 왈츠',bpm:92,div:12,beats:3,lead:'reed',l2:'piano',on:['bgl','pbgla','pbgcLa','pbaln'],
  gt:[['b',0],['s',4],['s',8]],bs:'0',ar:'0 . 2 3 4 3 5 . 4 3 2 .',dr:[{D:'0',T:'8',S:'4 8'},{D:'0',T:'4 8',S:'4 8 10'}],
  ch:['F|C/E|Dm7|Bbmaj7|F/A|Gm7|C7|C7','F|C/E|Dm7|Bbmaj7|Am7|Gm7 C7|F|F','Dm|A7/C#|Dm/C|G7/B|Bbmaj7|F/A|Gm7|C7','Bbmaj7|C|Am7|Dm7|Gm7|C7|F|F'],
  m:['c54 f54 a54|g58 e54|f56 e52 d54|d58 bb44|a44 c54 f54|d54 g54 f54|e58 d54|c58 r4','c54 f54 a54|bb54 a54 g54|a56 g52 f54|d58 f54|e54 c54 e54|d54 bb44 e54|f512|r12',
   'a58 f54|g58 e54|f54 e54 d54|b48 d54|d54 f54 a54|c64 a54 f54|g54 bb54 a54|g512','d512|e512|c58 e54|a412|bb48 d54|c58 bb44|a412|r12']},
 fire:{n:'모닥불',bpm:72,div:16,beats:4,lead:'flute',l2:'celesta',on:['gl','pgbl','pgbLc','pgn'],
  gt:[['b',0],[1,2],[2,4],[3,6],['b2',8],[2,10],[3,12],[2,14]],bs:'0',ar:'0 . . . 3 . . . 4 . . . 2 . . .',dr:[{D:'0',S:'8'},{D:'0 10',S:'8'}],
  ch:['Dadd9|A/C#|Bm7|F#m7|G|D/F#|Em7|A7sus4','Dadd9|A/C#|Bm7|F#m7|Gmaj7|D/F#|Em7 A7|Dadd9','Gmaj7|A/G|F#m7|Bm7|Em7|A7|Dmaj7|D7','Gmaj7|F#m7|Em7|Dmaj7|Gmaj7|F#m7|Em7 A7sus4|Dadd9'],
  m:['f#56 e52 d58|e56 c#52 a48|d56 c#52 b44 d54|c#58 a48|b46 c#52 d54 g54|f#512 d54|e56 f#52 g54 b44|a412 r4','f#56 g52 a58|e56 c#52 a48|d56 e52 f#54 b54|a58 f#58|g56 f#52 e54 d54|f#56 d52 a48|b44 c#54 e54 d54|d512 r4',
   'b58 a54 g54|a512 e54|a56 g52 f#54 c#54|d512 r4|g56 f#52 e54 b44|c#54 e54 g54 b54|a512 f#54|f#58 c58','r8 b48|a412 r4|r8 g48|f#412 r4|r4 b44 d54 f#54|e512 r4|d58 b48|a412 r4']},
 sail:{n:'돛 올려',bpm:112,div:12,beats:4,lead:'flute',l2:'string',on:['bgdl','pbgdla','pbcdLa','bdgn'],
  gt:[['b',0],['s',2],['s',3],['b2',6],['s',8],['s',9],['s',11]],bs:'0 3 6 9',ar:'0 2 3 4 3 2 0 2 3 5 3 2',dr:[{D:'0 6',H:'3 9',d:'5 11',S:'0 2 3 5 6 8 9 11'},{D:'0 5 6',H:'3 9 10 11',d:'2 8',S:'0 2 3 5 6 8 9 11'}],
  ch:['Em|G|A|Em|C|G/B|Am7|B7sus4 B7','Em|G|A|Em|C|D|Em|Em','C|D|Bm7|Em7|C|D|G|B7','Em|Em|A|A|C|D|Em|Em'],
  m:['e53 g52 a51 b56|d63 b52 g51 d56|c#53 e52 a51 c#66|b52 a51 g53 e56|e53 g52 c61 e63 d63|b53 g53 d56|c53 e53 a53 g53|f#56 d#56','e53 g52 a51 b56|d63 b52 g51 d56|c#53 e52 a51 c#66|b52 a51 g53 e56|e53 g52 c61 e66|d63 a53 f#56|e59 r3|r6 b43 d53',
   'g56 e56|a56 f#56|b53 a52 f#51 d56|e59 g53|c63 b53 g56|a53 b53 d66|b59 r3|a53 f#53 d#56','r6 e46|g49 r3|r6 a46|c#59 r3|r6 c56|d56 f#56|e59 r3|r12']},
 hush:{n:'눈밭',bpm:80,div:16,beats:4,lead:'celesta',l2:'flute',on:['pal','pabl','pabLc','pan'],
  gt:[['b',0],[1,4],[2,8],[3,12]],bs:'0',ar:'0 . 3 . 4 . 5 . 4 . 3 . 5 . 4 .',dr:[{S:'8'},{S:'8 14'}],
  ch:['Dmaj7|C#m7|Bm7|Amaj7|Dmaj7|E/D|C#m7|F#7','Dmaj7|C#m7|Bm7|Amaj7|Dmaj7|E7sus4|Amaj7|Amaj7','F#m7|D|A/C#|E|F#m7|D|Bm7|E7sus4','Dmaj7|E/D|C#m7|F#m7|Bm7|E7|Amaj7|Amaj7'],
  m:['a54 c#64 b54 a54|g#58 e58|f#54 a54 g#54 f#54|e512 r4|f#54 a54 c#68|b56 a52 g#58|e54 g#54 b58|a#58 f#58','a54 c#64 b54 a54|g#58 b58|d64 c#64 b54 f#54|a58 e58|f#54 a54 d68|c#64 b54 a54 g#54|a512 r4|r16',
   'c#68 a58|f#512 a54|e58 c#58|b412 e54|a58 c#68|d68 a58|b54 d64 f#58|e512 r4','r8 c#58|b412 r4|r8 g#48|a412 r4|r8 d58|b412 r4|c#512 r4|r16']},
 rainy:{n:'처마 밑',bpm:76,div:16,beats:4,lead:'piano',l2:'reed',on:['pbl','pbld','pbLdc','pban'],
  gt:[['b',0],['s',6],['b2',8],['s',14]],bs:'0 7 8',ar:'0 . . 3 . . 4 . . 3 . . 2 . . .',dr:[{D:'0 7',T:'4 12',S:'0 3 4 7 8 11 12 15'},{D:'0 7 10',T:'4 12',S:'0 3 4 7 8 11 12 15'}],
  ch:['Fmaj7|Em7 A7|Dm7|Cm7 F7|Bbmaj7|Bbm6|Am7 D7|Gm7 C7','Fmaj7|Em7 A7|Dm7|Cm7 F7|Bbmaj7|Bbm6|Am7 D7|Gm7 C7','Bbmaj7|C7|Am7|Dm7|Gm7|C7|Fmaj7|F7','Bbmaj7|Am7|Gm7|Fmaj7|Bbmaj7|Am7|Gm7 C7|Fmaj7'],
  m:['a46 c52 e56 r2|d54 c52 b42 c#58|d56 f52 a48|g46 bb42 a48|d56 f52 a56 r2|g54 f52 d52 c#58|e54 c52 a42 f#48|g44 bb44 d54 e54','a46 c52 e54 g54|f54 e52 d52 c#54 e54|f56 e52 d54 a44|bb46 c52 a48|d56 f52 a54 c64|bb54 g52 f52 d58|c54 a42 g42 f#44 c54|bb44 g44 e48',
   'f58 d58|e512 g54|c58 e58|d512 f54|bb44 d54 f54 a54|g58 e58|a512 r4|a58 eb58','r8 d58|c512 r4|r8 bb48|a412 r4|r4 d54 f54 a54|g512 r4|f58 e58|a412 r4']},
 letter:{n:'달빛 우체통',bpm:84,div:16,beats:4,lead:'reed',l2:'piano',on:['pgbl','pgbla','pgbdLac','pgln'],
  gt:[['b',0],[1,2],[2,4],[3,6],['b2',8],[2,10],[3,12],[2,14]],bs:'0 8 14',ar:'0 . 2 . 3 . 4 . 3 . 2 . 4 . 3 .',dr:[{D:'0 10',T:'4 12',S:'0 4 8 12'},{D:'0 6 10',T:'4 12',S:'0 4 8 12 14'}],
  ch:['G|D/F#|Em7|C|G/B|Am7|D7sus4 D7|G','G|D/F#|Em7|C|G/B|Am7|D7sus4 D7|G','C|D|Bm7|Em7|C|G/B|Am7|D7','Cmaj7|Bm7|Am7 D7|G|Cmaj7|Bm7|Am7 D7sus4|G'],
  m:['b44 d54 g54 b52 a52|a56 f#52 d58|g54 e54 b44 e54|g56 e52 c58|d54 g54 b54 d64|c64 b52 a52 e58|d54 g54 f#54 a54|g512 r4',
   'b44 d54 g54 b52 a52|a56 f#52 d54 f#54|g54 b54 e54 g54|g56 e52 c58|d54 g54 b54 d64|e64 d62 c62 a58|b54 a52 g52 f#54 a54|g512 r4',
   'e68 d64 c64|d66 a52 f#58|b56 a52 f#54 d54|g512 b54|c64 b52 c62 e64 g54|d68 b54 g54|a54 b52 c62 e54 a54|a58 f#54 d54','e58 g54 b54|d58 f#54 a54|c64 a54 f#54 a54|b512 r4|e58 g54 b54|d68 b58|a54 g54 f#54 a54|g512 r4']}};
const near=(p,pc,lo,hi)=>{let b=null,bd=99;for(let m=lo;m<=hi;m++)if(pc.includes(m%12)){const d=Math.abs(m-p);if(d<bd){bd=d;b=m}}return b};
const hum=(i,k=0)=>{const x=Math.sin(i*12.9898+k*78.233)*43758.5453;return x-Math.floor(x)},K={D:0,d:1,T:2,S:3,C:4,H:5};
/* 한 곡을 마디별로 편다. 음 하나: [마디 안의 칸, 길이, 높이, 세기] */
export function compile(S,id=''){const div=S.div,beat=div/S.beats,CH=S.ch.flatMap(s=>s.split('|').map(b=>b.trim().split(/\s+/).map(chord))),F=CH.length,mel=[];let at0=0;for(const m of S.m){const[L,n]=parse(m,div,id);if(n!==8)throw new Error(id+' 마디 수 '+n);for(const e of L)mel.push([e[0]+at0*div,e[1],e[2]]);at0+=n}if(at0!==F)throw new Error(id+' 화음과 선율 길이가 다름');
  const at=t=>{const c=CH[Math.floor(t/div)%F];return c[Math.min(c.length-1,Math.floor((t%div)/(div/c.length)))]},B=Array.from({length:F},()=>({l:[],p:[],b:[],g:[],a:[],c:[],n:[],d:[]})),put=(k,t,d,m,v)=>B[Math.floor(t/div)%F][k].push([t%div,d,m,v]);
  mel.forEach((n,i)=>{const s=n[0]%div,ph=Math.sin(((n[0]/div)%4)/4*Math.PI)*.10;put('l',n[0],n[1],n[2],Math.min(1,.70+(s===0?.12:s%beat===0?.04:-.05)+ph+(n[1]>=beat*2?.05:0)+(hum(i)-.5)*.06))});
  let v=[55,59,62,66],cp=62;for(let b=0;b<F;b++){const C=CH[b],L=div/C.length;C.forEach((c,k)=>{const t=b*div+k*L;let up=c.pcs.slice();if(up.length>4)up=up.slice(1,5);const use=up.length<4?[...up,up[0]]:up,nv=[];for(const pc of use){let best=null,bd=99;for(let m=52;m<=72;m++)if(m%12===pc&&!nv.includes(m)){const d=Math.min(...v.map(x=>Math.abs(x-m)))+Math.abs(m-61)*.06;if(d<bd){bd=d;best=m}}if(best!=null)nv.push(best)}nv.sort((a,b)=>a-b);v=nv;c.v=nv;for(const m of nv)put('p',t,L,m,.55);let bm=36+c.bass;if(bm>45)bm-=12;c.bm=bm;const q=near(cp,[c.pcs[1],c.pcs[3]??c.pcs[2]],55,69);cp=q;put('c',t,L*.97,q,.6)})
    const c5=c=>c.bm+(c.pcs.includes((c.bm+7)%12)?7:12);S.bs.split(' ').forEach((s,j,A)=>{const p=+s,c=at(b*div+p),nx=+(A[j+1]??div);if(p>=div/2&&C.length===1&&j&&j===A.length-1&&A.length>2){/* 다음 마디로 건너가는 음 */const n=CH[(b+1)%F][0].bass,to=near(c.bm,[n],31,48);put('b',b*div+p,(nx-p)*.8,to+(to>c.bm?-2:to<c.bm?2:7),.62);return}put('b',b*div+p,(nx-p)*.92,j%2?c5(c):c.bm,j?.68:.84)});
    for(const[k,s]of S.gt){const t=b*div+s,c=at(t);if(k==='b')put('g',t,beat*2,c.bm+12,.66);else if(k==='b2')put('g',t,beat*2,c5(c)+(c5(c)<48?12:0),.55);else if(k==='s')c.v.slice(-3).forEach((m,i)=>put('g',Math.min(t+i*.09,b*div+div-.01),beat*.8,m+(m<57?12:0),.42+(s%beat===0?.05:0)));else{const L=c.v.concat(c.v[0]+12),m=L[k%L.length];put('g',t,beat*1.3,m+(m<57?12:0),.5)}}
    S.ar.split(' ').forEach((k,s)=>{if(k==='.')return;const c=at(b*div+s),L=[];for(let m=c.bm+12;m<94;m++)if(c.pcs.slice(0,4).includes(m%12))L.push(m);put('a',b*div+s,beat*1.6,L[Math.min(L.length-1,+k+1)],.46+(s%beat===0?.11:0)+(hum(b*16+s,2)-.5)*.07)});
    const D=S.dr[b%4===3?1:0];for(const k in D)for(const s of D[k].split(' ')){const q=+s;put('d',b*div+q,1,K[k],({D:.86,d:.5,T:.5,S:.36,C:.5,H:.5})[k]*(q%beat===0?1:.8)*(.94+hum(b*7+q,5)*.12))}
    if(b&1)for(const s of[div*.5,div*.75]){const c=at(b*div+s),q=c.pcs[(b+s)%c.pcs.length|0];put('n',b*div+s,beat*2,84+q-(q>7?12:0),.42)}}
  for(const b of B)for(const k in b)b[k].sort((p,q)=>p[0]-q[0]);return{S,id,div,F,beat,step:60/S.bpm/beat,bar:60/S.bpm*S.beats,CH,B,at}}
