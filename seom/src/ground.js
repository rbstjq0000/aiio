// 층진 땅을 둥글게 깎아 그린다. 한 묶음(16칸)씩
import T from'./three.js';import{mat}from'./gfx.js';import{G,SOFT,PAVE,C,yOf}from'./land.js';import{noise,h2,clamp}from'./base.js';
const R=.36,SEG=4,ARC=Array.from({length:SEG+1},(_,i)=>[Math.cos(i/SEG*Math.PI/2),Math.sin(i/SEG*Math.PI/2)]);
/* 모서리 넷: 자리, 앞 변 쪽, 뒤 변 쪽, 앞 이웃, 뒤 이웃. 이웃 0 북 1 서 2 남 3 동 */
const CN=[[0,0,1,0,0,1,0,1],[0,1,0,-1,1,0,1,2],[1,1,-1,0,0,-1,2,3],[1,0,0,1,-1,0,3,0]],NB=[[0,-1],[-1,0],[0,1],[1,0]],DG=[[-1,-1],[-1,1],[1,1],[1,-1]];
const hx=(()=>{const m={};return h=>m[h]||(m[h]=(c=>[c.r,c.g,c.b])(new T.Color(h)))})();
/* 땅 종류별 [위 색, 옆 띠 색, 무늬 번호] */
const TOP={0:['#9fd16b','#82ba56',1],1:['#f0dcaa','#dcc48c',2],7:['#b9b3aa','#a29b92',8],8:['#dfeaff','#b9cdec',9],10:['#86c06a','#6da654',1],11:['#d6b07c','#a97a4a',1],14:['#b3b4e2','#8b8ac6',8],12:['#c58a68','#a8704f',11],13:['#dfcf9c','#c9b67f',2],2:['#d2a877','#b98d5e',11],3:['#dcd2c0','#b7ac9a',4],4:['#dba873','#a9744a',5],5:['#cf7f60','#a35d44',7],6:['#8b5f41','#6f4a32',6],9:['#cfe6ea','#9fc0c8',10]};
const SANDC=[hx('#dfcf9c'),hx('#f0dcaa')];
const SOIL=[hx('#6f4c37'),hx('#a87a57')],ROCK=[hx('#6d6761'),hx('#a19a90')],GEM=[hx('#64609a'),hx('#8f8ccc')];
/* 방 안 맨땅은 다진 흙바닥으로 보인다 */const floorOf=(L,x,z)=>{const t=L.t(x,z);return L.room&&!PAVE.has(t)&&!L.w(x,z)&&L.in(x,z)&&L.room[L.i(x,z)]>0?2:t};
const wallAt=(L,x,z)=>{const b=L.in(x,z)&&L.B.get(L.i(x,z));return!!b&&b.m<10&&b.f!==5},roomAt=(L,x,z)=>!!L.room&&L.in(x,z)&&L.room[L.i(x,z)]>0;
/* 벽 칸은 방 쪽 절반만 바닥을 이어 깐다 */
function sill(b,L,x,z,y){const put=(X0,Z0,X1,Z1,t)=>{const tp=TOP[t]||TOP[2],Y=y+(UPH[t]||.04),c=hx(tp[0]),q=[[X0,Z0],[X0,Z1],[X1,Z1],[X1,Z0]].map(([a,d])=>b.v(a,Y,d,0,1,0,c,tp[2]));b.i.push(q[0],q[1],q[2],q[0],q[2],q[3])},H=[[x,z,x+1,z+.5],[x,z,x+.5,z+1],[x,z+.5,x+1,z+1],[x+.5,z,x+1,z+1]],on=NB.map(([a,c])=>roomAt(L,x+a,z+c));
  on.forEach((v,e)=>{if(v)put(...H[e],floorOf(L,x+NB[e][0],z+NB[e][1]))});DG.forEach(([a,c],k)=>{if(!roomAt(L,x+a,z+c)||on[a<0?1:3]||on[c<0?0:2])return;put(a<0?x:x+.5,c<0?z:z+.5,a<0?x+.5:x+1,c<0?z+.5:z+1,floorOf(L,x+a,z+c))})}
const NAT=new Set([0,7,8,10,11,12,14]);const base0=(L,x,z)=>{const t=L.t(x,z);if(!PAVE.has(t))return t;const b=L.b0?L.b0.T[L.i(x,z)]:0;return PAVE.has(b)?0:b};const near=(u,v)=>u<.5?(v<.5?0:1):(v<.5?3:2);
const w1=(x,z)=>[noise(x*.33,z*.33,41)*.13,noise(x*.33+40,z*.33,43)*.13];const warp=(x,z)=>{const a=Math.floor(x),c=Math.floor(z),u=x-a,v=z-c;if(!u&&!v){const p=w1(x,z);return[x+p[0],z+p[1]]}const p=w1(a,c),q=w1(a+1,c),r=w1(a,c+1),t=w1(a+1,c+1),f=i=>(p[i]*(1-u)+q[i]*u)*(1-v)+(r[i]*(1-u)+t[i]*u)*v;return[x+f(0),z+f(1)]};
class Buf{constructor(){this.p=[];this.n=[];this.c=[];this.k=[];this.i=[];this.m=0}
  v(x,y,z,nx,ny,nz,c,k,q=1){const w=warp(x,z);this.p.push(w[0],y,w[1]);this.n.push(nx,ny,nz);this.c.push(c[0]*q,c[1]*q,c[2]*q);this.k.push(k);return this.m++}
  geo(){const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(this.p,3));g.setAttribute('normal',new T.Float32BufferAttribute(this.n,3));g.setAttribute('color',new T.Float32BufferAttribute(this.c,3));g.setAttribute('aK',new T.Float32BufferAttribute(this.k,1));g.setIndex(this.m>65535?new T.Uint32BufferAttribute(this.i,1):new T.Uint16BufferAttribute(this.i,1));g.computeBoundingSphere();return g}}
export function build(L,cx,cz){const b=new Buf(),w=new Buf(),x0=cx*C,z0=cz*C;
  for(let z=z0;z<z0+C;z++)for(let x=x0;x<x0+C;x++){if(!L.in(x,z))continue;const h=L.h(x,z),wt=L.w(x,z),t=floorOf(L,x,z);if(h<=-4&&!wt)continue;
    const y=L.top(x,z),nt=NB.map(([a,c])=>L.top(x+a,z+c)),dt=DG.map(([a,c])=>L.top(x+a,z+c)),pv=PAVE.has(t),base=wt?13:pv?(L.b0?(b0=>PAVE.has(b0)?0:b0)(L.b0.T[L.i(x,z)]):0):t,tp=TOP[base]||TOP[0],ct=hx(tp[0]),cs=hx(tp[1]),kt=tp[2],soft=SOFT(t)&&!wt;
    if(wt){water(w,L,x,z)}
    if(soft){// 모래와 바다 밑은 비스듬히
      let fl=true;for(let a=-1;a<=1&&fl;a++)for(let c=-1;c<=1;c++)if(L.so(x+a,z+c)!==y){fl=false;break}const N=fl?1:h<-2?2:4,id=[];for(let j=0;j<=N;j++)for(let i=0;i<=N;i++){const X=x+i/N,Z=z+j/N,yy=L.sy(X-(i===N?1e-6:0),Z-(j===N?1e-6:0)),e=.3,nx=L.sy(X-e,Z)-L.sy(X+e,Z),nz=L.sy(X,Z-e)-L.sy(X,Z+e),l=Math.hypot(nx,2*e,nz);const m=clamp((yy+.42)/.5);id.push(b.v(X,yy,Z,nx/l,2*e/l,nz/l,SANDC[0].map((v,q)=>v+(SANDC[1][q]-v)*m),2,.97+h2(X*2,Z*2,3)*.05))}for(let j=0;j<N;j++)for(let i=0;i<N;i++){const a=j*(N+1)+i,q=[id[a],id[a+1],id[a+N+1],id[a+N+2]],Y=q.map(e=>b.p[e*3+1]);/* 높이가 비슷한 쪽으로 가른다 */if(Math.abs(Y[0]-Y[3])<=Math.abs(Y[1]-Y[2]))b.i.push(q[0],q[2],q[3],q[0],q[3],q[1]);else b.i.push(q[0],q[2],q[1],q[1],q[2],q[3])}
      // 이웃이 더 낮은데 이어지지 않으면 옆면
      for(let e=0;e<4;e++){const[a,c]=NB[e];if(SOFT(L.t(x+a,z+c))&&!L.w(x+a,z+c))continue;if(nt[e]<y-.02)wall(b,edge(x,z,e,0,0),y,nt[e]-.06,cs,kt,SOIL)}
      fillets(b,L,x,z,y,nt,dt);continue}
    // 단단한 땅: 낮은 쪽 모서리를 둥글게
    const low=nt.map(v=>v<y-.02),out=[];const rd=CN.map((q,k)=>low[q[6]]&&low[q[7]]&&dt[k]<y-.02);
    for(let k=0;k<4;k++){const[px,pz,ux,uz,wx,wz,ea,eb]=CN[k],X=x+px,Z=z+pz;if(rd[k]){for(const[c,s]of ARC)out.push([X+R*(ux+wx)-R*(wx*c+ux*s),Z+R*(uz+wz)-R*(wz*c+uz*s)])}else out.push([X,Z])}
    const nat=NAT.has(base)&&!wt,cc=nat?CN.map(([px,pz])=>{let r=0,g=0,bl=0,n=0;for(let a=-1;a<1;a++)for(let c=-1;c<1;c++){const X=x+px+a,Z=z+pz+c;if(L.h(X,Z)!==h||L.w(X,Z))continue;const q=base0(L,X,Z);if(!NAT.has(q))continue;const e=hx(TOP[q][0]);r+=e[0];g+=e[1];bl+=e[2];n++}return n?[r/n,g/n,bl/n]:ct}):null,mid=nat?[0,1,2].map(i=>(cc[0][i]+cc[1][i]+cc[2][i]+cc[3][i]+ct[i]*2)/6):ct;
    const cen=b.v(x+.5,y,z+.5,0,1,0,mid,kt),id=out.map(([a,c])=>b.v(a,y,c,0,1,0,nat?cc[near(a-x,c-z)]:ct,kt,.985+h2(a*8|0,c*8|0,5)*.03));for(let i=0;i<id.length;i++)b.i.push(cen,id[i],id[(i+1)%id.length]);
    const soil=t===14?GEM:h>=5||t===7?ROCK:SOIL;
    for(let e=0;e<4;e++)if(low[e]){const s=rd[e],f=rd[(e+1)%4];/* 변 e 는 모서리 e-1 → e? */const A=CN.findIndex(q=>q[7]===e),B=CN.findIndex(q=>q[6]===e);wall(b,edge(x,z,e,rd[A]?R:0,rd[B]?R:0),y,Math.min(nt[e],wt?y-.3:nt[e])-(SOFT(L.t(x+NB[e][0],z+NB[e][1]))?.34:.06),cs,kt,soil)}
    for(let k=0;k<4;k++)if(rd[k]){const[px,pz,ux,uz,wx,wz,ea,eb]=CN[k],X=x+px,Z=z+pz,a=nt[ea],c=nt[eb],yl=Math.min(a,c),lo=a<=c?ea:eb,[da,dc]=NB[lo],lt=L.w(x+da,z+dc)?13:L.t(x+da,z+dc),lc=TOP[PAVE.has(lt)?0:lt]||TOP[0];
      const pts=ARC.map(([co,s])=>[X+R*(ux+wx)-R*(wx*co+ux*s),Z+R*(uz+wz)-R*(wz*co+uz*s),-(wx*co+ux*s),-(wz*co+uz*s)]);const step=d=>{/* 양옆 높이가 다르면 그 사이 옆면도 막는다 */if(Math.abs(a-c)<=.03)return;const hi=Math.max(a,c),[ga,gc]=NB[a>c?ea:eb],gt=TOP[L.t(x+ga,z+gc)]||TOP[0];const e=.06;wall(b,a>c?[[X-e*ux,Z-e*uz,wx,wz],[X+R*ux,Z+R*uz,wx,wz]]:[[X+R*wx,Z+R*wz,ux,uz],[X-e*wx,Z-e*wz,ux,uz]],hi,yl-d,hx(gt[1]),gt[2],SOIL)};const sf=SOFT(lt)&&!L.w(x+da,z+dc);wall(b,pts,y,yl-(sf?.34:.06),cs,kt,soil);if(sf){const N=2,ar=[];for(let j=0;j<=N;j++)for(let i=0;i<=N;i++){const X2=X+(ux+wx)*R*i/N,Z2=Z+(uz+wz)*R*j/N;ar.push(b.v(X2,L.sy(X2,Z2),Z2,0,1,0,hx(lc[0]),lc[2],.985))}const fl=(ux+wx)*(uz+wz)<0;for(let j=0;j<N;j++)for(let i=0;i<N;i++){const a=j*(N+1)+i,p=[a,a+N+1,a+N+2,a,a+N+2,a+1];if(fl)p.reverse();b.i.push(...p.map(q=>ar[q]))}step(.34);continue}
      const col=hx(lc[0]),o=b.v(X,yl,Z,0,1,0,col,lc[2]),ar=pts.map(q=>b.v(q[0],yl,q[1],0,1,0,col,lc[2]));for(let i=0;i<SEG;i++)b.i.push(o,ar[i+1],ar[i]);
      step(.04)}
    fillets(b,L,x,z,y,nt,dt);
    if(L.room&&wallAt(L,x,z)){sill(b,L,x,z,y);if(PAVE.has(t)&&!NB.some(([a,c])=>roomAt(L,x+a,z+c)))pave(b,L,x,z,y,t,h)}else if(pv&&!wt)pave(b,L,x,z,y,t,h)}
  return{g:b.m?b.geo():null,w:w.m?w.geo():null}}
/* 변 하나의 두 끝. e: 0 북(오른쪽→왼쪽) 1 서 2 남 3 동 */
function edge(x,z,e,a,b){return e===0?[[x+1-a,z,0,-1],[x+b,z,0,-1]]:e===1?[[x,z+a,-1,0],[x,z+1-b,-1,0]]:e===2?[[x+a,z+1,0,1],[x+1-b,z+1,0,1]]:[[x+1,z+1-a,1,0],[x+1,z+b,1,0]]}
/* 옆면: 풀 테두리가 살짝 나오고 그 아래 흙 */
function wall(b,pts,y,yb,cs,kt,soil){if(yb>=y)return;const H=y-yb,lip=Math.min(.17,H*.5),rows=[[y,0,.55,cs,kt,1.04],[y-lip*.45,.055,.12,cs,kt,1],[y-lip,.045,-.35,cs,kt,.86],[y-lip,-.005,0,soil[1],3,.72],[Math.max(yb,y-lip-.22),-.005,0,soil[1],3,1],[yb,0,0,soil[0],3,.92]];const id=rows.map(([yy,o,ny,c,k,q])=>pts.map(p=>{const l=Math.hypot(1,ny);return b.v(p[0]+p[2]*o,yy,p[1]+p[3]*o,p[2]/l,ny/l,p[3]/l,c,k,q)}));for(let r=0;r<rows.length-1;r++){if(r===2)continue;for(let i=0;i<pts.length-1;i++)b.i.push(id[r][i],id[r+1][i],id[r+1][i+1],id[r][i],id[r+1][i+1],id[r][i+1])}}
/* 둘레가 높은 안쪽 모서리는 오목하게 메운다 */
function fillets(b,L,x,z,y,nt,dt){for(let k=0;k<4;k++){const[px,pz,ux,uz,wx,wz,ea,eb]=CN[k],yf=Math.min(nt[ea],nt[eb],dt[k]);if(yf<y+.2)continue;const[da,dc]=NB[nt[ea]<=nt[eb]?ea:eb];if(L.w(x+da,z+dc))continue;const lt=L.t(x+da,z+dc);if(SOFT(lt))continue;const tp=TOP[PAVE.has(lt)?0:lt]||TOP[0],X=x+px,Z=z+pz,pts=ARC.map(([c,s])=>[X+R*(ux+wx)-R*(wx*c+ux*s),Z+R*(uz+wz)-R*(wz*c+uz*s),wx*c+ux*s,wz*c+uz*s]),col=hx(tp[0]),o=b.v(X,yf,Z,0,1,0,col,tp[2]),ar=pts.map(q=>b.v(q[0],yf,q[1],0,1,0,col,tp[2]));for(let i=0;i<SEG;i++)b.i.push(o,ar[i+1],ar[i]);wall(b,pts.slice().reverse(),yf,y-.05,hx(tp[1]),tp[2],SOIL)}}
/* 깔아 둔 길, 마루, 밭 */
const UPH={2:.03,3:.05,4:.09,5:.05,6:.12,9:.05};
function pave(b,L,x,z,y,t,h){const up=UPH[t]||.04,r=t===4||t===9?.1:.32,ins=t===4?.0:.045,Y=y+up,tp=TOP[t],inn=roomAt(L,x,z),same=NB.map(([a,c])=>(floorOf(L,x+a,z+c)===t&&L.h(x+a,z+c)===h&&!L.w(x+a,z+c)&&(inn||!wallAt(L,x+a,z+c)))||(inn&&wallAt(L,x+a,z+c))),out=[],nn=[],wet=t===6&&L.wet?.(L.i(x,z)),q=wet?.68:1;
  for(let k=0;k<4;k++){const[px,pz,ux,uz,wx,wz,ea,eb]=CN[k],a=same[ea]?0:ins,c=same[eb]?0:ins,X=x+px+wx*a+ux*c,Z=z+pz+wz*a+uz*c;if(!same[ea]&&!same[eb])for(const[co,s]of ARC){out.push([X+r*(ux+wx)-r*(wx*co+ux*s),Z+r*(uz+wz)-r*(wz*co+uz*s)]);nn.push([-(wx*co+ux*s),-(wz*co+uz*s),1])}else{out.push([X,Z]);nn.push([-(same[ea]?0:wx)-(same[eb]?0:ux),-(same[ea]?0:wz)-(same[eb]?0:uz),same[ea]&&same[eb]?0:1])}}
  const ct=hx(tp[0]),cs=hx(tp[1]),cen=b.v(x+.5,Y,z+.5,0,1,0,ct,tp[2],q),id=out.map(([a,c])=>b.v(a,Y,c,0,1,0,ct,tp[2],q));for(let i=0;i<id.length;i++)b.i.push(cen,id[i],id[(i+1)%id.length]);
  const n=out.length;for(let i=0;i<n;i++){const j=(i+1)%n,A=nn[i],B=nn[j];if(!A[2]&&!B[2])continue;const dx=out[j][0]-out[i][0],dz=out[j][1]-out[i][1],l=Math.hypot(dx,dz)||1,ox=-dz/l,oz=dx/l;/* 바깥쪽 */const on=[0,1,2,3].some(e=>same[e]&&Math.abs(NB[e][0]?out[i][0]-(x+(NB[e][0]>0?1:0)):out[i][1]-(z+(NB[e][1]>0?1:0)))<.001&&Math.abs(NB[e][0]?out[j][0]-(x+(NB[e][0]>0?1:0)):out[j][1]-(z+(NB[e][1]>0?1:0)))<.001);if(on)continue;const sl=t===6?.07:.015,a=b.v(out[i][0],Y,out[i][1],ox*.7,.7,oz*.7,cs,tp[2],q),c=b.v(out[i][0]+ox*sl,y-.02,out[i][1]+oz*sl,ox*.9,.4,oz*.9,cs,t===6?tp[2]:3,.8*q),d=b.v(out[j][0]+ox*sl,y-.02,out[j][1]+oz*sl,ox*.9,.4,oz*.9,cs,t===6?tp[2]:3,.8*q),e=b.v(out[j][0],Y,out[j][1],ox*.7,.7,oz*.7,cs,tp[2],q);b.i.push(a,c,d,a,d,e)}}
/* 개울과 못의 물낯. 낮은 물로는 떨어지는 물줄기 */
function water(w,L,x,z){const y=yOf(L.h(x,z))-.15,E=.38,wy=NB.map(([a,c])=>L.water(x+a,z+c)),bk=NB.map(([a,c],e)=>wy[e]<=-50&&L.top(x+a,z+c)>y),c=[1,1,1],qd=(X0,Z0,X1,Z1)=>{const q=[[X0,Z0],[X0,Z1],[X1,Z1],[X1,Z0]].map(([a,d])=>w.v(a,y,d,0,1,0,c,0));w.i.push(q[0],q[1],q[2],q[0],q[2],q[3])},lv=(a,b)=>L.w(a,b)&&Math.abs(L.water(a,b)-y)<.05;
  qd(x,z,x+1,z+1);if(bk[0])qd(x,z-E,x+1,z);if(bk[2])qd(x,z+1,x+1,z+1+E);for(const[e,X,a]of[[1,x-E,-1],[3,x+1,1]])if(bk[e]){const u=lv(x+a,z-1)?E:0,v=lv(x+a,z+1)?E:0;qd(X,z+u,X+E,z+1-v)}
  for(let e=0;e<4;e++)if(wy[e]>-50&&wy[e]<y-.08){const p=edge(x,z,e,0,0),ax=NB[(e+1)%4][0]||NB[(e+3)%4][0]?.0:0,a=p[0],b=p[1],o=.05,n=[a[2],a[3]],i0=w.v(a[0],y,a[1],n[0]*.5,.8,n[1]*.5,c,.05),i1=w.v(a[0]+n[0]*.16,y-.14,a[1]+n[1]*.16,n[0],.2,n[1],c,1),i2=w.v(a[0]+n[0]*.2,wy[e]-.05,a[1]+n[1]*.2,n[0],0,n[1],c,1),j0=w.v(b[0],y,b[1],n[0]*.5,.8,n[1]*.5,c,.05),j1=w.v(b[0]+n[0]*.16,y-.14,b[1]+n[1]*.16,n[0],.2,n[1],c,1),j2=w.v(b[0]+n[0]*.2,wy[e]-.05,b[1]+n[1]*.2,n[0],0,n[1],c,1);w.i.push(i0,i1,j1,i0,j1,j0,i1,i2,j2,i1,j2,j1)}}
/* 땅 무늬 */
const PAT=`varying float vK;
vec3 vor(vec2 p){vec2 g=floor(p),f=fract(p);float a=9.,b=9.;vec2 id=vec2(0.);for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){vec2 o=vec2(float(i),float(j)),q=g+o;vec2 r=o+.5+.36*sin(vec2(dot(q,vec2(127.1,311.7)),dot(q,vec2(269.5,183.3))))-f;float d=dot(r,r);if(d<a){b=a;a=d;id=q;}else if(d<b)b=d;}return vec3(sqrt(b)-sqrt(a),fract(sin(dot(id,vec2(12.98,78.23)))*4375.85),0.);}`;
const FC=`{vec2 P=vW.xz;vec4 n1=texture2D(uN,P*.021),n2=texture2D(uN,P*.083+.31),n3=texture2D(uN,P*.31);vec3 c=diffuseColor.rgb;float K=floor(vK+.5);
if(K==1.){float a=smoothstep(.40,.62,n1.r*.6+n2.g*.4);c=mix(c*vec3(.84,.945,.86),c*vec3(1.06,1.03,.98),a);float s=smoothstep(.545,.57,n2.r+.25*(n3.a-.5));c=mix(c,c*vec3(1.075,1.05,.92),s*.7);float d=smoothstep(.585,.61,texture2D(uN,P*.15+.7).g+.2*(n3.a-.5));c=mix(c,c*vec3(.90,.955,.90),d*.7);c*=.985+.03*n3.a;}
else if(K==2.){c*=.965+.07*n2.r;float r=sin((P.x+P.y)*3.2+n2.g*9.+n1.r*14.);c*=1.+r*.012;c*=1.-smoothstep(.62,.7,n3.a)*.05;c*=mix(vec3(.80,.74,.66),vec3(1.),smoothstep(.02,.24,vW.y));}
else if(K==3.){float s=texture2D(uN,vec2((P.x+P.y)*.09,vW.y*.42)).b;c*=.90+.18*s;float st=vor(vec2((P.x-P.y)*1.1+P.y*.4,vW.y*1.7)).x;c*=1.-smoothstep(.10,.0,st)*.10;}
else if(K==4.){vec3 v=vor(P*1.75);c*=.90+.20*v.y;c=mix(vec3(.50,.55,.33)*.9,c,smoothstep(.05,.15,v.x));c*=.97+.06*n3.a;}
else if(K==5.){float w=.25,r=floor(P.y/w),o=fract(sin(r*91.7)*43.7)*2.;float g=min(fract(P.y/w),1.-fract(P.y/w))*w,e=fract((P.x+o)/2.),q=min(e,1.-e)*2.;c*=.90+.2*fract(sin(r*17.3+floor((P.x+o)/2.)*7.7)*91.3);c*=1.-(1.-smoothstep(.006,.022,min(g,q)))*.42;c*=.96+.08*texture2D(uN,vec2(P.x*.08,P.y*1.3)).b;}
else if(K==6.){float f=sin(P.y*6.2832*2.+n2.r*1.2);c*=1.+f*.13;c*=.94+.12*n3.a;}
else if(K==7.){vec2 q=P*vec2(2.,4.);q.x+=floor(q.y)*.5;vec2 f=fract(q),i=floor(q);float m=min(min(f.x,1.-f.x)*.5,min(f.y,1.-f.y)*.25);c*=.88+.24*fract(sin(dot(i,vec2(41.3,17.9)))*733.1);c=mix(vec3(.80,.74,.66)*.8,c,smoothstep(.02,.05,m));}
else if(K==8.){vec3 v=vor(P*.72+n2.rg*.5);c*=.91+.13*v.y;c*=1.-(1.-smoothstep(.0,.09,v.x))*.13;c*=.96+.08*n3.a;}
else if(K==9.){c*=.97+.05*n2.r;c=mix(c,c*vec3(.90,.95,1.),smoothstep(.5,.62,n1.g)*.5);}
else if(K==10.){vec2 f=fract(P*2.);float m=min(min(f.x,1.-f.x),min(f.y,1.-f.y));vec2 i=floor(P*2.);c*=.94+.1*mod(i.x+i.y,2.);c=mix(vec3(.82,.88,.88),c,smoothstep(.02,.06,m));}
else if(K==11.){c*=.93+.12*n2.g;c*=1.-smoothstep(.6,.66,n3.a)*.10;}
if(uSnow>.01&&(K==1.||K==11.||K==8.)){float s=smoothstep(.95-uSnow*.75,1.05-uSnow*.75,n1.g*.55+n2.r*.45);c=mix(c,vec3(.93,.965,1.),s*.93);}
c*=1.-uWet*.14*(1.-step(8.5,K)*step(K,9.5));diffuseColor.rgb=c;}`;
let GM;export const groundMat=()=>GM||(GM=mat({vh:'attribute float aK;varying float vK;',vb:'#include <begin_vertex>\nvK=aK;',fh:PAT,fc:FC,wrap:.12}));
/* 바다와 개울 */
const WU={uD:{value:null},uDn:{value:160},uSea:{value:new T.Color('#1f86a3')},uSho:{value:new T.Color('#6fe3d2')},uSkyC:{value:new T.Color('#dff4f4')}};
export const seaU=WU;
const WF=`varying float vK;uniform sampler2D uD;uniform float uDn;uniform vec3 uSea,uSho,uSkyC;`;
const wcol=sea=>`{vec2 P=vW.xz;float t=uT;vec4 a=texture2D(uN,P*.030+vec2(t*.008,t*.005)),b=texture2D(uN,P*.068-vec2(t*.010,-t*.007));float rip=a.b*.5+b.b*.5;
${sea?`float hh=texture2D(uD,P/uDn).r*8.-6.;float inn=step(0.,P.x)*step(0.,P.y)*step(P.x,uDn)*step(P.y,uDn);float dep=mix(2.2,-hh,inn);`:`float dep=.55;`}
float e=1.-exp(-max(dep,0.)*${sea?'1.0':'1.5'});vec3 c=mix(uSho,uSea,clamp(e*1.15-.05,0.,1.));c*=.97+.07*a.r;float lin=smoothstep(.80,.96,rip);c=mix(c,uSkyC,lin*${sea?'.20':'.26'});
${sea?`float w1=dep*2.1-t*.26+a.r*1.1,k=fract(w1),wg=length(vec2(dFdx(w1),dFdy(w1)))/max(1e-4,length(vec2(length(dFdx(P)),length(dFdy(P))))*.75),th=clamp(wg*.10,.012,.13),band=1.-smoothstep(th*.55,th,abs(k-.18));float fo=band*(1.-smoothstep(.12,1.05,dep))*smoothstep(-.02,.12,dep)*smoothstep(.30,.52,b.r+.12);fo=max(fo,1.-smoothstep(.015,.085,dep+a.g*.08-.025+sin(t*.8)*.018));c=mix(c,vec3(1.),clamp(fo,0.,1.)*.86);diffuseColor.a=clamp(.60+e*.54+fo*.4,0.,.985);`
:`if(vK>.5){float f=texture2D(uN,vec2((P.x+P.y)*.55,vW.y*.22+t*.55)).a;c=mix(uSho*1.05,vec3(1.),smoothstep(.40,.62,f));diffuseColor.a=.93;}else{diffuseColor.a=.84;}`}
diffuseColor.rgb=c;}`;
let SM,RM;export const seaMat=()=>SM||(SM=mat({vc:false,transparent:true,depthWrite:false,fh:WF,vh:'varying float vK;',vb:'#include <begin_vertex>\nvK=0.;',fc:wcol(true),wrap:.8,pure:.85,u:WU}));
export const brookMat=()=>RM||(RM=mat({vc:false,transparent:true,depthWrite:false,vh:'attribute float aK;varying float vK;',vb:'#include <begin_vertex>\nvK=aK;',fh:WF,fc:wcol(false),wrap:.8,pure:.85,u:WU,side:T.DoubleSide}));
/* 바다 깊이 그림 */
export function depthTex(L){const n=L.n,d=new Uint8Array(n*n);const t=new T.DataTexture(d,n,n,T.RedFormat);t.minFilter=t.magFilter=T.LinearFilter;t.unpackAlignment=1;const f=()=>{for(let i=0;i<n*n;i++){const h=L.H[i];d[i]=clamp((yOf(h<0?h:Math.max(h,0))-(h===0?.0:0)+6)/8)*255}t.needsUpdate=true};f();WU.uD.value=t;WU.uDn.value=n;return{t,f}}
