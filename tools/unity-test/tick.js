const fs=require('fs');const f=process.argv[2];let s=fs.readFileSync(f,'utf8');const a=s.indexOf('            case 0:'),b=s.indexOf('            case 99:');
s=s.slice(0,a)+fs.readFileSync(process.argv[3],'utf8')+s.slice(b);fs.writeFileSync(f,s);
