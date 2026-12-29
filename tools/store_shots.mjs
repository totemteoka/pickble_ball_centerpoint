// Chụp ảnh store từ bản web thật: node tools/store_shots.mjs <url> <tên> <rộng> <cao> <hệ số> [tiếng] [pages|play|all|duel (đánh đơn, chỉ trận)] [bấm đổi sân mấy lần: 0 Center Point, 1 làng quê, 2 bãi biển, 3 nhà thi đấu] [quay trận mấy giây]
// Ảnh ra Shots/web/<tên>_*.png, đúng cỡ rộng x hệ số.
import {spawn} from 'node:child_process'; import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
const [,,url,name,W,H,K,lang='en',mode='all',court='0',secs='36']=process.argv, port=9300+Math.floor(Math.random()*600), out='Shots/web'; fs.mkdirSync(out,{recursive:true});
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
const stars=[7,3,7,7,7,3,7,7,3,7,7,3,1,...Array(7).fill(0)].join(','), pack=`1|860|${stars}|3,4,-1|185,140|0.0,0.3,0.6,1.0,1.4,2.1,2.4|0,0,0|0,0,0|0,0,0|0,0,0|42,31,128,96,23,101,2|1,1,0,0,1,0,0,1,0,0,0,0`;
await act('lang:'+lang); await ev(`window.unity.SendMessage('Game','Demo',${JSON.stringify(pack)})`); await sl(600);
if(mode!='play'&&mode!='duel'){ await shot('menu'); for(const a of ['career','practice','tasks','shop','medals','settings','help','language','cup']){await act('menu');if(a=='cup')continue;await act(a);await sl(700);await shot(a)} await act('menu');await act('play');await sl(700);await shot('players');await act('menu'); }
if(mode!='pages'){
  for(let i=0;i<+court;i++)await act('court'); if(mode=='duel'){await shot('menu');await act('points');await act('points');} await act(mode=='duel'?'one':'play'); await sl(500); if(mode=='duel'){await act('level1');await shot('pick0')}
  await tap(w/2-90*s*kp,h/2-py*s*kp); await sl(500); if(mode=='duel')await shot('pick1'); await tap(w/2+180*s*kp,h/2-py*s*kp); await sl(1500); await shot('g00');
  const T=Date.now(); for(let i=1,n=1;Date.now()-T<secs*1000;i++){await tap(w-119*s*k,h-169*s*k,i%3?140:420); if(i%5==0)await shot('g'+String(n++).padStart(2,'0')); else await sl(260)}
}
console.log(name,JSON.stringify(logs.slice(0,3)));ws.close();p.kill();
