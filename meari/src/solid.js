// 부딪히고 올라설 수 있는 것들. 기둥(r), 상자(hx,hz,돌림), 공(ball)
const C=16,M=new Map(),k=(i,j)=>i*8192+j;export const all=[];
export function solid(o){const R=o.ball||o.r||Math.hypot(o.hx,o.hz);for(let i=Math.floor((o.x-R-1)/C);i<=Math.floor((o.x+R+1)/C);i++)for(let j=Math.floor((o.z-R-1)/C);j<=Math.floor((o.z+R+1)/C);j++){const q=k(i,j);M.has(q)||M.set(q,[]);M.get(q).push(o)}if(o.hx){o.c=Math.cos(o.a||0);o.s=Math.sin(o.a||0)}all.push(o);return o}
export function take(o){for(const L of M.values()){const i=L.indexOf(o);if(i>=0)L.splice(i,1)}const i=all.indexOf(o);if(i>=0)all.splice(i,1)}
export const pole=(x,z,r,y0,y1,o)=>solid({x,z,r,y0,y1,...o});
export const slab=(x,z,hx,hz,a,y0,y1,o)=>solid({x,z,hx,hz,a,y0,y1,...o});
export const orb=(x,y,z,ball)=>solid({x,y,z,ball});
export const near=(x,z)=>M.get(k(Math.floor(x/C),Math.floor(z/C)))||[];
/* 상자 안쪽 좌표. 화면의 돌림(rotation.y=a)과 같은 방향 */
const loc=(o,x,z)=>{const dx=x-o.x,dz=z-o.z;return[dx*o.c-dz*o.s,dx*o.s+dz*o.c]};
/* 발 높이 y에서 딛고 설 수 있는 가장 높은 곳. 없으면 -1e9. hit에 무엇인지 */
export let hit=null;
export function top(x,z,y,step=.55){let b=-1e9;hit=null;for(const o of near(x,z)){let t;if(o.ball){const d=(x-o.x)**2+(z-o.z)**2;if(d>o.ball*o.ball)continue;t=o.y+Math.sqrt(o.ball*o.ball-d)}else if(o.r){if((x-o.x)**2+(z-o.z)**2>o.r*o.r)continue;t=o.y1}else{const[u,v]=loc(o,x,z);if(Math.abs(u)>o.hx||Math.abs(v)>o.hz)continue;t=o.y1+(o.sl?o.sl*v:0)}if(t<=y+step&&t>b){b=t;hit=o}}return b}
/* 옆으로 밀어낸다. out=[x,z,부딪힌 쪽 nx,nz,물건] */
export function push(x,z,y,r,h,out){out[0]=x;out[1]=z;out[2]=out[3]=0;out[4]=null;for(const o of near(x,z)){const lo=y+.5,hi=y+h;if(o.ball){const cy=Math.max(lo,Math.min(hi,o.y)),e=cy-o.y;if(Math.abs(e)>=o.ball)continue;const q=Math.sqrt(o.ball*o.ball-e*e)+r,dx=out[0]-o.x,dz=out[1]-o.z,d=Math.hypot(dx,dz);if(d<q&&d>1e-4){out[0]=o.x+dx/d*q;out[1]=o.z+dz/d*q;out[2]=dx/d;out[3]=dz/d;out[4]=o}continue}
    const y1=o.y1+(o.sl?Math.abs(o.sl)*o.hz:0);if(y1<=lo||o.y0>=hi)continue;if(o.r){const q=o.r+r,dx=out[0]-o.x,dz=out[1]-o.z,d=Math.hypot(dx,dz);if(d<q&&d>1e-4){out[0]=o.x+dx/d*q;out[1]=o.z+dz/d*q;out[2]=dx/d;out[3]=dz/d;out[4]=o}continue}
    if(o.sl)continue;const[u,v]=loc(o,out[0],out[1]),ax=o.hx+r-Math.abs(u),az=o.hz+r-Math.abs(v);if(ax<=0||az<=0)continue;let nu=0,nv=0;if(ax<az)nu=Math.sign(u)||1;else nv=Math.sign(v)||1;const nx=nu*o.c+nv*o.s,nz=-nu*o.s+nv*o.c,d=Math.min(ax,az);out[0]+=nx*d;out[1]+=nz*d;out[2]=nx;out[3]=nz;out[4]=o}return out[4]}
