// 노래 열 곡. 모든 곡이 같은 시계로 흐르고, 가운데 여덟 마디(B)는 같은 화음이라 열 곡을 겹치면 한 곡이 된다.
// 적는 법: 음이름+옥타브+길이. d54 = 높은 레를 네 칸. r은 쉼. 한 마디는 16칸(또는 셋잇단 느낌이면 12칸)
export const BPM=84,BAR=240/BPM,FORM=32;
const N={c:0,d:2,e:4,f:5,g:7,a:9,b:11};
export const midi=s=>{const m=/^([a-g])([#b]?)(\d)$/.exec(s);return N[m[1]]+(m[2]==='#'?1:m[2]==='b'?-1:0)+(+m[3]+1)*12};
const parse=(s,div)=>{const out=[];let t=0;for(const bar of s.split('|')){const t0=t;for(const w of bar.trim().split(/\s+/)){if(!w)continue;const m=/^(r|[a-g][#b]?\d)(\d+)$/.exec(w);if(!m)throw new Error('음표 '+w);const d=+m[2];if(m[1]!=='r')out.push([t,d,midi(m[1])]);t+=d}if(t-t0!==div)throw new Error('마디 길이 '+(t-t0)+' ≠ '+div+' : '+bar)}return out};
const Q={'':[0,4,7],m:[0,3,7],7:[0,4,7,10],maj7:[0,4,7,11],m7:[0,3,7,10],9:[0,4,7,10,14],maj9:[0,4,7,11,14],m9:[0,3,7,10,14],6:[0,4,7,9],sus4:[0,5,7],'7sus4':[0,5,7,10],'9sus4':[0,5,7,10,14],add9:[0,4,7,14],madd9:[0,3,7,14]};
export const chord=s=>{const m=/^([A-G])([#b]?)([^/]*)(?:\/([A-G])([#b]?))?$/.exec(s),pc=(a,b)=>(N[a.toLowerCase()]+(b==='#'?1:b==='b'?11:0))%12,r=pc(m[1],m[2]),q=Q[m[3]];if(!q)throw new Error('화음 '+s);return{s,r,iv:q,pcs:q.map(i=>(r+i)%12),bass:m[4]?pc(m[4],m[5]):r}};
const bars=s=>s.split('|').map(b=>b.trim().split(/\s+/).map(chord));
export const SHARED='Gmaj7|A|F#m7|Bm7|Em7|A7|Dmaj9|D/F#',CALM='Gmaj7|D/F#|Em7|A9sus4|Gmaj7|D/F#|Em7|A9sus4';
/* 고래의 노래: 다 모였을 때만 온전히 들린다 */
export const WHALE='b44 d54 a58|f#54 e54 c#58|a44 c#54 f#58|e54 d54 b48|g44 b44 f#58|e54 d54 c#54 e54|d56 e52 f#58|a512 r4';
export const SONGS=[
 {id:'port',n:'저녁배',div:12,lead:'reed',arp:'roll',gt:'waltz',dr:'port',ch:'G|D/F#|Em7|Bm7|C|G/B|Am7|D7',ch2:'G|D/F#|Em7|Bm7|Cmaj7|D7|G|G',
  a:'d54 b42 g46|a44 b42 a46|g44 b42 e56|d59 r3|e54 d52 c56|d54 b42 g46|a44 b42 c56|a49 d43',a2:'d54 b42 g46|a44 b42 a46|g44 b42 e56|d59 r3|e54 f#52 g56|f#54 e52 d56|g59 r3|r12',
  b:'b46 d56|c#56 e56|a46 c#56|d59 r3|g46 b46|a46 c#53 e53|f#59 e53|d512'},
 {id:'breath',n:'숨',div:16,lead:'flute',arp:'slow',gt:'none',dr:'none',ch:'Gmaj7|Gmaj7|A/G|A/G|F#m7|F#m7|Em9|A9sus4',ch2:'Gmaj7|Gmaj7|A/G|A/G|F#m7|F#m7|Em9|A9sus4',
  a:'r4 d512|c#54 b44 a48|r4 e512|d54 c#54 b48|r4 c#512|b44 a44 e48|g48 f#58|e516',a2:'r4 d512|c#54 b44 a48|r4 e512|d54 c#54 b48|r4 c#512|b44 a44 e48|g48 b48|a416',
  b:'d616|c#616|c#612 b54|b516|b512 a54|g516|f#516|a516'},
 {id:'eye',n:'감은 눈',div:16,lead:'piano',arp:'flow',gt:'pick',dr:'none',ch:'Bmadd9|Gmaj7|D/F#|A|Em7|Bm7|Gmaj7|F#sus4 F#7',ch2:'Bmadd9|Gmaj7|D/F#|A|Em7|Bm7|Gmaj7 F#7|Bm',
  a:'f#56 e52 d54 c#54|b48 a44 b44|d56 c#52 a48|c#512 r4|g46 a42 b44 d54|c#54 b44 f#48|b46 c#52 d54 e54|b48 a#48',a2:'f#56 e52 d54 c#54|b48 a44 b44|d56 c#52 a48|c#512 r4|g46 a42 b44 g54|f#58 d58|d56 b42 c#54 a#44|b416',
  b:'g42 b42 d52 f#52 a52 f#52 d52 b42|a42 c#52 e52 a52 e52 c#52 a42 e42|f#42 a42 c#52 e52 f#52 e52 c#52 a42|b42 d52 f#52 a52 f#52 d52 b42 a42|g42 b42 d52 e52 g52 e52 d52 b42|a42 c#52 e52 g52 e52 c#52 a42 g42|f#42 a42 d52 e52 f#52 e52 d52 a42|d516'},
 {id:'ridge',n:'등뼈',div:16,lead:'string',arp:'wide',gt:'none',dr:'ridge',ch:'Em|C|G|D|Em|C|Am7|B7sus4 B7',ch2:'Em|C|G|D|C|D|Em|Em',
  a:'e46 b42 b48|c56 b42 g48|d56 b42 d58|a412 a42 b42|e56 f#52 g58|g56 e52 c58|c54 d54 e58|e58 d#58',a2:'e46 b42 b48|c56 b42 g48|d56 b42 d58|a412 b42 d52|e56 g52 g58|f#56 e52 d58|e516|b48 e58',
  b:'f#516|e516|e516|d516|d516|c#516|d58 e58|f#516'},
 {id:'heart',n:'북나무',div:16,lead:'marimba',arp:'pulse',gt:'groove',dr:'heart',ch:'Am7|Am7|D9|D9|Am7|Am7|Fmaj7|E7sus4 E7',ch2:'Am7|Am7|D9|D9|Am7|Am7|Fmaj7 G|Am7',
  a:'a43 c53 d52 e56 r2|g52 e52 d52 c52 a48|a43 c53 d52 f#56 r2|e52 d52 c52 a42 d58|e53 g53 a52 a56 r2|g52 e52 d52 c52 e58|a43 c53 e52 g54 e54|e54 d54 b48',a2:'a43 c53 d52 e56 r2|g52 e52 d52 c52 a48|a43 c53 d52 f#56 r2|e52 d52 c52 a42 d58|e53 g53 a52 a56 r2|g52 e52 d52 c52 e58|c54 e54 d54 g54|a512 r4',
  b:'g43 b43 d52 e54 d52 b42|a43 c#53 e52 f#54 e52 c#52|a43 c#53 e52 c#54 b42 a42|b43 d53 f#52 f#54 e52 d52|g43 b43 d52 e54 d52 b42|a43 c#53 e52 g54 e52 c#52|d53 f#53 a52 f#54 e52 d52|d54 a44 f#44 a44'},
 {id:'mirror',n:'두 하늘',div:12,lead:'flute',arp:'echo',gt:'waltz',dr:'mirror',ch:'G|Em7|C|G|Am7|C|D7sus4|G',ch2:'G|Em7|C|G|Am7|C|D7sus4|G',
  a:'d54 e52 d54 b42|a44 b42 g46|e54 d52 e54 g52|d512|e54 g52 a54 g52|e54 d52 e56|d54 b42 a44 b42|g49 r3',a2:'d54 e52 d54 b42|a44 b42 g46|e54 d52 e54 g52|d512|a54 g52 e54 d52|e54 g52 e56|d54 e52 d54 a42|g412',
  b:'d54 e52 f#56|e59 r3|a44 c#52 e56|f#59 r3|g54 f#52 e56|e59 r3|f#54 e52 d56|a412'},
 {id:'wind',n:'바람개비',div:12,lead:'reed',arp:'roll',gt:'jig',dr:'wind',ch:'A|E/G#|F#m|D|A/C#|Bm7|D|E7sus4',ch2:'A|E/G#|F#m|D|A/C#|Bm7|E7|A',
  a:'c#52 d51 e53 a52 g#51 e53|e52 d51 b43 b46|c#52 d51 e53 f#52 e51 c#53|d53 f#53 a56|a52 g#51 a53 e56|f#52 e51 d53 b46|d52 c#51 d53 f#52 e51 d53|e59 r3',a2:'c#52 d51 e53 a52 g#51 e53|e52 d51 b43 b46|c#52 d51 e53 f#52 e51 c#53|d53 f#53 a56|a52 g#51 a53 e56|f#52 e51 d53 f#56|e52 f#51 g#53 b52 g#51 e53|a512',
  b:'g42 a41 b43 d52 b41 g43|a42 b41 c#53 e52 c#51 a43|f#42 a41 c#53 f#52 e51 c#53|d52 c#51 b43 d53 f#53|e52 f#51 g53 b46|c#52 d51 e53 a46|d52 e51 f#53 a53 f#53|d512'},
 {id:'sand',n:'우는 모래',div:16,lead:'string',arp:'drone',gt:'pick',dr:'sand',ch:'F#|G|F#|Em/G|F#|G|Em7|F#7',ch2:'F#|G|F#|Em/G|F#|G|Em7 F#7|Bm',
  a:'c#54 d52 c#52 a#44 c#54|d56 c#52 b48|a#44 b42 c#52 a#42 g42 f#44|g412 r4|c#54 d52 e52 f#58|g54 f#52 e52 d58|e54 d52 b42 g48|f#412 r4',a2:'c#54 d52 c#52 a#44 c#54|d56 c#52 b48|a#44 b42 c#52 a#42 g42 f#44|g412 r4|c#54 d52 e52 f#58|g54 f#52 e52 d58|e54 d52 b42 a#44 c#54|b412 r4',
  b:'b42 c#52 d52 b42 a48|c#52 d52 e52 c#52 b44 a44|a42 b42 c#52 e52 c#58|d52 e52 f#52 e52 d54 b44|g42 a42 b42 d52 e58|e52 f#52 g52 e52 c#58|f#54 e52 d52 a48|d512 r4'},
 {id:'star',n:'별자리',div:16,lead:'celesta',arp:'spark',gt:'none',dr:'none',ch:'Emaj7|F#/E|C#m7|G#m7|Amaj7|B/A|G#m7 C#m7|A9sus4',ch2:'Emaj7|F#/E|C#m7|G#m7|Amaj7|B/A|G#m7 C#m7|A',
  a:'b54 g#52 e52 d#58|c#54 e52 f#52 a#58|b54 g#52 e52 c#58|d#54 f#52 g#52 b58|c#64 b52 a52 g#58|f#54 d#52 f#52 b58|b54 g#54 e54 g#54|e516',a2:'b54 g#52 e52 d#58|c#54 e52 f#52 a#58|b54 g#52 e52 c#58|d#54 f#52 g#52 b58|c#64 b52 a52 g#58|f#54 d#52 f#52 b58|g#54 f#54 e54 c#54|c#58 e58',
  b:'r2 d62 b52 f#52 r2 d52 f#52 b52|r2 c#62 a52 e52 r2 c#52 e52 a52|r2 c#62 a52 f#52 r2 c#52 e52 a52|r2 d62 b52 f#52 r2 d52 f#52 b52|r2 d62 b52 g52 r2 e52 g52 b52|r2 c#62 a52 g52 r2 e52 g52 a52|r2 a52 f#52 e52 r2 d52 e52 f#52|a516'},
 {id:'coral',n:'물장구',div:16,lead:'marimba',arp:'calyp',gt:'calyp',dr:'coral',ch:'C|F|C|G|Am|F|Dm7|G7',ch2:'C|F|C|G|Am|F|G7|C',
  a:'g43 c53 e54 d52 c54|a43 c53 f54 e52 c54|g53 e53 c54 d52 e54|d56 b42 g48|a43 c53 e54 d52 c54|a53 g53 f54 e52 c54|d53 e53 f54 e52 d54|b43 d53 g52 f54 d54',a2:'g43 c53 e54 d52 c54|a43 c53 f54 e52 c54|g53 e53 c54 d52 e54|d56 b42 g48|a43 c53 e54 d52 c54|a53 g53 f54 e52 c54|d53 f53 g52 f54 d54|c512 r4',
  b:'b43 d53 g52 f#54 d54|c#53 e53 a52 f#54 e54|c#53 e53 f#52 e54 c#54|d53 f#53 b52 a54 f#54|g53 e53 b42 d54 e54|a53 g53 e52 c#54 e54|f#53 a53 a52 f#54 d54|d56 a42 d58'}];
/* 북 장단: 한 줄이 한 마디. D 깊은 북, d 작은 북, T 테, S 흔들이, C 손뼉, H 높은 북 */
const DR={none:['','',''],
 port:[{D:'0',T:'6',S:'0 2 3 5 6 8 9 11'},{D:'0 8',T:'6',S:'0 2 3 5 6 8 9 11'}],
 ridge:[{D:'0 8',d:'6 14'},{D:'0 3 8',d:'11 12 14'}],
 heart:[{D:'0 6 10',H:'4 12',d:'3 7 14',S:'0 2 4 6 8 10 12 14'},{D:'0 6 10',H:'4 11 12',d:'2 7 15',S:'0 2 4 6 8 10 12 14'}],
 mirror:[{D:'0',T:'2 5',d:'3 8',H:'6 9 11'},{D:'0 6',T:'2 5 8',d:'3',H:'9 10 11'}], // 굿거리: 덩 기덕 쿵 더러러러
 wind:[{D:'0 6',C:'3 9',S:'0 1 2 3 4 5 6 7 8 9 10 11'},{D:'0 6 8',C:'3 9',S:'0 1 2 3 4 5 6 7 8 9 10 11'}],
 sand:[{D:'0 6 8',T:'3 11 14',S:'2 6 10 14'},{D:'0 6 8',T:'3 10 11 14 15',S:'2 6 10 14'}],
 coral:[{D:'0 6 8 14',C:'4 12',H:'3 7 10',S:'0 2 4 6 8 10 12 14'},{D:'0 6 8 14',C:'4 12',H:'3 7 10 13 15',S:'0 2 4 6 8 10 12 14'}]};
const near=(p,pc,lo,hi)=>{let b=null,bd=99;for(let m=lo;m<=hi;m++)if(pc.includes(m%12)){const d=Math.abs(m-p);if(d<bd){bd=d;b=m}}return b};
const hum=(i,k=0)=>{const x=Math.sin(i*12.9898+k*78.233)*43758.5453;return x-Math.floor(x)};
/* 한 곡을 서른두 마디의 파트로 편다. 음 하나: [시작 칸, 길이, 높이, 세기] */
export function compile(S){const div=S.div,CH=[...bars(S.ch),...bars(S.ch2),...bars(SHARED),...bars(CALM)],off=(L,b)=>L.map(n=>[n[0]+b*div,n[1],n[2]]);const calm=div===16?'b44 d54 a58|f#54 e512|r16|r16|b44 d54 a58|b58 f#58|r16|r16':'b43 d53 a56|f#53 e59|r12|r12|b43 d53 a56|b56 f#56|r12|r12';
  const mel=[...off(parse(S.a,div),0),...off(parse(S.a2,div),8),...off(parse(S.b,div),16),...off(parse(calm,div),24)];const beat=div/4,half=div/2;
  const at=t=>{const b=Math.floor(t/div)%FORM,c=CH[b];return c[Math.min(c.length-1,Math.floor((t%div)/(div/c.length)))]};
  mel.forEach((n,i)=>{const s=n[0]%div,acc=s===0?.12:s%half===0?.07:s%beat===0?.03:-.05,ph=Math.sin(((n[0]/div)%4)/4*Math.PI)*.1;n[3]=Math.min(1,.7+acc+ph+(n[1]>=half?.05:0)+(n[2]>=78?-.06:0)+(hum(i)-.5)*.05)});
  // 둘레 화음: 앞 화음에서 가장 적게 움직이는 네 소리
  const pad=[],bass=[];let v=[55,59,62,66];for(let b=0;b<FORM;b++){const C=CH[b],L=div/C.length;C.forEach((c,k)=>{const t=b*div+k*L;let up=c.pcs.slice();if(up.length>4)up=[up[1],up[2],up[3],up[4]];const nv=[];const tar=v.slice();const use=up.length<4?[...up,up[0]]:up;for(const pc of use){let best=null,bd=99;for(let m=52;m<=72;m++)if(m%12===pc&&!nv.includes(m)){const d=Math.min(...tar.map(x=>Math.abs(x-m)))+Math.abs(m-61)*.06;if(d<bd){bd=d;best=m}}if(best!=null)nv.push(best)}nv.sort((a,b)=>a-b);v=nv;for(const m of nv)pad.push([t,L,m,.55]);let bm=36+((c.bass-0+12)%12);if(bm>44)bm-=12;if(bm<31)bm+=12;bass.push([t,L*.96,bm,.8]);c.v=nv;c.bm=bm})}
  // 1 피리: 주선율
  const P=[];P[1]=mel.map(n=>n.slice());
  // 2 해금: 화음의 안내음. 선율이 쉬면 움직이고 선율이 움직이면 머문다
  {const out=[];let p=62;const on=(a,b)=>mel.filter(n=>n[0]>=a&&n[0]<b).length,snd=t=>mel.find(n=>n[0]<=t&&n[0]+n[1]>t);for(let b=0;b<FORM;b++)for(let h=0;h<2;h++){const t=b*div+h*half,c=at(t),g=[c.pcs[1],c.pcs[3]??c.pcs[2],c.pcs[4]??c.pcs[0]].filter(x=>x!=null),m=snd(t),ok=c.pcs.filter(x=>!m||![1,11,2].includes(((m[2]-x)%12+12)%12)||g.includes(x)&&![1,11].includes(((m[2]-x)%12+12)%12));const pool=ok.filter(x=>g.includes(x)).length?ok.filter(x=>g.includes(x)):ok.length?ok:c.pcs;const q=near(p+(p>66?-1:p<57?1:0),pool,54,69),quiet=on(t,t+half)<=1;if(quiet&&h===1){const nx=at(t+half),e=near(q,[nx.pcs[1],nx.pcs[2]],54,71),st=beat;const mid=near((q+e)/2+(e>=q?1:-1),c.pcs,54,71);out.push([t,st,q,.62],[t+st,st,mid,.56])}else{const L=out[out.length-1];if(L&&L[2]===q&&L[0]+L[1]===t&&L[1]<div)L[1]+=half;else out.push([t,half,q,.6])}p=q}P[2]=out}
  // 0 하프: 곡마다 다른 펼침
  {const out=[];const AR={roll:[0,1,2,3,4,5,4,3,2,3,2,1],slow:[0,,2,,3,,4,,5,,4,,3,,2,],flow:[0,2,3,4,5,4,3,2,1,2,3,4,5,4,3,2],wide:[0,,3,,5,,3,,0,,4,,6,,4,],pulse:[0,,3,2,,3,4,,3,,2,3,,4,3,],echo:[0,,3,4,,5,,,3,,4,],drone:[0,,1,,3,1,,4,,1,3,,5,3,1,],spark:[3,5,6,5,4,6,7,6,3,5,6,5,4,6,7,6],calyp:[0,,,3,,,4,,0,,3,,5,,4,]};const A=AR[S.arp];for(let b=0;b<FORM;b++){for(let s=0;s<div;s++){const k=A[s%A.length];if(k==null)continue;const c=at(b*div+s),L=[];for(let m=c.bm+12;m<92;m++)if(c.pcs.slice(0,4).includes(m%12))L.push(m);const q=L[Math.min(L.length-1,k+(S.arp==='spark'?3:0))];out.push([b*div+s,beat*1.5,q,.48+(s%beat===0?.12:0)+(s===0?.08:0)+(hum(b*16+s,2)-.5)*.06])}}P[0]=out}
  // 3 종: 선율의 기둥음을 한 옥타브 위에서, 사이사이 화음음
  {const out=[];mel.forEach((n,i)=>{if(n[0]%half===0&&n[1]>=beat)out.push([n[0],beat*2,n[2]+(n[2]<74?12:0),.56])});for(let b=1;b<FORM;b+=2)for(const s of div===12?[7,9,10]:[10,12,14]){const t=b*div+s,c=at(t),q=c.pcs[(s+b)%c.pcs.length];if(!out.some(o=>Math.abs(o[0]-t)<beat/2))out.push([t,beat,84+((q-0+12)%12)-(q>7?12:0),.36])}P[3]=out.sort((a,b)=>a[0]-b[0])}
  // 4 북
  {const out=[],D=DR[S.dr]===undefined||!DR[S.dr][0]?(div===12?DR.port:[{D:'0',d:'8',S:'4 12'},{D:'0',d:'8 14',S:'4 12'}]):DR[S.dr];const K={D:0,d:1,T:2,S:3,C:4,H:5};for(let b=0;b<FORM;b++){const d=D[(b%4===3)?1:0],cl=b>=24;for(const k in d)for(const s of d[k].split(' ')){const q=+s;if(cl&&!(k==='D'||k==='S'))continue;out.push([b*div+q,1,K[k],({D:.9,d:.6,T:.55,S:.4,C:.55,H:.55}[k])*(q%beat===0?1:.82)*(cl?.6:1)])}}P[4]=out.sort((a,b)=>a[0]-b[0])}
  // 5 손풍금: 길게 붙든 화음과 엇박
  {const out=[],bounce=['port','wind','coral','heart'].includes(S.id);for(let b=0;b<FORM;b++){const C=CH[b],L=div/C.length;C.forEach((c,k)=>{const t=b*div+k*L,v=c.v.slice(-3);if(bounce&&b<24){const h=div===12?[2,5,8,11]:S.id==='coral'?[2,6,10,14]:[4,7,12,15];for(const s of h)if(s>=k*L&&s<(k+1)*L)for(const m of v)out.push([b*div+s,div===12?1:1.6,m+(m<60?12:0),.44])}else for(const m of v)out.push([t,L*.97,m,.42])})}P[5]=out}
  // 6 기타: 밑음과 줄 훑기
  {const out=[],G={waltz:[['b',0],['s',2],['s',5],['b2',6],['s',8],['s',11]],jig:[['b',0],['s',2],['s',3],['b2',6],['s',8],['s',9]],pick:[['b',0],[1,2],[2,4],[3,6],['b2',8],[2,10],[3,12],[2,14]],groove:[['b',0],['s',3],['b',6],['s',7],['b2',10],['s',12],['s',15]],calyp:[['b',0],['s',3],['s',6],['b2',8],['s',11],['s',14]]}[S.gt]||(div===12?[['b',0],[1,3],[2,6],[3,9]]:[['b',0],[1,4],[2,8],[3,12]]);for(let b=0;b<FORM;b++)for(const[k,s]of G){const t=b*div+s,c=at(t);if(b>=24&&s%half)continue;if(k==='b')out.push([t,half,c.bm+12,.7]);else if(k==='b2')out.push([t,half,c.bm+(c.pcs.includes((c.bm+7)%12)?19:12),.58]);else if(k==='s')c.v.slice(-3).forEach((m,i)=>out.push([t+i*.07,beat*.7,m+(m<57?12:0),.42]));else{const L=c.v.concat(c.v[0]+12);out.push([t,beat,L[k%L.length]+(L[k%L.length]<57?12:0),.5])}}P[6]=out}
  // 7 노래새: 선율 아래 화음 노래
  {const out=[];mel.forEach((n,i)=>{if(n[1]<beat*.9&&n[0]%beat)return;const c=at(n[0]);const tn=S.pent;let q=null;for(let m=n[2]-3;m>=n[2]-10;m--)if(c.pcs.includes(m%12)&&m>=57){q=m;break}if(q==null)q=n[2]-12;const nx=mel[i+1],d=Math.max(n[1],Math.min(div*.75,(nx?nx[0]:n[0]+n[1])-n[0]));out.push([n[0],d,q,.55])});P[7]=out}
  return{S,div,step:BAR/div,CH,mel,pad,bass,P,at}}
export const WHALE_N=parse(WHALE,16);
