// 자주 쓰는 셈과 난수, 소음 함수. 모든 사람의 섬이 똑같아야 하므로 난수는 씨앗에서만 나온다.
export const TAU=Math.PI*2;
export const clamp=(v,a=0,b=1)=>v<a?a:v>b?b:v;
export const lerp=(a,b,t)=>a+(b-a)*t;
export const smooth=(a,b,x)=>{const t=clamp((x-a)/(b-a));return t*t*(3-2*t)};
export const damp=(a,b,k,dt)=>a+(b-a)*(1-Math.exp(-k*dt));
export const angDiff=(a,b)=>{let d=(b-a)%TAU;if(d>Math.PI)d-=TAU;if(d<-Math.PI)d+=TAU;return d};
export function h2(x,y,s=0){let h=Math.imul(x|0,0x27d4eb2d)^Math.imul(y|0,0x165667b1)^Math.imul(s|0,0x9e3779b1);h^=h>>>15;h=Math.imul(h,0x85ebca77);h^=h>>>13;h=Math.imul(h,0xc2b2ae3d);h^=h>>>16;return(h>>>0)/4294967296}
export function rng(seed){let s=seed|0;return()=>{s=s+0x6D2B79F5|0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
export const hstr=s=>{let h=2166136261;for(let i=0;i<s.length;i++){h^=s.charCodeAt(i);h=Math.imul(h,16777619)}return h>>>0};
const GX=new Float64Array(32),GY=new Float64Array(32);
// 32방향. 기기마다 삼각함수 끝자리가 달라도 섬이 어긋나지 않게 여섯 자리에서 자른다
for(let i=0;i<32;i++){GX[i]=Math.round(Math.cos(i*TAU/32)*1e6)/1e6;GY[i]=Math.round(Math.sin(i*TAU/32)*1e6)/1e6}
const gi=(x,y,s)=>{let h=Math.imul(x,0x27d4eb2d)^Math.imul(y,0x165667b1)^Math.imul(s,0x9e3779b1);h^=h>>>15;h=Math.imul(h,0x85ebca77);h^=h>>>13;return(h>>>7)&31};
export function noise(x,y,s=0){ // -1..1
  const xi=Math.floor(x),yi=Math.floor(y),fx=x-xi,fy=y-yi,u=fx*fx*fx*(fx*(fx*6-15)+10),v=fy*fy*fy*(fy*(fy*6-15)+10);
  const a=gi(xi,yi,s),b=gi(xi+1,yi,s),c=gi(xi,yi+1,s),d=gi(xi+1,yi+1,s);
  const n0=GX[a]*fx+GY[a]*fy,n1=GX[b]*(fx-1)+GY[b]*fy,n2=GX[c]*fx+GY[c]*(fy-1),n3=GX[d]*(fx-1)+GY[d]*(fy-1);
  const p=n0+(n1-n0)*u,q=n2+(n3-n2)*u;return(p+(q-p)*v)*1.5}
export function fbm(x,y,o,s=0){let v=0,a=.5,f=1;for(let i=0;i<o;i++){v+=noise(x*f,y*f,s+i*17)*a;a*=.5;f*=2.03}return v}
export function ridge(x,y,o,s=0){let v=0,a=.55,f=1,p=1;for(let i=0;i<o;i++){let n=1-Math.abs(noise(x*f,y*f,s+i*31));n*=n;v+=n*a*p;p=n;a*=.5;f*=2.07}return v}
export const smax=(a,b,k)=>{const h=clamp(.5+.5*(a-b)/k);return b+(a-b)*h+k*h*(1-h)};
export const pick=(r,a)=>a[Math.floor(r()*a.length)];
export const fmt=n=>Math.round(n).toLocaleString('ko-KR');
// 조사 붙이기: J('솜','이','가')
export const J=(w,a,b)=>{const c=String(w).charCodeAt(String(w).length-1);return w+(c>=0xac00&&c<=0xd7a3?((c-0xac00)%28?a:b):/[0-9]$/.test(w)?('013678'.includes(String(w).slice(-1))?a:b):b)};
/* 이어 붙여도 표가 안 나는 소음. p칸마다 되풀이된다 */
export function pnoise(x,y,p,s=0){const w=a=>((a%p)+p)%p,xi=Math.floor(x),yi=Math.floor(y),fx=x-xi,fy=y-yi,u=fx*fx*fx*(fx*(fx*6-15)+10),v=fy*fy*fy*(fy*(fy*6-15)+10),a=gi(w(xi),w(yi),s),b=gi(w(xi+1),w(yi),s),c=gi(w(xi),w(yi+1),s),d=gi(w(xi+1),w(yi+1),s);const n0=GX[a]*fx+GY[a]*fy,n1=GX[b]*(fx-1)+GY[b]*fy,n2=GX[c]*fx+GY[c]*(fy-1),n3=GX[d]*(fx-1)+GY[d]*(fy-1),P=n0+(n1-n0)*u,q=n2+(n3-n2)*u;return(P+(q-P)*v)*1.5}
