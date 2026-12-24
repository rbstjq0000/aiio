// 놀이마다 같이 쓰는 틀
import{G}from'../g.js';import{el,wait}from'../talk.js';import{I}from'../input.js';
export const R=Math.random,rnd=(a,b)=>a+R()*(b-a);
export function open(o={}){const r=el('div','gm keep keepoff '+(o.cls||'')),top=el('div','gt'),ms=el('div','gmsg'),bt=el('div','gb');r.append(top,ms,bt);G.ui.root.append(r);G.ui.root.classList.add('play');const L={down:o.down,move:o.move,up:o.up};let id=null;
  r.addEventListener('pointerdown',e=>{if(e.target.closest('button'))return;e.preventDefault();id=e.pointerId;try{r.setPointerCapture(id)}catch(_){}L.down?.(e.clientX,e.clientY,e)});r.addEventListener('pointermove',e=>{if(id===e.pointerId)L.move?.(e.clientX,e.clientY,e);else L.hover?.(e.clientX,e.clientY)});const u=e=>{if(id!==e.pointerId)return;id=null;L.up?.(e.clientX,e.clientY,e)};r.addEventListener('pointerup',u);r.addEventListener('pointercancel',u);
  const pk=G.key;G.key=e=>{if(e.code==='Space'||e.code==='Enter'){if(L.key){L.key('go');return true}}else if(L.key&&/^Arrow/.test(e.code)){L.key(e.code.slice(5).toLowerCase());return true}return false};const old=G.game;let tm=0;
  const g={r,L,set:q=>Object.assign(L,q),top:h=>{top.innerHTML=h;top.style.display=h?'':'none'},
    msg(s,d=1.4,c=''){ms.className='gmsg on '+c;ms.innerHTML=s;const k=++tm;wait(d).then(()=>{if(k===tm)ms.className='gmsg '+c})},
    btn(s,f,c=''){const b=el('button','btn '+c,s);b.addEventListener('click',e=>{e.stopPropagation();G.snd?.play('tap');f(b)});bt.append(b);return b},
    pick(L2){return new Promise(ok=>{bt.replaceChildren();L2.forEach((s,i)=>g.btn(s,()=>{bt.replaceChildren();ok(i)},i?'w':''));if(window.AUTO)wait(.2).then(()=>{bt.replaceChildren();ok(0)})})},
    close(){r.remove();G.ui.root.classList.remove('play');G.game=old;G.key=pk;G.shot=null;I.act=I.jump=0}};
  g.top('');G.game={own:o.own??1,update:o.update};return g}
/* 놀기 전 설명 한 장. 그림 대신 짧은 글 */
export const how=(g,t,L,go='시작')=>new Promise(ok=>{const h=el('div','how',`<h2>${t}</h2>${L.map(s=>`<p>${s}</p>`).join('')}`);const b=el('button','btn r',go);h.append(b);g.r.append(h);const f=()=>{if(!h.parentNode)return;h.remove();G.snd?.play('done');ok()};b.addEventListener('click',e=>{e.stopPropagation();f()});const k=g.L.key;g.L.key=()=>{g.L.key=k;f()};if(window.AUTO)wait(.2).then(f)});
export const bot=()=>window.AUTO?(window.BOT||'win'):null;
/* 막대 */
export const bar=(v,a,b)=>`<i class="pw"><s style="left:${a*100}%;width:${(b-a)*100}%"></s><u style="left:${v*100}%"></u></i>`;
