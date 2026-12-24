// 3D 라이브러리(three.js r170, MIT). 게임 파일에 같이 넣어 두고, 그게 안 열리면 바깥에서 가져온다
const at=['../lib/three.module.min.js','https://cdn.jsdelivr.net/npm/three@0.170.0/build/three.module.min.js','https://unpkg.com/three@0.170.0/build/three.module.min.js'];
let T;for(const u of at){try{T=await import(u);break}catch(e){}}
if(!T)throw new Error('three');
export default T;
