// 자판, 마우스, 손가락
import{G}from'./g.js';
export const I={mx:0,my:0,tap:null,touch:matchMedia('(pointer:coarse)').matches,used:false,mouse:null,zoom:0,turn:0,act:0,held:false,jump:0,hop:false,item:0,itemUp:0};
const D=new Set(),P=new Map();let stick=null,draw=null;export const onKey=[];
export const typing=()=>{const a=document.activeElement;return a&&(a.tagName==='INPUT'||a.tagName==='TEXTAREA')};
export const down=c=>D.has(c);
/* 긋는 중인지는 짓기나 밭 차림일 때 G.draw 가 받는다: G.draw(때, x, y) */
export function bind(cv){
  addEventListener('keydown',e=>{if(typing()){if(e.code==='Escape')document.activeElement.blur();return}if(e.ctrlKey||e.metaKey||e.altKey)return;if(['Space','ArrowUp','ArrowDown','ArrowLeft','ArrowRight','Tab'].includes(e.code))e.preventDefault();if(e.repeat)return;I.used=true;for(const f of onKey)if(f(e)===true)return;D.add(e.code);if(e.code==='Space'){I.jump=1;I.hop=true}if(e.code==='KeyE'||e.code==='Enter'||e.code==='KeyF'){I.act=1;I.held=true}const n='1234'.indexOf(e.key);if(n>=0&&e.key)I.item=n+1});
  addEventListener('keyup',e=>{D.delete(e.code);if(e.code==='Space')I.hop=false;if(e.code==='KeyE'||e.code==='Enter'||e.code==='KeyF')I.held=false;if('1234'.includes(e.key))I.itemUp=1});addEventListener('blur',()=>{D.clear();P.clear();stick=null;I.held=false;I.hop=false;I.stick?.(null)});
  cv.addEventListener('contextmenu',e=>e.preventDefault());
  const others=()=>[...P.values()].filter(q=>!q.left);
  cv.addEventListener('pointerdown',e=>{I.used=true;if(e.pointerType==='touch')I.touch=true;if(typing())document.activeElement.blur();G.ui?.away?.();const w=innerWidth,h=innerHeight,base=I.base||[76,h-150],on=e.pointerType!=='mouse'&&!stick&&((1)?e.clientX<w*.44&&e.clientY>h*.42:Math.hypot(e.clientX-base[0],e.clientY-base[1])<78);const p={id:e.pointerId,x:e.clientX,y:e.clientY,x0:e.clientX,y0:e.clientY,t:performance.now(),left:on,m:0,b:e.button,mouse:e.pointerType==='mouse'};P.set(e.pointerId,p);
    if(on){stick={id:e.pointerId,x:(1)?e.clientX:base[0],y:(1)?e.clientY:base[1],dx:0,dy:0};I.stick?.(stick)}else if(e.button===0||e.button===-1||!p.mouse){if(others().length>=2){if(draw){G.draw?.('off');draw=null}}else if(G.draw&&G.draw('down',e.clientX,e.clientY)){draw=p}}try{cv.setPointerCapture(e.pointerId)}catch(_){}});
  cv.addEventListener('pointermove',e=>{I.mouse=e.pointerType==='mouse'?[e.clientX,e.clientY]:null;const p=P.get(e.pointerId);if(!p)return;const dx=e.clientX-p.x,dy=e.clientY-p.y;p.x=e.clientX;p.y=e.clientY;p.m+=Math.abs(dx)+Math.abs(dy);
    if(p.left){const L=50;let a=p.x-stick.x,b=p.y-stick.y,l=Math.hypot(a,b);if(l>L*1.7&&(1)){stick.x+=a*(1-L*1.7/l);stick.y+=b*(1-L*1.7/l);a=p.x-stick.x;b=p.y-stick.y;l=Math.hypot(a,b)}const k=Math.min(1,l/L)/(l||1);stick.dx=a*k;stick.dy=b*k;I.stick?.(stick);return}
    const two=others();if(two.length>=2){const o=two.find(q=>q!==p),ax=p.x-o.x,ay=p.y-o.y,bx=ax-dx,by=ay-dy;I.zoom-=(Math.hypot(ax,ay)-Math.hypot(bx,by))*.0032;let t=Math.atan2(ay,ax)-Math.atan2(by,bx);if(t>3)t-=6.2832;if(t<-3)t+=6.2832;I.turn+=t;p.m+=9;o.m+=9;return}
    if(draw===p){G.draw?.('move',p.x,p.y);return}if(p.mouse&&p.b===0)return;if(p.m>10)I.turn-=dx*(p.mouse?.006:.0075)});
  const up=e=>{const p=P.get(e.pointerId);if(!p)return;P.delete(e.pointerId);const quick=p.m<12&&performance.now()-p.t<420;if(p.left){stick=null;I.stick?.(null);if(quick&&(1))I.tap=[p.x,p.y];return}if(draw===p){draw=null;G.draw?.('up',p.x,p.y);return}if((p.mouse?p.b===0&&p.m<14:quick)&&e.type!=='pointercancel')I.tap=[p.x,p.y]};
  cv.addEventListener('pointerup',up);cv.addEventListener('pointercancel',up);cv.addEventListener('wheel',e=>{e.preventDefault();I.zoom+=Math.sign(e.deltaY)*.07},{passive:false})}
export function read(){let x=0,y=0;if(!typing()){if(D.has('KeyW')||D.has('ArrowUp'))y++;if(D.has('KeyS')||D.has('ArrowDown'))y--;if(D.has('KeyD')||D.has('ArrowRight'))x++;if(D.has('KeyA')||D.has('ArrowLeft'))x--}const l=Math.hypot(x,y);if(l>1){x/=l;y/=l}if(stick){x=stick.dx;y=-stick.dy;if(Math.hypot(x,y)<.14)x=y=0}I.mx=x;I.my=y;return I}
export function btn(el,f,g){el.addEventListener('pointerdown',e=>{e.preventDefault();e.stopPropagation();el.classList.add('on');try{el.setPointerCapture(e.pointerId)}catch(_){}f(e)});const u=()=>{el.classList.remove('on');g?.()};el.addEventListener('pointerup',u);el.addEventListener('pointercancel',u);el.addEventListener('contextmenu',e=>e.preventDefault())}
