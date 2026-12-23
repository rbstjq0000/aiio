// 세계 그림: 가운데 큰 항구, 둘레의 마을 섬, 안개 너머 먼바다
import{Mold,ball,box,cyl,cone,tor,sph,lathe,tube,prop,U}from'/src/gfx.js';import{noise,rng,clamp,lerp,smooth,TAU,pick}from'/src/base.js';import T from'/src/three.js';
const N=(x,z,s)=>noise(x,z,s),R=rng(12);
// 이름, x, z, 크기, 종류
const IS=[['항구',0,3,15.5,'port'],['논',-29,12,9.6,'rice'],['꽃',29.5,13,9.6,'flower'],['눈',-27,-15.5,9.2,'snow'],['숲',27.5,-14,9.4,'wood'],['새',-9.5,33,6,'new'],['먼1',-24,-46,8,'fire'],['먼2',6,-41,7.6,'ruin'],['먼3',38,-44,7.4,'cryst']];
const dI=(i,x,z)=>{const[,X,Z,r]=IS[i],a=Math.atan2(z-Z,x-X),q=Math.hypot(x-X,(z-Z)*1.08);let d=r+Math.sin(a*3+i*2.1)*r*.055+Math.sin(a*5+i)*r*.03+N(x*.2+i*9,z*.2,3)*1.5-q;if(i===0){const b=5.2-Math.hypot((x-1)*.72,z-20.6);d=-Math.log(Math.exp(-d*.7)+Math.exp(b*.7))/.7}return d};
const near=(x,z,X,Z,a,b)=>1-smooth(a,b,Math.hypot(x-X,z-Z)),G=(x,z,X,Z,q,h)=>h*Math.exp(-((x-X)**2+(z-Z)**2)/(q*q));
const TB=(x,z)=>1.3+(-(z-12))*.30+(x+29)*-.10+N(x*.12,z*.12,40)*1.2;
const hi=(i,x,z,d)=>{if(d<0)return Math.max(-1.6,.25+d*.85);let h=.28+1.0*smooth(0,2.6,d);const e=smooth(.4,4,d),[,X,Z,r,k]=IS[i];
 if(k==='port')h+=e*(G(x,z,X-1,Z-9.5,7,2.3)+G(x,z,X+9,Z-5,5,1.2));
 if(k==='rice'){const b=TB(x,z),f=b-Math.floor(b);h=lerp(h,Math.max(.9,Math.floor(b)+smooth(.86,1,f)),e*near(x,z,X-1.5,Z-2,5.2,8))}
 if(k==='flower')h+=e*G(x,z,X+1,Z-3,5.5,1.9);
 if(k==='snow')h+=e*(G(x,z,X-1.5,Z-3.6,3.4,8.5)+G(x,z,X+3.2,Z-4,2.6,5)+Math.abs(N(x*.5,z*.5,7))*1.6*near(x,z,X,Z-4,2,6));
 if(k==='wood')h+=e*G(x,z,X,Z-2.5,6,1.6);
 if(k==='fire'){const q=Math.hypot(x-X,z-Z);h+=e*(9.5*Math.exp(-q*q/19)-6*Math.exp(-q*q/2.6))}
 if(k==='ruin')h+=e*(G(x,z,X-2,Z-2,4,2)+1.2*near(x,z,X+2.5,Z+1,2.4,2.9));
 if(k==='cryst')h+=e*(G(x,z,X+1,Z-2,4.2,3.4));return h};
const HD=(x,z)=>{let b=0,v=-1e9;for(let i=0;i<IS.length;i++){const d=dI(i,x,z);if(d>v){v=d;b=i}}return[b,v]},HH=(x,z)=>{const[i,d]=HD(x,z);return hi(i,x,z,d)};
const C=new T.Color(),HX=new Map(),X_=h=>{if(!HX.has(h)){C.set(h);HX.set(h,[C.r,C.g,C.b])}return HX.get(h)},mx=(a,b,t)=>[lerp(a[0],b[0],t),lerp(a[1],b[1],t),lerp(a[2],b[2],t)];
const FAR=z=>smooth(-28,-52,z);
const colI=(i,x,z,h,d)=>{const[,X,Z,,k]=IS[i],n=clamp(.5+N(x*.45,z*.45,i+2));let c;
 if(k==='port')c=mx(X_('#e9d6a8'),X_('#a9cf72'),smooth(.52,.8,n)*.9);
 else if(k==='rice'){const b=TB(x,z),f=b-Math.floor(b),q=Math.floor(b),v=x*.34+q*.41;c=near(x,z,X-1.5,Z-2,5.6,7.2)>.4?(f>.82||f<.07||v-Math.floor(v)<.06?X_('#5f9a40'):((Math.floor(v)+q)&1?X_('#93e2e4'):X_('#c4e872'))):mx(X_('#8fcb5c'),X_('#b9de7c'),n)}
 else if(k==='flower'){const v=(x*.75+z*.66)/1.15+N(x*.25,z*.25,8)*.4,q=((Math.floor(v)%4)+4)%4,f=v-Math.floor(v);c=near(x,z,X+1.4,Z-2,5.4,7)>.4?(f<.2?X_('#6fb64a'):X_(['#ffd23e','#ff86b0','#fff4dc','#b289f2'][q])):mx(X_('#93cf62'),X_('#c6e080'),n)}
 else if(k==='snow')c=h>2.6&&h<4.4+N(x,z,5)?mx(X_('#8d95a6'),X_('#f2f7fc'),smooth(2.6,4.2,h+N(x*.8,z*.8,6)*.8)):mx(X_('#e6eef6'),X_('#ffffff'),n);
 else if(k==='wood')c=mx(X_('#4c9a48'),X_('#7cbc56'),n);
 else if(k==='new')c=mx(X_('#8fd062'),X_('#b6de78'),n);
 else if(k==='fire')c=h>6.2?mx(X_('#ff7a3a'),X_('#8a4a4c'),smooth(6.2,8,h)):mx(X_('#6f6470'),X_('#8d7a78'),n);
 else if(k==='ruin')c=mx(X_('#b9c98c'),X_('#d9d2a4'),n);else c=mx(X_('#8a86c8'),X_('#b2a6e0'),n);
 c=mx(X_('#f8e7ba'),c,smooth(.45,1.7,d+N(x*.6,z*.6,2)*.5));return mx(c,X_('#a9d3dc'),FAR(z)*.62)};
export default({s,sun,look,at,pt})=>{
 // 땅
 const m=new Mold();for(let i=0;i<IS.length;i++){const[,X,Z,r]=IS[i],n=i?120:180,q=r*1.42,g=new T.BufferGeometry(),p=[],col=[],ix=[],hh=[];for(let b=0;b<=n;b++)for(let a=0;a<=n;a++){const x=X+lerp(-q,q,a/n),z=Z+lerp(-q,q,b/n),d=dI(i,x,z),h=hi(i,x,z,d);hh.push(h);p.push(x,h,z);const c=colI(i,x,z,h,d);col.push(c[0],c[1],c[2],IS[i][4]==='fire'&&h>5.4&&Math.hypot(x-X,z-Z)<1.7?1:0)}for(let b=0;b<n;b++)for(let a=0;a<n;a++){const k=b*(n+1)+a,e=k+n+1;if(Math.max(hh[k],hh[k+1],hh[e],hh[e+1])<-.02)continue;ix.push(k,e,k+1,k+1,e,e+1)}g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('color',new T.Float32BufferAttribute(col,4));g.setAttribute('aW',new T.Float32BufferAttribute(new Float32Array(p.length/3),1));g.setIndex(new T.Uint32BufferAttribute(ix,1));g.computeVertexNormals();s.add(prop({build:()=>g}))}
 // 바다
 {const n=1500,S=66,cv=document.createElement('canvas');cv.width=cv.height=n;const q=cv.getContext('2d'),im=q.createImageData(n,n);for(let j=0;j<n;j++)for(let i=0;i<n;i++){const x=(i/n*2-1)*S,z=(j/n*2-1)*S-6;let d=-1e9;for(let e=0;e<IS.length;e++){const[,X,Z,r]=IS[e];if(Math.abs(x-X)>r+11||Math.abs(z-Z)>r+11)continue;d=Math.max(d,dI(e,x,z))}const k=(j*n+i)*4;if(d<-10.5)continue;d+=N(x*.35,z*.35,31)*.5;const a=clamp(1+d/9),sh=smooth(-6.5,-.2,d);let r=lerp(60,150,sh),g=lerp(168,228,sh),b=lerp(182,214,sh),A=a*a*.95;const f=Math.max((1-smooth(.12,.36,Math.abs(d+.7)))*.95,(1-smooth(.08,.28,Math.abs(d+2.2+N(x*.2,z*.2,8))))*.5*(N(x*.3,z*.3,17)>-.1?1:0));r=lerp(r,255,f);g=lerp(g,255,f);b=lerp(b,252,f);A=Math.max(A,f*.9);im.data[k]=r;im.data[k+1]=g;im.data[k+2]=b;im.data[k+3]=A*255}q.putImageData(im,0,0);const t=new T.CanvasTexture(cv);t.colorSpace=T.SRGBColorSpace;t.anisotropy=8;const e=new T.Mesh(new T.PlaneGeometry(S*2,S*2).rotateX(-Math.PI/2),new T.MeshBasicMaterial({map:t,transparent:true,toneMapped:false,depthWrite:false}));e.position.set(0,.02,-6);s.add(e)}
 const B=(x,y,z,w,h,d,c,c2,o={})=>m.add(box(o.b||0),{p:[x,y,z],s:[w,h,d],r:o.r||[0,0,0],c,c2:c2||c,g:o.g||0}),Y=(x,y,z,r,h,c,c2,o={})=>m.add(cyl(o.a??1,1,o.n||10),{p:[x,y,z],s:[r,h,r],r:o.r||[0,0,0],c,c2:c2||c,g:o.g||0}),S=(x,y,z,r,c,c2,o={})=>m.add(ball(o.d??1),{p:[x,y,z],s:r,c,c2:c2||c,g:o.g||0});
 const prism=(()=>{const g=new T.BufferGeometry(),a=[-.5,0,.5],b=[.5,0,.5],c=[.5,0,-.5],d=[-.5,0,-.5],e=[-.5,1,0],f=[.5,1,0];g.setAttribute('position',new T.Float32BufferAttribute([a,b,f,a,f,e,c,d,e,c,e,f,b,c,f,d,a,e].flat(),3));g.computeVertexNormals();return g})();
 const used=[],ok=(x,z,g)=>{if(used.some(o=>Math.hypot(o[0]-x,o[1]-z)<g+o[2]))return false;used.push([x,z,g]);return true},keep=(x,z,g)=>used.push([x,z,g]);
 const RF=[['#d9603f','#f08a5c'],['#e58a4a','#f6b06c'],['#3f7fb0','#6aa9d4'],['#4d9a86','#7cc4aa'],['#c94a4a','#e87a6a'],['#d9a23c','#f2c766']],WL=['#fff3dc','#ffe6c4','#f8d8c4','#e4eee2','#fff8ea'];
 const hut=(x,z,w,d,h,ry,wall,rf,o={})=>{const y=(o.y??HH(x,z))-.12,q=(a,b,e)=>[x+a*Math.cos(ry)+e*Math.sin(ry),y+b,z-a*Math.sin(ry)+e*Math.cos(ry)];m.add(box(),{p:q(0,h/2,0),r:[0,ry,0],s:[w,h,d],c:wall,c2:'#fffaf0'});m.add(prism,{p:q(0,h-.02,0),r:[0,ry,0],s:[w*1.22,o.rh??w*.42,d*1.26],c:rf[0],c2:rf[1]});for(const u of w>1.4?[-.25,.25]:[0])m.add(box(),{p:q(u*w,h*.55,d/2+.01),r:[0,ry,0],s:[w*.2,h*.34,.05],c:'#ffe07a',g:.9})};
 const tree=(x,z,q,k,y=HH(x,z))=>{if(k===1){Y(x,y+.3*q,z,.13*q,.7*q,'#7a5238');for(let i=0;i<3;i++)m.add(cone(7),{p:[x,y+(.9+i*.5)*q,z],s:[(.68-i*.16)*q,.9*q,(.68-i*.16)*q],c:'#2f7a52',c2:'#5fae6c'})}else if(k===3){Y(x,y+.3*q,z,.13*q,.7*q,'#7a5238');for(let i=0;i<3;i++)m.add(cone(7),{p:[x,y+(.9+i*.5)*q,z],s:[(.68-i*.16)*q,.9*q,(.68-i*.16)*q],c:'#4d8f80',c2:'#ffffff'})}else{Y(x,y+.35*q,z,.13*q,.8*q,'#7a5238');const g=pick(R,[['#4c9a4c','#8ccc62'],['#5aa850','#a4d86a'],['#3f8f52','#74bc62']]);S(x,y+1.0*q,z,[.7*q,.66*q,.7*q],g[0],g[1]);S(x+.28*q,y+1.35*q,z+.1*q,.44*q,g[0],g[1])}};
 const grove=(i,n,k,q,rr=1)=>{const[,X,Z,r]=IS[i];let c=0;for(let t=0;t<n*14&&c<n;t++){const a=R()*TAU,e=Math.sqrt(R())*r*rr,x=X+Math.cos(a)*e,z=Z+Math.sin(a)*e;if(dI(i,x,z)<1.1||HH(x,z)>4.4||!ok(x,z,.36*q))continue;tree(x,z,q*(.8+R()*.45),k);c++}};
 const homes=(i,n,rr,wmin,rfs,wl=WL)=>{const[,X,Z,r]=IS[i];let c=0;for(let t=0;t<n*60&&c<n;t++){const a=R()*TAU,e=Math.sqrt(R())*r*rr,x=X+Math.cos(a)*e,z=Z+Math.sin(a)*e*.95;if(dI(i,x,z)<1.4||HH(x,z)>3.7)continue;const w=wmin+R()*.5;if(!ok(x,z,w*.62))continue;hut(x,z,w,w*.9,R()<.3?1.75:1.15,(R()-.5)*.5,pick(R,wl),pick(R,rfs));c++}};
 const boat=(x,z,a,cc,q=1)=>{m.add(lathe([[0,-.35],[.55,-.2],[.8,.25],[.72,.25],[.5,-.05],[0,-.1]],12),{p:[x,.35*q,z],r:[0,a,0],s:[.8*q,q,1.7*q],c:cc,c2:'#fff'});Y(x,.35+1.7*q,z,.06*q,3*q,'#8a6242',0,{n:5});const sx=Math.cos(a)*.0,g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute([0,.6,.1, 0,3.1,.05, 0,.6,1.5, 0,.75,-.1, 0,2.7,-.05, 0,.75,-1.1],3));g.setAttribute('normal',new T.Float32BufferAttribute([1,0,0,1,0,0,1,0,0,1,0,0,1,0,0,1,0,0],3));m.add(g,{p:[x,.35*q,z],r:[0,a,0],s:q*1.05,c:'#fffaf0',g:.18})};
 const cloud=(x,y,z,q)=>{for(let i=0;i<5;i++)S(x+(i-2)*q*.78,y+(i&1?.34:.1)*q,z+Math.cos(i*3)*.14*q,[q*(1.02-Math.abs(i-2)*.2),q*.62*(1-Math.abs(i-2)*.2),q*.66],'#ffffff',0,{g:.22,d:3});S(x,y-.12*q,z,[q*2.1,q*.32,q*.6],'#ffffff',0,{g:.22,d:3})};
 // ── 큰 항구
 {const X=0,Z=3,yy=(x,z)=>HH(x,z);keep(1,8.8,2.6);keep(-8.6,1.5,2.3);keep(9.8,-1.4,3.6);keep(-3,-3.5,2.1);
  hut(1,8.4,3.6,2.4,1.9,0,'#ffeccb',['#c94a4a','#ec7c66'],{rh:1.1});{const y=yy(1,8.4);B(1,y+2.9,8.3,1.35,4.6,1.35,'#ffe3b8','#fff4dc');m.add(cone(4),{p:[1,y+6.1,8.3],r:[0,Math.PI/4,0],s:[1.25,1.9,1.25],c:'#c94a4a',c2:'#f08a6c'});Y(1,y+4.3,9.0,.48,.1,'#fffdf4',0,{r:[Math.PI/2,0,0],n:16,g:.8})}
  // 놀이 바퀴
  {const x=9.8,z=-1.4,y=yy(x,z)+3.7,q=3.3;for(const e of[-.35,.35]){m.add(tor(.03,5,40),{p:[x,y,z+e],s:q,c:'#ffffff',g:.2});}for(let i=0;i<12;i++){const a=i/12*TAU;Y(x+Math.cos(a)*q/2,y+Math.sin(a)*q/2,z,.05,q,'#fff',0,{r:[0,0,a-Math.PI/2],n:4,g:.2});B(x+Math.cos(a)*q,y+Math.sin(a)*q-.25,z,.72,.66,.8,['#ff6f7f','#58b8f0','#ffcf3f','#6fd07a'][i%4],0,{b:.1})}for(const e of[-1,1])for(const f of[-.8,.8])Y(x+e*1.1,y-1.9,z+f,.11,4.1,'#ef5f4c',0,{r:[-f*.12,0,e*.3],n:5})}
  // 공연장
  {const x=-3,z=-3.5,y=yy(x,z);Y(x,y+.12,z,1.9,.3,'#f0d9b0','#fff0d0',{n:18});m.add(sph(14,8,0,Math.PI/2),{p:[x,y+.2,z-.5],s:[1.6,1.7,1.1],c:'#3f9fb4',c2:'#8fd6dc'})}
  // 목욕탕 굴뚝
  {const x=-8.6,z=1.5,y=yy(x,z);hut(x,z,3.2,2.6,1.7,.2,'#fff8ec',['#3b86b8','#6fb8dc'],{rh:1.2});for(let i=0;i<6;i++)Y(x-1.2,y+.5+i*.85,z-1.2,.36,.86,i&1?'#d8563f':'#fff4e4');for(let i=0;i<7;i++)S(x-1.2+i*.36,y+5.8+i*.5,z-1.2,.34+i*.11,'#fff',0,{g:.35})}
  let c=0;for(let t=0;t<9000&&c<92;t++){const a=R()*TAU,e=Math.sqrt(R())*13.6,x=X+Math.cos(a)*e,z=Z+Math.sin(a)*e;if(dI(0,x,z)<1.5)continue;const w=1.25+R()*.6;if(!ok(x,z,w*.6))continue;hut(x,z,w,w*.9,R()<.36?1.9:1.2,Math.atan2(1-x,26-z)*.7+(R()-.5)*.25,pick(R,WL),pick(R,RF));c++}
  for(let i=0;i<9;i++){const a=(i-4)*.17,x=1+Math.sin(a)*8.9,z=20.6-Math.cos(a)*6.9;if(dI(0,x,z)<.3)continue;const y=yy(x,z),cc=[['#ef5f4c','#fff'],['#36a0b4','#fff'],['#f2b63a','#fff']][i%3];for(let j=0;j<4;j++)B(x-.54+j*.36,y+1.05,z,.36,.08,1.1,cc[j&1],0,{r:[.28,0,0]});B(x,y+.35,z,1.3,.5,.7,'#b9835a')}
  for(const[a,l]of[[-3.2,6],[1,8.5],[5.2,6]])for(let i=0;i<l*2;i++)B(a,.42,14.6+i*.5,1.25,.12,.42,i&1?'#b98a5c':'#cc9d6a');
  grove(0,16,0,.95,1)}
 // ── 논 마을
 {const[,X,Z]=IS[1];keep(X+4.6,Z+3.4,1.8);keep(X-1.5,Z-2,4.6);hut(X+4.6,Z+3.4,2.6,2,1.5,-.1,'#fff8ec',['#3b86b8','#6fb8dc']);{const x=X+3.6,z=Z+2.4,y=HH(x,z);for(let i=0;i<5;i++)Y(x,y+.5+i*.8,z,.3,.8,i&1?'#d8563f':'#fff4e4');for(let i=0;i<6;i++)S(x+i*.3,y+4.8+i*.42,z,.28+i*.09,'#fff',0,{g:.35})}homes(1,7,.86,1.25,[RF[1],RF[5],RF[0]]);grove(1,14,0,.9,1)}
 // ── 꽃 마을: 온실과 풍차
 {const[,X,Z]=IS[2];keep(X+1.4,Z-2,4.4);keep(X-4.6,Z+3.2,1.6);{const x=X+2.4,z=Z-3.2,y=HH(x,z);Y(x,y+1.7,z,1.15,3.6,'#fff4e0','#ffffff',{a:.68,n:12});m.add(cone(12),{p:[x,y+4,z],s:[1.05,1.2,1.05],c:'#e0607c',c2:'#ff9ab0'});for(let i=0;i<4;i++){const a=i/4*TAU+.5;B(x+Math.cos(a)*1.35,y+3.3+Math.sin(a)*1.35,z+1.05,2.7,.55,.08,'#ffffff','#ffffff',{r:[0,0,a],g:.2})}}{const x=X-4.6,z=Z+3.2,y=HH(x,z);Y(x,y+.2,z,1.05,3,'#bfeef0','#f4ffff',{r:[0,0,Math.PI/2],n:14,g:.25})}homes(2,7,.86,1.25,[RF[4],RF[5],RF[3]]);grove(2,12,0,.85,1)}
 // ── 눈 마을
 {const[,X,Z]=IS[3];homes(3,7,.88,1.25,[['#eef4fb','#ffffff'],['#dfe9f4','#ffffff']],['#b98256','#c9945f','#a87049']);grove(3,26,3,1.0,1)}
 // ── 숲 마을: 큰 나무와 나무 위 집
 {const[,X,Z]=IS[4],x=X,z=Z-2,y=HH(x,z);keep(x,z,2.4);Y(x,y+2.6,z,1.15,5.6,'#7a4f36','#a87850',{a:.55,n:10});for(const[a,b,e,q]of[[0,7,0,3],[2.5,5.9,.4,2.1],[-2.6,6.1,.2,2.2],[.3,5.8,2.1,2],[-.3,6.2,-2,2.2]])S(x+a,y+b,z+e,[q,q*.76,q],'#3c8b48','#93d06a',{d:2});hut(x+1.9,z+1.7,1.3,1.1,1,.4,'#ffe6c4',RF[0],{y:y+3.4});Y(x+1.9,y+3.35,z+1.7,1.05,.14,'#a87850',0,{n:10});hut(x-2,z+1.6,1.2,1.1,1,-.4,'#fff3dc',RF[3],{y:y+2.5});Y(x-2,y+2.45,z+1.6,1,.14,'#a87850',0,{n:10});homes(4,5,.86,1.25,[RF[3],RF[1],RF[0]]);grove(4,30,()=>0,1,1)}
 // ── 오늘 시작한 마을
 {const[,X,Z]=IS[5];for(const[a,b,c]of[[-1.9,-.6,'#ff9a4a'],[1.2,-1.6,'#4fb0c8']]){const y=HH(X+a,Z+b);m.add(prism,{p:[X+a,y-.05,Z+b],r:[0,.3,0],s:[1.7,1.35,1.9],c,c2:'#fff0d0'});keep(X+a,Z+b,1.2)}const x=X+.1,z=Z+1.5,y=HH(x,z);S(x,y+.25,z,.3,'#ffb23a',0,{g:1.6});for(let i=0;i<5;i++)Y(x+Math.cos(i*1.26)*.4,y+.1,z+Math.sin(i*1.26)*.4,.1,.4,'#8a5f3c',0,{n:5});keep(x,z,.8);for(let i=0;i<3;i++)B(X+2.9,HH(X+2.9,Z+.6+i*.7)+.08,Z+.6+i*.7,1.7,.2,.45,'#8a5f3c','#7fc24e');keep(X+2.9,Z+1.3,1.4);grove(5,9,0,.9,.95)}
 // ── 먼바다
 {const[,X,Z]=IS[6];for(let i=0;i<6;i++)S(X+i*.55,9+i*.95,Z-.4,.55+i*.22,i<1?'#ffd0a0':'#e9e4ea',0,{g:.3})}
 {const[,X,Z]=IS[7];for(let i=0;i<4;i++){const a=X-3+i*2.1,h=[3.4,2.2,3.8,1.6][i],y=HH(a,Z-.5);Y(a,y+h/2,Z-.5,.36,h,'#cfc9b4','#efe9d4',{n:9});if(i<2)B(a+1.05,y+(i?2.4:3.5),Z-.5,2.6,.34,.7,'#dcd6c0')}const y=HH(X+2.6,Z+1.6);m.add(tor(.12,6,26,Math.PI*1.25),{p:[X+2.6,y+1.1,Z+1.4],r:[0,.3,.3],s:1.7,c:'#d8c79c'})}
 {const[,X,Z]=IS[8];for(let i=0;i<9;i++){const a=i*2.4,q=.9*Math.sqrt(i+.3),x=X+Math.cos(a)*q,z=Z+Math.sin(a)*q,h=1.6+R()*2.6;m.add(cone(5),{p:[x,HH(x,z)+h/2,z],r:[(R()-.5)*.5,R()*3,(R()-.5)*.5],s:[.5,h,.5],c:'#7fb6f2',c2:'#e6d6ff',g:.45})}}
 for(const[x,z,q]of[[-37,-37,2.8],[-13,-37.5,2.6],[-5,-46,3],[19,-37.5,2.7],[27,-49,2.8],[49,-36,2.8],[-46,-47,3],[16,-52,2.4],[-32,-54,2.6]])cloud(x,3.2,z,q);
 // 뱃길과 배
 const route=(a,b,bend)=>{const n=Math.round(Math.hypot(a[0]-b[0],a[1]-b[1])/1.25);for(let i=1;i<n;i++){const t=i/n,x=lerp(a[0],b[0],t)+Math.sin(t*Math.PI)*bend[0],z=lerp(a[1],b[1],t)+Math.sin(t*Math.PI)*bend[1];if(HD(x,z)[1]>-1.2)continue;Y(x,.1,z,.2,.06,'#ffffff',0,{n:8,g:.5})}};
 route([-14,6],[-22,11],[0,2]);route([14.5,6],[22,12],[0,2]);route([-12,-7],[-20,-13],[-1,2]);route([12,-7],[20,-12],[1,2]);route([-4,20],[-8,28],[-2,0]);route([-3,-13],[-20,-39],[-3,0]);route([1,-13],[5,-34],[2,0]);route([4,-13],[32,-38],[-6,-3]);
 boat(-18.2,10.8,1.9,'#e2674f',1.15);boat(18.6,11,-1.8,'#f0b43e',1.15);boat(-6.6,24,.4,'#3f8f93',1.05);boat(4.5,24.5,2.2,'#e2674f',1);boat(3.9,-24,.1,'#e2674f',1.35);boat(-12,-27.5,.5,'#5c86c0',1.2);boat(17.8,-26,-.8,'#f0b43e',1.2);boat(17,30,1.2,'#5c86c0',.95);
 // 먼 것은 안개빛으로
 for(let i=0;i<m.k;i++){const f=FAR(m.p[i*3+2])*.5;if(f<=0)continue;const q=X_('#cfe6ea');for(let j=0;j<3;j++)m.c[i*4+j]=lerp(m.c[i*4+j],q[j],f)}
 s.add(prop(m));sun('#fff1d6',2.9,-60,80,46,70);s.add(new T.HemisphereLight('#e6f4ff','#cbb592',1.75));look(0,0,-3.2,203,.86,0,24);
 pt.항구=at(0,1,20);pt.논=at(-29,1,22.5);pt.꽃=at(29.5,1,23.5);pt.눈=at(-27,1,-5);pt.숲=at(27.5,1,-3.4);pt.새=at(-9.5,1,40);pt.먼=at(6,0,-32.5);pt.먼위=at(4,7,-46)};
