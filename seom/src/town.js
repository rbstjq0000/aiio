// 마을: 다 같이 모아서 키우기, 상자, 맨 처음 찾은 사람, 자리 비운 사이 있었던 일
import{G,fire,on}from'./g.js';import{my,cnt,take,give}from'./my.js';import{TOWN,IT,info,CROP}from'./data.js';import{hstr}from'./base.js';import{clean,num}from'./net.js';
const plain=v=>v&&typeof v==='object'&&!Array.isArray(v)?v:{};
export const uid=()=>G.net.uid||my.id;
export class Town{
  get d(){return plain(G.st.get('isle/town'))}
  get lv(){const u=plain(this.d.up);let l=0;while(l<TOWN.length-1&&u['l'+l])l++;return l}
  get now(){return TOWN[this.lv]}
  sum(k,l=this.lv){let s=0;const c=plain(plain(this.d.c)['l'+l]);for(const u in c)s+=num(plain(c[u])[k],0,99999);return s}
  mine(k){return num(plain(plain(plain(this.d.c)['l'+this.lv])[uid()])[k],0,99999)}
  get rooms(){return G.H&&G.where==='home'?G.H.list.filter(b=>b.ok&&b.kind).length:this.rm||0}
  get pals(){return G.pals?G.pals.all().length:0}
  left(k){return Math.max(0,(this.now.need?.[k]||0)-this.sum(k))}
  give(k,n){n=Math.min(n,cnt(k),this.left(k));if(n<=0||!G.st.can)return 0;take(k,n);const l='l'+this.lv;G.st.put('isle/town',{c:{[l]:{[uid()]:{[k]:this.mine(k)+n}}}});fire('did','town',n);return n}
  ok(){const t=this.now;return!!t.need&&Object.keys(t.need).every(k=>!this.left(k))&&(!t.room||this.rooms>=t.room)&&(!t.pal||this.pals>=t.pal)}
  up(){if(!this.ok())return;const l=this.lv;G.st.put('isle/town',{up:{['l'+l]:G.now()}});log('town',l+1);fire('town',l+1);G.net.act('town',G.me.x,G.me.z,String(l+1))}
  who(){const c=plain(plain(this.d.c)['l'+this.lv]);return Object.keys(c).length}}
/* ───── 상자 ───── 사람마다 넣고 뺀 것을 따로 적고 더해서 본다 */
const bp=i=>'bag/'+(G.where==='home'?'h':'t')+i,hk=id=>'k'+hstr(id).toString(36);
export function chest(i){const d=plain(plain(G.st.get(bp(i))).u),S=new Map();for(const u in d){const m=plain(d[u]);for(const k in m){const e=m[k];if(!Array.isArray(e)||typeof e[0]!=='string'||e[0].length>60)continue;S.set(e[0],(S.get(e[0])||0)+num(e[1],-1e6,1e6))}}const o={};for(const[k,v]of S)if(v>0)o[k]=v;return o}
export function chestAdd(i,id,n){if(!G.st.can)return false;const m=plain(plain(plain(G.st.get(bp(i))).u)[uid()]),k=hk(id),c=Array.isArray(m[k])?num(m[k][1],-1e6,1e6):0;G.st.put(bp(i),{u:{[uid()]:{[k]:[id,c+n]}}});return true}
export const chestPut=(i,id,n)=>{n=Math.min(n,cnt(id));if(n>0&&chestAdd(i,id,n))take(id,n);G.snd?.play('drop')};
export const chestTake=(i,id,n)=>{n=Math.min(n,chest(i)[id]||0);if(n>0&&chestAdd(i,id,-n))give(id,n);G.snd?.play('pick')};
/* ───── 맨 처음 ───── */
export const firstOf=id=>{const e=plain(G.st.get('isle/first'))[hk(id)];return Array.isArray(e)?clean(e[0],10):''};
export function claim(id,n){if(!G.st.can||firstOf(id))return false;G.st.put('isle/first',{[hk(id)]:[my.name||'누구',G.now(),clean(n,20)]});return true}
on('first',id=>{const t=IT[id];if(!t||G.booting)return;const rare=t.fish||t.rare||t.k==='고물'||id==='gem';if(rare&&claim(id,t.n)&&G.st.kind==='db')G.ui?.toast(`${t.n}, 우리 섬에서 맨 처음이에요`,id);else if(rare)G.ui?.toast(`${t.n} 처음 봤어요`,id)});
/* ───── 있었던 일 ───── 사람마다 제 쪽지에 최근 열두 줄 */
const W={wake:a=>`${a} 눈을 떴어요`,house:a=>`${a} 지었어요`,town:a=>`마을이 '${TOWN[+a]?.n||''}' 됐어요`,boat:a=>`${a} 다녀왔어요`,bridge:()=>'골목에 다리를 놨어요',fish:a=>`${a} 낚았어요`,dish:a=>`${a} 끓였어요`,join:()=>'섬에 떠내려왔어요',fire:()=>'첫 불을 피웠어요',gook:()=>'국밥집 문을 열었어요',light:a=>`국 끓여서 불빛이 ${a}까지 닿았어요`};
export function log(k,a=''){if(!G.st.can)return;const p='log/'+uid(),L=G.st.get(p)?.L,o=(Array.isArray(L)?L:[]).slice(-11);o.push([G.now(),k,String(a).slice(0,40)]);G.st.put(p,{n:my.name||'누구',L:o})}
export function news(since=0,mine=true){const o=[];for(const[k,d]of G.st.D){if(!k.startsWith('log/')||(!mine&&k==='log/'+uid()))continue;const n=clean(d?.n,10);for(const e of Array.isArray(d?.L)?d.L:[])if(Array.isArray(e)&&W[e[1]]&&num(e[0],0,1e14)>since)o.push([e[0],n,W[e[1]](clean(e[2],40)),e[1]])}return o.sort((a,b)=>b[0]-a[0])}
export const ago=t=>{const m=Math.max(0,(G.now()-t)/6e4);return m<1?'방금':m<60?`${Math.floor(m)}분 전`:m<1440?`${Math.floor(m/60)}시간 전`:`${Math.floor(m/1440)}일 전`};
