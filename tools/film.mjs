// Quay video từ bản web thật, có tiếng: node tools/film.mjs <url> <thư mục ra> <rộng> <cao> <hệ số> "bước;bước;…"
// Bước: "[tên" bắt đầu quay, "]" dừng và lưu tên.webm; "*sân,giờ,trời,kỹ năng,nút" dựng cảnh (Game.Film); "~mili giây"; "!x y" chạm; "@tên" chụp ảnh; "?0 Smash" đợi người 0 đập bóng; "^ngày"; còn lại là tên hành động.
import {spawn} from 'node:child_process'; import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const [,,url,out,W,H,K,steps]=process.argv, port=9300+Math.floor(Math.random()*600); fs.mkdirSync(out,{recursive:true}); const dir=fs.mkdtempSync(path.join(os.tmpdir(),'pk_'));
const p=spawn('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--remote-debugging-port='+port,'--user-data-dir='+dir,'--no-first-run','--mute-audio','--autoplay-policy=no-user-gesture-required','--window-size='+W+','+H,'about:blank'],{stdio:'ignore'});
const sl=ms=>new Promise(r=>setTimeout(r,ms)); let t; for(let i=0;i<60&&!t;i++){await sl(250);try{t=(await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(x=>x.type=='page')}catch{}}
const ws=new WebSocket(t.webSocketDebuggerUrl); await new Promise(r=>ws.onopen=r); let id=0,t0=0,marks=[],hits=[]; const wait={},logs=[];
ws.onmessage=m=>{const d=JSON.parse(m.data); if(d.id)wait[d.id](d.result||d.error); else if(d.method=='Runtime.exceptionThrown')logs.push(d.params.exceptionDetails.text); else if(d.method=='Runtime.consoleAPICalled'&&String(d.params.args[0]?.value).startsWith('[FILM]')){hits.push(d.params.args[0].value.slice(7).split('\n')[0]);if(t0)marks.push(((Date.now()-t0)/1000).toFixed(1)+d.params.args[0].value.slice(6).split('\n')[0])} else if(d.method=='Runtime.consoleAPICalled'&&d.params.type=='error')logs.push(String(d.params.args[0]?.value).slice(0,300))};
const c=(method,params={})=>new Promise(r=>{wait[++id]=r;ws.send(JSON.stringify({id,method,params}))}), ev=async e=>{const r=await c('Runtime.evaluate',{expression:e,awaitPromise:true,returnByValue:true}); if(r.exceptionDetails)logs.push(r.exceptionDetails.exception?.description); return r.result?.value};
const send=(f,v)=>ev(`window.unity.SendMessage('Game',${JSON.stringify(f)},${JSON.stringify(v)})`);
await c('Runtime.enable');await c('Page.enable');
await c('Page.addScriptToEvaluateOnNewDocument',{source:`{const o=AudioNode.prototype.connect;AudioNode.prototype.connect=function(d,...a){if(d===this.context.destination&&this.context.createMediaStreamDestination){const x=this.context;if(!x.__tap){x.__tap=x.createMediaStreamDestination();window.__snd=x.__tap.stream}o.call(this,x.__tap)}return o.call(this,d,...a)}}`});
await c('Emulation.setUserAgentOverride',{userAgent:'Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Mobile Safari/537.36'});
await c('Emulation.setDeviceMetricsOverride',{width:+W,height:+H,deviceScaleFactor:+K,mobile:true});await c('Emulation.setTouchEmulationEnabled',{enabled:true,maxTouchPoints:5});
await c('Page.navigate',{url}); for(let i=0;i<160;i++){await sl(250);if(await ev('!!window.unity'))break} await sl(2500); await ev("document.head.insertAdjacentHTML('beforeend','<style>#x,#h{display:none!important}</style>')");
await c('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x:3,y:3}]});await c('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]});
await send('Act','lang:'+(process.env.L||'en')); if(process.env.PACK)await send('Demo',process.env.PACK); await sl(600); let cur='';
for(const q of steps.split(';')){
  if(q[0]=='~')await sl(+q.slice(1)); else if(q[0]=='*')await send('Film',q.slice(1)); else if(q[0]=='%')await send('Stand',q.slice(1)); else if(q[0]=='^')await send('When',q.slice(1));
  else if(q[0]=='@'){const r=await c('Page.captureScreenshot',{format:'png'});fs.writeFileSync(`${out}/${q.slice(1)}.png`,Buffer.from(r.data,'base64'))}
  else if(q[0]=='?'){hits=[];for(let i=0;i<2500&&!hits.some(h=>h.includes(q.slice(1)));i++)await sl(8)}
  else if(q[0]=='!'){const [x,y]=q.slice(1).split(' ').map(Number);await c('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x,y}]});await sl(70);await c('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]})}
  else if(q[0]=='['){cur=q.slice(1); await ev(`{const k=document.getElementById('c'),s=k.captureStream(60);if(window.__snd)window.__snd.getAudioTracks().forEach(a=>s.addTrack(a));const m=window.__m=new MediaRecorder(s,{mimeType:'video/webm;codecs=h264,opus',videoBitsPerSecond:26e6,audioBitsPerSecond:192000});window.__b=[];m.ondataavailable=e=>window.__b.push(e.data);m.start(500);window.__n=0;window.__t=performance.now();const g=()=>{if(window.__m.state=='recording'){window.__n++;requestAnimationFrame(g)}};g()}`); t0=Date.now(); marks=[]}
  else if(q==']'){const n=await ev(`new Promise(r=>{const m=window.__m;m.onstop=async()=>{const a=new Uint8Array(await new Blob(window.__b).arrayBuffer());window.__f=a;r(a.length)};window.__fps=window.__n*1000/(performance.now()-window.__t);m.stop()})`); const fd=fs.openSync(`${out}/${cur}.webm`,'w');
    for(let i=0;i<n;i+=3e6){const b=await ev(`{let s='';const a=window.__f.subarray(${i},${i+3e6});for(let j=0;j<a.length;j+=32768)s+=String.fromCharCode.apply(null,a.subarray(j,j+32768));btoa(s)}`);fs.writeSync(fd,Buffer.from(b,'base64'))} fs.closeSync(fd); console.log(cur,(n/1e6).toFixed(1)+'MB',(await ev('window.__fps')).toFixed(0)+' fps',marks.join(', ')); t0=0}
  else {await send('Act',q);await sl(300)}
}
if(logs.length)console.log(JSON.stringify(logs.slice(0,3))); ws.close(); p.kill();
