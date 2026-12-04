const L=[[0,1,2],[3,4,5],[6,7,8],[0,3,6],[1,4,7],[2,5,8],[0,4,8],[2,4,6]];
// K종 중 E종이 장비. 문양 이름은 대칭이므로 당첨 문양 n개가 모두 주머니일 확률로 나눈다.
function odds(K,E){const b=new Uint8Array(9),c=new Uint8Array(K),n=K**8,U=K-E,none=k=>{let p=1;for(let i=0;i<k;i++)p*=Math.max(0,U-i)/(K-i);return p};
 const any=Array(6).fill(0),sym=Array(6).fill(0);let hitAll=0,hitEq=0;const cnt=Array(6);
 for(let x=0;x<n;x++){let y=x;for(let i=1;i<9;i++){b[i]=y%K;y=y/K|0}c.fill(0);let m=0;
  for(let i=0;i<8;i++){const l=L[i];if(b[l[0]]===b[l[1]]&&b[l[1]]===b[l[2]]){c[b[l[0]]]++;m=1}}
  const p=b[3],q=b[4],r=b[5],pair=(p===q)+(q===r)+(p===r)===1;if(!m&&!pair)continue;
  cnt.fill(0);let ds=0;if(m)for(let k=0;k<K;k++)if(c[k]){cnt[Math.min(5,c[k])]++;ds++}
  if(pair){cnt[0]=1;const s=p===q||p===r?p:q;if(!c[s])ds++}
  hitAll++;hitEq+=1-none(ds);for(let i=0;i<6;i++)if(cnt[i]){sym[i]+=cnt[i];any[i]+=1-none(cnt[i])}}
 return{K,E,any:any.map(v=>v/n),sym:sym.map(v=>v/n/K),hitAll:hitAll/n,hitEq:hitEq/n}}
const O={a:odds(8,8),b:odds(9,8),c:odds(10,8)};for(const k in O)console.log(k,JSON.stringify(O[k],(k,v)=>typeof v=="number"&&v<1?+(v*100).toFixed(5):v));
const R=[1,1.25,2,3.2,6,10],P=l=>5*1.15**(l-1),X=[4,6,10,20,50,100];
const cb=r=>{const s=r-1;return Math.round((2*(4+2*s+Math.floor(s*s/4))+s*(s+1)/2)*Math.min(20,6+s*.74)*1.08**Math.max(0,r-10)/3)*30},T=L=>L<10?0:60*Math.ceil((L/10)**3*1.04**(L-10)),base=lv=>{const t=Math.floor((lv-1)/30);return 16*1.7**t*(1+.2/30*((lv-1)%30))};
function run(o,eff,soulR,goldR,seed){const rnd=()=>{seed=seed+0x6D2B79F5|0;let t=Math.imul(seed^seed>>>15,1|seed);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296};
 const E=8,it=Array(E).fill(0),w=it.map((_,i)=>i%3==0?.6:.3),norm=2.4/w.reduce((a,x)=>a+x,0),MUL=[0,1,3,10,30,100];
 let slot=1,gold=0,lv=1,exp=0,end=-1,soul=20,out=[],st=1,spins=0,gs=0;const M=[60,600,6000];
 for(let t=0;t<=6000*60;t+=6){if(end>=0&&t>=end){slot++;end=-1}if(t%60==0){const a=norm*it.reduce((x,v,i)=>x+v*w[i],0)+base(lv),s=1+Math.log(a/4.55/5)/Math.log(1.15);st=Math.max(1,Math.floor(s));if(M.includes(t/60))out.push([s,slot,it.reduce((x,v)=>x+v/P(slot),0)/E,spins/t*60,gs/spins])}
  soul+=3.3*eff;gold+=120*(1+.05*(st-1));
  while(soul>=1){soul--;spins++;let x=rnd(),q=-1,pz=0;for(let i=5;i>=0;i--){if(x<o.any[i]){q=i;break}x-=o.any[i]}let g=0;
   if(q<0&&o.K>8){for(let i=5;i>0;i--){if(x<o.sym[i]){pz=1;soul+=soulR*MUL[i];break}x-=o.sym[i];if(o.K>9){if(x<o.sym[i]){pz=2;g=goldR*MUL[i];break}x-=o.sym[i]}}}
   if(q<0){if(!pz)g=20}else{const p=Math.floor(rnd()*E),v=P(slot)*R[q]*(1+.2*rnd());if(v>it[p]){g=it[p]?20:0;it[p]=v}else g=q?80:50}gs+=g;gold+=g*(1+.05*(slot-1));exp+=(q<0?2:X[q])*1.05**(slot-1)}
  let n;while(exp>=(n=40*1.9**((lv-1)/30))){exp-=n;lv++}if(end<0&&gold>=cb(slot)){gold-=cb(slot);end=t+T(slot)}}return out}
for(const[n,o,e,s,g]of[["지금 8종",O.a,1,0,0],["10종 보상없음",O.c,1,0,0],["10종 잔향30 골드1000",O.c,1,30,1000],["10종 잔향50 골드1000",O.c,1,50,1000],["10종 잔향50 골드2000",O.c,1,50,2000],["10종 50/1000 수집1.5배",O.c,1.5,50,1000],["10종 30/1000 수집2배",O.c,2,30,1000]]){const N=16,a=[];for(let i=1;i<=N;i++)run(o,e,s,g,i*7919).forEach((v,j)=>{a[j]??=[0,0,0,0,0];v.forEach((z,k)=>a[j][k]+=z/N)});console.log(n,a.map((v,i)=>["1h","10h","100h"][i]+` 층${v[0].toFixed(1)} 슬롯${v[1].toFixed(0)} x${v[2].toFixed(1)} 분당${v[3].toFixed(0)}회 골드/회${v[4].toFixed(0)}`).join(" | "))}
