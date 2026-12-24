// 섬 하나에서 바뀐 것들. 바꿀 때는 저장소에 적고, 저장소에서 온 것을 땅에 얹는다
import{G,fire}from'./g.js';import{IT}from'./data.js';import{cells,size}from'./things.js';import{C,G as GR,PAVE,SOFT,dayOf}from'./land.js';import{NODE,PICKN,daily,xmarks}from'./live.js';import{isWall}from'./build.js';
const FLAT=new Set(['rug','stage','gate','dockp','bridge']);
export class Isle{
  constructor(L,col,st,one){this.L=L;this.col=col;this.one=one;this.st=st;this.day=-1;L.P=new Map();L.P0=L.P0||new Map();for(const[i,o]of L.O)if((PICKN[o.k]||o.k==='bottle')&&!IT[o.k]?.put&&o.nat){L.P0.set(i,o);L.O.delete(i)}for(const[i]of L.P0)L.b0.O.delete(i);this.picked=new Map();this.off=false;this.un=st.on(one?`${col}/${one}`:col+'/',(p,v,old)=>{if(!this.off&&(!one||p===`${col}/${one}`))this.apply(v||{},old||{})})}
  key(i){const L=this.L;if(this.one)return`${this.col}/${this.one}`;return`${this.col}/c${((i/L.n/C)|0)*100+((i%L.n)/C|0)}`}
  put(i,layer,v){this.st.put(this.key(i),{[layer]:{[i]:v}})}
  setO(i,o){this.put(i,'o',o?[o]:0)}setU(i,o){this.put(i,'u',o?[o]:0)}setB(i,b){this.put(i,'b',b?[b]:0)}setG(i,h,t,w){this.put(i,'g',[h,t,w])}
  pick(i){this.put(i,'p',dayOf(G.now()))}
  /* 여러 칸을 한꺼번에. 같은 쪽지끼리 모아 적는다 */
  batch(L0){const m=new Map();for(const[i,layer,v]of L0){const k=this.key(i);let o=m.get(k);if(!o)m.set(k,o={});(o[layer]||(o[layer]={}))[i]=v}for(const[k,o]of m)this.st.put(k,o)}
  apply(v,old){const L=this.L,W=G.W&&G.W.L===L?G.W:null;let wl=0;const ch=(a,b)=>JSON.stringify(a)!==JSON.stringify(b),X=i=>i%L.n,Z=i=>(i/L.n)|0;
    for(const k in v.g||{})if(ch(v.g[k],old.g?.[k])){const i=+k,[h,t,w]=v.g[k];const deep=L.H[i]<0||h<0||L.W[i]!==w;L.H[i]=h;L.T[i]=t;L.W[i]=w;W?.dirty(X(i),Z(i));if(deep&&W)this.deep=1;wl=wl||this.L.room?.[i]}
    for(const[lay,O,F]of[['u',L.U,L.UF],['o',L.O,L.F]])for(const k in v[lay]||{})if(ch(v[lay][k],old[lay]?.[k])){const i=+k,r=v[lay][k],was=O.get(i),nw=Array.isArray(r)?r[0]:null;const mv=!was||!nw||was.k!==nw.k||was.r!==nw.r;if(mv&&was){for(const[x,z]of cells(was.k,was.r||0,X(i),Z(i)))if(L.in(x,z)){F.delete(L.i(x,z));W?.dirty(x,z,false)}O.delete(i)}if(nw){O.set(i,nw);if(mv)cells(nw.k,nw.r||0,X(i),Z(i)).forEach(([x,z],q)=>{if(q&&L.in(x,z))F.set(L.i(x,z),i);W?.dirty(x,z,false)})}W?.dirty(X(i),Z(i),false);if(IT[was?.k]?.put||IT[nw?.k]?.put){wl=1;fire('put',i,nw,was)}fire('obj',i,nw,was)}
    for(const k in v.b||{})if(ch(v.b[k],old.b?.[k])){const i=+k,r=v.b[k];if(r)L.B.set(i,r[0]);else L.B.delete(i);W?.dirty(X(i),Z(i));wl=1}
    for(const k in v.p||{})if(v.p[k]!==old.p?.[k]){const i=+k;this.picked.set(i,v.p[k]);if(v.p[k]===this.day||L.trip){L.P.delete(i);W?.dirty(X(i),Z(i),false)}}
    if(wl)G.H&&G.H.L===L&&G.H.touch()}
  /* 날이 바뀌면 줍는 것들이 새로 떨어진다 */
  tick(now){const d=dayOf(now),L=this.L;if(d===this.day)return;this.day=d;L.P.clear();for(const[i,o]of L.P0)if(this.picked.get(i)!==d&&!(L.trip&&this.picked.has(i)))L.P.set(i,o);if(!L.trip)for(const[i,k]of daily(L,d))if(this.picked.get(i)!==d&&!L.P.has(i))L.P.set(i,{k,r:i&3,v:i%4,s:1,dx:0,dz:0});if(!L.trip)for(const i of xmarks(L,d))if(this.picked.get(i)!==d)L.P.set(i,{k:'digspot',r:0,v:0,s:1,dx:0,dz:0});if(G.W?.L===L)for(const c of G.W.ch.values()){c.ld=true}if(G.W)G.W.re=true}
  /* 그 자리에 놓을 수 있나 */
  fits(k,r,x,z){const L=this.L,c=cells(k,r,x,z),f=IT[k]?.flat;let h=null;for(const[a,b]of c){if(!L.in(a,b))return'밖';const i=L.i(a,b),y=L.H[i];if(y<0)return'바다엔 못 놔요';if(L.W[i])return'물이 있어요';if(h===null)h=y;else if(y!==h)return'바닥이 안 평평해요';if(L.B.has(i)&&!(k==='gate'))return'벽이 있어요';if(f?(L.U.has(i)||L.UF.has(i)):this.busy(i))return'다른 게 있어요';if(L.U.get(i)?.y!=null)return'여긴 못 놔요'}return''}
  /* 풀이나 나뭇가지처럼 치우고 놓아도 되는 건 빈자리로 친다 */
  busy(i){const L=this.L;if(L.F.has(i))return true;const o=L.O.get(i);return!!o&&!(NODE[o.k]?.kind==='cut')}
  clearable(i){const o=this.L.O.get(i);return o&&NODE[o.k]?.kind==='cut'}
  dispose(){this.off=true;this.un?.()}
}
export const flat=k=>FLAT.has(k);
