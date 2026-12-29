// Chạy bản web theo kịch bản rồi chụp: node tools/web_tour.mjs <url> <tên> <rộng> <cao> <hệ số> <tiếng> "bước;bước;…"
// Dùng để soi từng màn khi sửa giao diện; ảnh ra Shots/web/<tên>_*.png
import {spawn} from 'node:child_process'; import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const [,,url,name,W,H,K,lang='en',_m='',court='0',secs='36']=process.argv, port=9300+Math.floor(Math.random()*600), out='Shots/web'; fs.mkdirSync(out,{recursive:true});
const p=spawn('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--remote-debugging-port='+port,'--user-data-dir='+fs.mkdtempSync(path.join(os.tmpdir(),'pk_')),'--no-first-run','--mute-audio','--window-size='+W+','+H,'about:blank'],{stdio:'ignore'});
const sl=ms=>new Promise(r=>setTimeout(r,ms)); let t; for(let i=0;i<60&&!t;i++){await sl(250);try{t=(await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(x=>x.type=='page')}catch{}}
const ws=new WebSocket(t.webSocketDebuggerUrl); await new Promise(r=>ws.onopen=r); let id=0; const wait={},logs=[];
ws.onmessage=m=>{const d=JSON.parse(m.data); if(d.id)wait[d.id](d.result||d.error); else if(d.method=='Runtime.exceptionThrown')logs.push(d.params.exceptionDetails.text); else if(d.method=='Runtime.consoleAPICalled'&&d.params.type=='error')logs.push(String(d.params.args[0]?.value).slice(0,200))};
const c=(method,params={})=>new Promise(r=>{wait[++id]=r;ws.send(JSON.stringify({id,method,params}))}), ev=async e=>(await c('Runtime.evaluate',{expression:e,awaitPromise:true,returnByValue:true})).result?.value;
const shot=async n=>{const r=await c('Page.captureScreenshot',{format:'png'});fs.writeFileSync(`${out}/${name}_${n}.png`,Buffer.from(r.data,'base64'))};
const act=async a=>{await ev(`window.unity.SendMessage('Game','Act',${JSON.stringify(a)})`);await sl(350)};
const tap=async(x,y,ms=160)=>{await c('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x,y}]});await sl(ms);await c('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]})};
await c('Runtime.enable');await c('Page.enable');await c('Emulation.setUserAgentOverride',{userAgent:'Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Mobile Safari/537.36'});
await c('Emulation.setDeviceMetricsOverride',{width:+W,height:+H,deviceScaleFactor:+K,mobile:true});await c('Emulation.setTouchEmulationEnabled',{enabled:true,maxTouchPoints:5});
await c('Page.navigate',{url}); for(let i=0;i<160;i++){await sl(250);if(await ev('!!window.unity'))break} await sl(2500); await ev("document.head.insertAdjacentHTML('beforeend','<style>#x,#h{display:none!important}</style>')");
const w=+W,h=+H,s=Math.min(w/760,h/868),cw=w/s,ch=h/s,wide=w>1.5*h,k=wide?Math.max(1,Math.min(cw/760,ch/500)):1,kp=wide?Math.max(1,Math.min(cw/1440,ch/480)):1,py=wide?-199:-312;
const stars=[7,3,7,7,7,3,7,7,3,7,7,3,1,...Array(7).fill(0)].join(','), pack=process.env.PACK||`1|860|${stars}|3,4,-1|185,140|0.0,0.3,0.6,1.0,1.4,2.1,2.4|0,0,0|0,0,0|0,0,0|0,0,0|42,31,128,96,23,101,2|1,1,0,0,1,0,0,1,0,0,0,0`;
await act('lang:'+lang); await ev(`window.unity.SendMessage('Game','Demo',${JSON.stringify(pack)})`); await sl(600);
// kịch bản: mỗi bước là "tên hành động", "@tên ảnh", "~mili giây", "#nút lần" (chạm nút đánh 0 Mạnh, 1 Nhẹ, 2 Bổng, cách nhau 260ms)
for(const q of process.argv[8].split(';')){ if(q[0]=='@')await shot(q.slice(1)); else if(q[0]=='!'){const [x,y]=q.slice(1).split(' ').map(Number);await tap(x,y,60)} else if(q[0]=='~')await sl(+q.slice(1)); else if(q[0]=='#'){const [b,n]=q.slice(1).split(' ').map(Number); for(let i=0;i<n;i++){const [bx,by]=[[119,169],[220,151],[184,249]][b]; await tap(w-bx*s*k,h-by*s*k,140); await sl(260)}} else await act(q); }
console.log(name,JSON.stringify(logs.slice(0,3)));ws.close();p.kill();
