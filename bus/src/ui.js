// 화면 위에 뜨는 것들: 할 일, 단추, 알림, 깡통
import{G,fire,on}from'./g.js';import{el}from'./talk.js';import{btn,I}from'./input.js';import{clamp}from'./base.js';import{iconOf}from'./icon.js';
export class UI{
  constructor(){const r=this.root=document.getElementById('ui');this.wo=el('div');this.wo.id='wo';this.wo.className='keep';r.append(this.wo);
    const tl=el('div');tl.id='tl';this.pl=el('div','pill','<b class="bn"></b><span></span><i class="sun"><u></u></i>');this.gd=el('div','goal');tl.append(this.pl,this.gd);r.append(tl);
    const tr=el('div');tr.id='tr';this.coin=el('div','pill coin','<em></em><b>0</b>');this.canB=el('button','rb','');this.canB.setAttribute('aria-label','과자 깡통');this.setB=el('button','rb gear','<svg viewBox="0 0 24 24"><path d="M12 8.2a3.8 3.8 0 100 7.6 3.8 3.8 0 000-7.6zm8.6 5.2l1.6 1.3-1.9 3.3-2-.8a7.6 7.6 0 01-1.9 1.1l-.3 2.1h-3.8l-.3-2.1a7.6 7.6 0 01-1.9-1.1l-2 .8-1.9-3.3 1.6-1.3a7.6 7.6 0 010-2.3L2.600 9.800l1.900-3.300 2 .800a7.600 7.600 0 011.900-1.100l.300-2.100h3.800l.300 2.100a7.600 7.600 0 011.900 1.100l2-.800 1.900 3.300-1.600 1.300a7.600 7.600 0 010 2.300z" fill="#8b705a"/></svg>');this.setB.setAttribute('aria-label','설정');tr.append(this.coin,this.canB,this.setB);r.append(tr);
    this.ts=el('div');this.ts.id='ts';this.ts.className='keep';r.append(this.ts);
    const p=this.pad=el('div');p.id='pad';this.it=el('div','items');this.jp=el('button','pb jump','<svg viewBox="0 0 40 40"><path d="M20 8l11 12h-7v11h-8V20H9z" fill="#fff"/></svg>');this.jp.setAttribute('aria-label','뛰기');this.ac=el('button','pb act','<span></span>');p.append(this.it,this.jp,this.ac);r.append(p);
    const st=this.st=el('div');st.id='stick';st.innerHTML='<i></i>';r.append(st);I.stick=s=>{st.classList.toggle('on',!!s);if(s){st.style.left=s.x+'px';st.style.top=s.y+'px';st.style.bottom='auto';st.firstChild.style.transform=`translate(${s.dx*42}px,${s.dy*42}px)`}else{st.style.left=st.style.top=st.style.bottom='';st.firstChild.style.transform=''}};
    btn(this.jp,()=>{I.jump=1;I.hop=true},()=>{I.hop=false});btn(this.ac,()=>{I.act=1;I.held=true},()=>{I.held=false});
    this.mk=el('div','mark');this.wo.append(this.mk);this.gm=el('div','gmark');this.wo.append(this.gm);this.items={}}
  lay(){I.base=[86,innerHeight-96]}
  place(n,t){this.pl.querySelector('.sun').style.display=n==='88'?'':'none';this.pl.querySelector('.bn').textContent=n||'';this.pl.querySelector('.bn').style.display=n?'':'none';this.pl.querySelector('span').textContent=t}
  sun(v){this.pl.querySelector('u').style.left=clamp(v)*100+'%';this.pl.querySelector('.sun').classList.toggle('nt',v>=1)}
  goal(s){if(this.gt===s)return;this.gt=s;this.gd.innerHTML=s?`<p>${s}</p>`:'';this.gd.classList.remove('new');void this.gd.offsetWidth;this.gd.classList.toggle('new',!!s);this.gd.style.display=s?'':'none'}
  money(n,q){this.coin.querySelector('b').textContent=n+'원';if(q){this.coin.classList.remove('hit');void this.coin.offsetWidth;this.coin.classList.add('hit')}}
  toast(s,ic,ms=2600){const t=el('div','t',(ic?`<img class="ico" src="${iconOf(ic)}">`:'')+`<span>${s}</span>`);this.ts.append(t);while(this.ts.children.length>3)this.ts.firstChild.remove();setTimeout(()=>{t.classList.add('o');setTimeout(()=>t.remove(),320)},ms)}
  /* 물건 단추 */
  item(k,label,key,f,g){if(this.items[k])return;const b=el('button','pb it',`<img src="${iconOf(k)}"><small>${label}</small><kbd>${key}</kbd>`);b.setAttribute('aria-label',label);btn(b,f,g);this.it.append(b);this.items[k]=b}
  act(s){const o=this.ac.classList;if(this.al!==s){this.al=s;this.ac.querySelector('span').textContent=s||'';o.toggle('dim',!s)}}
  /* 바로 앞에 있는 것 표시 */
  spot(q){const m=this.mk;if(!q){m.style.display='none';return}const o=G.V.to(q.x,(q.y??0)+(q.h??1.7),q.z);m.style.display='';m.textContent=q.label;m.style.transform=`translate(${o.x.toFixed(1)}px,${o.y.toFixed(1)}px) translate(-50%,-100%)`}
  /* 갈 곳 표시. 화면 밖이면 가장자리에 화살표 */
  aim(g){const m=this.gm;if(!g){m.style.display='none';return}const o=G.V.to(g.x,(g.y??0)+(g.h??2.1),g.z),W=G.V.w,H=G.V.h,pad=46,off=o.x<pad||o.x>W-pad||o.y<pad+40||o.y>H-pad||o.z>1;m.style.display='';if(off){let dx=o.x-W/2,dy=o.y-H/2;if(o.z>1){dx=-dx;dy=-dy}const k=Math.min((W/2-pad)/Math.max(1,Math.abs(dx)),(H/2-pad-30)/Math.max(1,Math.abs(dy)));m.className='gmark edge';m.style.transform=`translate(${(W/2+dx*k).toFixed(1)}px,${(H/2+dy*k).toFixed(1)}px) translate(-50%,-50%) rotate(${Math.atan2(dy,dx).toFixed(2)}rad)`}else{m.className='gmark';m.style.transform=`translate(${o.x.toFixed(1)}px,${o.y.toFixed(1)}px) translate(-50%,-100%)`}}
  away(){}
  /* 종이 한 장 */
  sheet(t,h,o={}){this.close();const s=this.sh=el('div','sheet keep keepoff'+(o.cls?' '+o.cls:''));s.innerHTML=`<div class="pp"><div class="hd"><h2>${t}</h2><button class="x" aria-label="닫기">✕</button></div><div class="bd"></div></div>`;const b=s.querySelector('.bd');typeof h==='string'?b.innerHTML=h:b.append(h);s.querySelector('.x').onclick=()=>this.close();s.addEventListener('pointerdown',e=>{if(e.target===s)this.close()});this.root.append(s);this.shut=o.done;G.snd?.play('open');G.pause=1;return b}
  close(){if(!this.sh)return;this.sh.remove();this.sh=null;G.pause=0;G.snd?.play('close');const f=this.shut;this.shut=null;f?.()}
}
