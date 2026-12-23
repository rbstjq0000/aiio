// 보이는 섬. 땅 묶음, 그 위에 놓인 것들, 바다
import T from'./three.js';import{U}from'./gfx.js';import{Pools,place}from'./pool.js';import{build,groundMat,seaMat,brookMat,depthTex}from'./ground.js';import{C,G,PAVE,yOf}from'./land.js';import{NATURE,castOf}from'./nature.js';import{h2,noise,clamp,TAU}from'./base.js';import{Q}from'./view.js';
/* 이름표 → 모양. 다른 파일들이 여기 보탠다 */
export const LIB={},NOCAST=new Set();for(const k in NATURE){LIB[k]=NATURE[k];if(!castOf(k))NOCAST.add(k)}
export const lib=k=>{const f=LIB[k];if(!f){console.warn('모양 없음',k);return null}const m=f();return{g:m.build?m.build():m,cast:!NOCAST.has(k),wall:/^(w\d_|fence_|hedge_|sfence_)/.test(k)}};
export const INST={};                              // 놓인 것 → 그릴 조각들. INST[k](o,x,y,z,add)
const VAR={oak:['oak','oak2'],bamboo:['bamboo','bamboo2'],rock:['rock','rock2']};
export class World{constructor(view,L){this.v=view;this.L=L;this.g=new T.Group();view.s.add(this.g);this.n=Math.ceil(L.n/C);this.ch=new Map();this.pools=new Pools(this.g,lib);this.vis=[];this.key='';this.re=true;this.fx=new Map();this.gh=[];
    const d=depthTex(L);this.dt=d;const s=new T.PlaneGeometry(520,520);s.rotateX(-Math.PI/2);this.sea=new T.Mesh(s,seaMat());this.sea.position.set(L.n/2,0,L.n/2);this.sea.renderOrder=3;this.sea.receiveShadow=true;this.g.add(this.sea)}
  dispose(){this.v.s.remove(this.g);for(const c of this.ch.values()){c.a?.geometry.dispose();c.b?.geometry.dispose()}this.pools.dispose();this.dt.t.dispose()}
  c(cx,cz){const k=cz*this.n+cx;let c=this.ch.get(k);if(!c){c={cx,cz,gd:true,ld:true,list:[],a:null,b:null,lit:[]};this.ch.set(k,c)}return c}
  /* 칸 하나가 바뀌면 그 묶음과 맞닿은 묶음을 다시 만든다 */
  dirty(x,z,g=true){for(let a=-1;a<=1;a++)for(let b=-1;b<=1;b++){const cx=Math.floor((x+a)/C),cz=Math.floor((z+b)/C);if(cx<0||cz<0||cx>=this.n||cz>=this.n)continue;const c=this.c(cx,cz);if(g)c.gd=true;c.ld=true}this.re=true}
  dirtyAll(){for(const c of this.ch.values())c.gd=c.ld=true;this.re=true}
  deep(){this.dt.f()}
  mk(c){const r=build(this.L,c.cx,c.cz);for(const[k,g,m]of[['a',r.g,groundMat],['b',r.w,brookMat]]){if(c[k]){c[k].geometry.dispose();if(!g){this.g.remove(c[k]);c[k]=null;continue}c[k].geometry=g}else if(g){const e=c[k]=new T.Mesh(g,m());e.receiveShadow=true;e.castShadow=k==='a';if(k==='b')e.renderOrder=2;e.matrixAutoUpdate=false;this.g.add(e)}}c.gd=false}
  /* 묶음 안에 서 있는 것들 줄 세우기 */
  li(c){let tm=0;const L=this.L,out=[],lit=[],dr=[],n=L.n,x0=c.cx*C,z0=c.cz*C,x1=Math.min(n,x0+C),z1=Math.min(n,z0+C),dk=Q[this.v.q].deco;const add=e=>{out.push(e);return e};
    for(let z=z0;z<z1;z++)for(let x=x0;x<x1;x++){const i=z*n+x,h=L.H[i];if(h<-3)continue;const o=L.O.get(i),B=L.B.get(i);if(B&&INST.wall){INST.wall(this,B,x,z,add,lit);if(B.f===2)dr.push(i)}
      const u=L.U.get(i);if(u)INST[u.k](u,x,z,add,lit,this);if(!o&&!B&&!L.F.has(i)&&!(L.room&&L.room[i])&&L.T[i]!==6){const p=L.P?.get(i);if(p){this.nat(p,x,z,add);continue}}
      if(o){const f=INST[o.k];if(f)f(o,x,z,add,lit,this);else this.nat(o,x,z,add);if(o.c||o.p||o.b)tm=1}else if(!B&&!u&&!L.F.has(i)&&!L.UF.has(i)&&!(L.room&&L.room[i]))this.deco(x,z,i,h,dk,add)}
    c.list=out;c.lit=lit;c.dr=dr;c.tm=tm;c.ld=false}
  nat(o,x,z,add){const L=this.L,px=x+.5+(o.dx||0),pz=z+.5+(o.dz||0),y=L.y(px,pz),vs=VAR[o.k],k=vs?vs[(o.v||0)%vs.length]:o.k;const e=add(place(k,px,y,pz,(o.r||0)*Math.PI/2+(o.v||0)*.7+x,o.s||1,(h2(x,z,8)-.5)*.14));const f=this.fx.get(z*L.n+x);if(f){e.a[0]=f[0];e.a[1]=f[1]}return e}
  deco(x,z,i,h,dk,add){const L=this.L,t=L.T[i],w=L.W[i],r=h2(x,z,77);if(w){if(r<.10){const y=L.water(x,z);add(place(h2(x,z,5)<.3?'lilyf':'lily',x+.5,y+.01,z+.5,r*60,.8+h2(x,z,6)*.5))}return}if(h<0)return;
    if(t===1){if(r<.012*dk)add(place('star',x+.5,L.y(x+.5,z+.5)+.01,z+.5,r*900,1));else if(r<.03*dk)add(place('stone',x+.3+r*8,L.y(x+.5,z+.5),z+.5,r*700,.8));return}
    if(t===14){if(r<.045*dk)add(place(h2(x,z,4)<.6?'crystal':'crystal2',x+.3+h2(x,z,2)*.4,yOf(h),z+.3+h2(x,z,3)*.4,r*900,.22+h2(x,z,6)*.26,0));return}
    if(t===11){if(r<.07*dk)add(place('leafy',x+.2+h2(x,z,2)*.6,yOf(h)+.01,z+.2+h2(x,z,3)*.6,r*90,.9+h2(x,z,6)*.5));else if(r<.10*dk)add(place('fl2',x+.5,yOf(h),z+.5,r*60,1));return}
    if(t!==0&&t!==10)return;const f=noise(x*.11,z*.11,61),m=noise(x*.07+9,z*.07,71);if(r<(.20+m*.26)*dk){add(place(h2(x,z,4)<.5?'tuft':'tuft2',x+.2+h2(x,z,2)*.6,yOf(h),z+.2+h2(x,z,3)*.6,r*40,.85+h2(x,z,6)*.5,(h2(x,z,9)-.5)*.1))}
    else if(f>.18&&r<.20+m*.26+(f-.14)*1.05*dk){const k=Math.floor(clamp(noise(x*.05,z*.05,91)*3.4+3+(h2(x,z,12)-.5)*1.4,0,5.99));add(place('fl'+k,x+.2+h2(x,z,2)*.6,yOf(h),z+.2+h2(x,z,3)*.6,r*50,.9+h2(x,z,6)*.45))}
    else if(r>.988)add(place('stone',x+.5,yOf(h),z+.5,r*900,.7+h2(x,z,6)*.5))}
  aging(dt){this.ag=(this.ag||0)+dt;if(this.ag<.5)return;this.ag=0;const v=this.vis.filter(c=>c.tm);if(!v.length)return;this.ai=((this.ai||0)+1)%v.length;v[this.ai].ld=true}
  /* 칸에 짧은 움직임. 1 뿅, 2 흔들, 3 쓰러짐, 4 쏙 */
  play(x,z,k,wait=0){this.fx.set(z*this.L.n+x,[U.uT.value+wait,k]);this.c(Math.floor(x/C),Math.floor(z/C)).ld=true;this.re=true}
  update(budget=2){const v=this.v,vis=[],y1=9;let key='';for(let cz=0;cz<this.n;cz++)for(let cx=0;cx<this.n;cx++)if(v.sees(cx*C-1,cz*C-1,cx*C+C+1,cz*C+C+1,-2,y1+3)){const c=this.c(cx,cz);vis.push(c);key+=cz*this.n+cx+','}
    const on=new Set(vis);for(const c of this.ch.values()){const s=on.has(c);if(c.a)c.a.visible=s;if(c.b)c.b.visible=s}
    const a=v.at;vis.sort((p,q)=>Math.hypot(p.cx*C+8-a.x,p.cz*C+8-a.z)-Math.hypot(q.cx*C+8-a.x,q.cz*C+8-a.z));let left=budget;for(const c of vis){if(c.gd&&left>0){this.mk(c);left--}if(c.ld){this.li(c);this.re=true}}
    if(key!==this.key||this.re){this.key=key;this.re=false;this.vis=vis;this.pools.draw(vis.map(c=>c.list).concat([this.gh.map(g=>g.e)]))}return left<budget}
  /* 잠깐만 보이는 것. 쓰러지는 나무 같은 */
  ghost(k,x,y,z,ry,s,anim,sec=1){const e=place(k,x,y,z,ry,s,0);e.a[0]=U.uT.value;e.a[1]=anim;this.gh.push({e,t:U.uT.value+sec});this.re=true}
  tidy(){const t=U.uT.value,n=this.gh.length;if(n){this.gh=this.gh.filter(g=>g.t>t);if(this.gh.length!==n)this.re=true}if(this.fx.size>60)for(const[k,f]of this.fx)if(t-f[0]>6)this.fx.delete(k)}
  settle(){for(let i=0;i<200&&this.update(99);i++);}
}
