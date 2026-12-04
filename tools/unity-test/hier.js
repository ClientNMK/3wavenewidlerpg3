const fs=require('fs');const t=fs.readFileSync(process.argv[2],'utf8').split(/^--- /m).slice(1);const go={},tr={};
for(const b of t){const id=b.match(/&(\d+)/)[1];if(b.startsWith('!u!1 '))go[id]={n:(b.match(/m_Name: (.*)/)||[])[1],a:(b.match(/m_IsActive: (\d)/)||[])[1]};
if(b.startsWith('!u!224')||b.startsWith('!u!4 ')){const g=(b.match(/m_GameObject: \{fileID: (\d+)/)||[])[1];const v=k=>{const m=b.match(new RegExp(k+': \{x: ([^,]+), y: ([^,}]+)'));return m?(+m[1]).toFixed(1).replace('.0','')+','+(+m[2]).toFixed(1).replace('.0',''):''};
tr[id]={g,f:(b.match(/m_Father: \{fileID: (\d+)/)||[])[1],c:[...((b.match(/m_Children:\n((?:  - .*\n)*)/)||['',''])[1]).matchAll(/fileID: (\d+)/g)].map(m=>m[1]),p:v('m_AnchoredPosition'),s:v('m_SizeDelta'),mn:v('m_AnchorMin'),mx:v('m_AnchorMax'),pv:v('m_Pivot')}}}
const w=(i,d)=>{const x=tr[i];if(!x)return;const g=go[x.g]||{};console.log(' '.repeat(d)+g.n+(g.a==='0'?' [off]':'')+(x.p?` p(${x.p}) s(${x.s}) a(${x.mn}|${x.mx}) v(${x.pv})`:''));x.c.forEach(c=>w(c,d+1))};
for(const i in tr)if(tr[i].f==='0')w(i,0);
