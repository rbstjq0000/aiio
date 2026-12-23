// 저장. 섬은 작은 쪽지 여러 장으로 나뉘어 있고, 바뀐 줄만 덧쓴다. 함께 쓰는 저장소가 있으면 그리로, 없으면 이 기기에
const plain=v=>v&&typeof v==='object'&&!Array.isArray(v);
export const merge=(a,b)=>{const o={...(plain(a)?a:{})};for(const k in b){const v=b[k];o[k]=plain(v)?merge(o[k],v):v}return o};
const wait=ms=>new Promise(k=>setTimeout(k,ms));
export class Store{
  constructor(){this.D=new Map();this.L=[];this.q=new Map();this.busy=new Set();this.tm=new Map();this.raw=new Map();this.up=new Map();this.kind='';this.can=true;this.err=null}
  get(p){return this.D.get(p)}
  on(pre,f){const e=[pre,f];this.L.push(e);for(const[k,v]of this.D)if(k.startsWith(pre))f(k,v,undefined);return()=>{this.L=this.L.filter(q=>q!==e)}}
  tell(p,v,old){for(const[pre,f]of this.L)if(p.startsWith(pre))f(p,v,old)}
  /* 바뀐 줄만 덧쓰기 */
  put(p,x){if(!this.can)return;const old=this.D.get(p),v=merge(old,x),q=this.q.get(p);this.D.set(p,v);this.q.set(p,{s:q?.s||0,x:q?merge(q.x,x):x});this.tell(p,v,old);this.later(p)}
  /* 통째로 새로 쓰기 */
  set(p,v){if(!this.can)return;const old=this.D.get(p);this.D.set(p,v);this.q.set(p,{s:1,x:v});this.tell(p,v,old);this.later(p)}
  del(p){if(!this.can)return;const old=this.D.get(p);this.D.delete(p);this.q.set(p,{s:2});this.tell(p,undefined,old);this.later(p)}
  later(p,ms=this.ms||260){if(this.tm.has(p))return;this.tm.set(p,setTimeout(()=>{this.tm.delete(p);this.flush(p)},ms))}
  /* 보내는 중인 것과 막 보낸 것은 잠깐 들고 있다가, 밖에서 옛 모습이 와도 그 위에 얹는다 */
  async flush(p){if(this.busy.has(p))return;const q=this.q.get(p);if(!q)return;this.q.delete(p);this.busy.add(p);const L=this.up.get(p)||[];L.push(q);this.up.set(p,L);const drop=()=>{const M=this.up.get(p);if(!M)return;const i=M.indexOf(q);if(i>=0)M.splice(i,1);if(!M.length)this.up.delete(p)};let again=0;
    try{await this.write(p,q);setTimeout(()=>{drop();if(this.raw.has(p))this.mix(p)},1500)}catch(e){drop();const c=e?.code||'';let bad='';if(c==='revoked'||c==='not_granted'||c==='capability_disabled')bad='gone';else if(c==='quota_exceeded')bad='full';else if(c==='invalid_argument')bad='deny';else{again=1;q.n=(q.n||0)+1;if(q.n<8){const m=this.q.get(p);this.q.set(p,m?(m.s?m:{s:q.s,x:merge(q.x,m.x),n:q.n}):q)}else bad='deny'}if(bad){this.err=bad;this.onErr?.(bad,p);if(this.raw.has(p))this.mix(p)}}
    this.busy.delete(p);if(this.q.has(p))this.later(p,again?Math.min(8000,700*2**(q.n-1))+Math.random()*600:120)}
  get idle(){return!this.q.size&&!this.busy.size}
  /* 밖에서 온 새 모습. 아직 못 보낸 내 것은 그 위에 얹는다 */
  take(p,v){this.raw.set(p,v);this.mix(p)}
  mix(p){let v=this.raw.get(p);const old=this.D.get(p),q=this.q.get(p);for(const e of[...(this.up.get(p)||[]),...(q?[q]:[])])v=e.s===2?undefined:e.s===1?e.x:merge(v,e.x);if(v===undefined){if(old===undefined)return;this.D.delete(p)}else this.D.set(p,v);this.tell(p,v,old)}
}
/* 이 기기에만. 같은 기기의 다른 창과는 서로 알린다 */
export class LocalStore extends Store{
  constructor(w){super();this.kind='local';this.w='seom1:'+w+':';try{for(let i=0;i<localStorage.length;i++){const k=localStorage.key(i);if(k.startsWith(this.w))try{this.D.set(k.slice(this.w.length),JSON.parse(localStorage.getItem(k)))}catch(e){}}}catch(e){this.no=true}try{this.b=new BroadcastChannel(this.w);this.b.onmessage=e=>{const[p,v]=e.data;this.take(p,v)}}catch(e){}}
  async write(p){const v=this.D.get(p);this.raw.set(p,v);try{if(v===undefined)localStorage.removeItem(this.w+p);else localStorage.setItem(this.w+p,JSON.stringify(v))}catch(e){this.no=true}try{this.b?.postMessage([p,v])}catch(e){}}
}
/* 함께 쓰는 저장소 */
export class DbStore extends Store{
  constructor(db,uid){super();this.kind='db';this.ms=600;this.db=db;this.uid=uid;this.E=new Set();this.sub=new Map();this.me='t'+Math.random().toString(36).slice(2,10)}
  /* 묶음 하나를 통째로 듣는다. 처음 답이 올 때까지 기다린다 */
  open(cols){return Promise.all(cols.map(c=>new Promise(ok=>{let done=false;const fin=v=>{if(!done){done=true;ok(v)}},t=setTimeout(()=>fin(false),12000);this.sub.set(c,this.db.collection(c).onSnapshot(s=>{for(const ch of s.docChanges()){const p=c+'/'+ch.doc.id;if(ch.type==='removed'){this.E.delete(p);this.take(p,undefined)}else{this.E.add(p);this.take(p,ch.doc.data())}}if(!s.metadata.fromCache){clearTimeout(t);fin(true)}},e=>{this.err=this.err||'gone';clearTimeout(t);fin(false);this.onErr?.(this.err,c)}))}))).then(a=>a.every(Boolean))}
  close(c){this.sub.get(c)?.();this.sub.delete(c);for(const k of[...this.D.keys()])if(k.startsWith(c+'/')){this.D.delete(k);this.E.delete(k)}}
  async write(p,q){const d=this.db.doc(p);if(q.s===2)return d.delete();if(q.s===1){await d.set(q.x);this.E.add(p);return}if(this.E.has(p))return d.update(q.x);
    /* 아직 없는 쪽지는 먼저 자리를 맡고 만든다. 둘이 한꺼번에 만들어도 한쪽 것이 지워지지 않는다 */
    for(let k=0;k<6;k++){const a=await d.acquire({holder:this.me,ttlMs:2500});if(a.acquired){const s=await d.get();if(s.exists&&Object.keys(s.data()||{}).length)await d.update(q.x);else await d.set(q.x);this.E.add(p);return}await wait(300+Math.random()*400);const s=await d.get();if(s.exists&&Object.keys(s.data()||{}).length){this.E.add(p);return d.update(q.x)}}await d.set(merge(this.D.get(p),q.x));this.E.add(p)}
}
