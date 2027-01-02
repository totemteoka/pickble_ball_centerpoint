// Máy chủ phòng đấu: cấp mã phòng, nối hai người chơi và chuyển gói tin qua lại. Không lưu gì, không biết luật chơi.
// Chạy thử: bun server/room.mjs   Cổng: PORT (mặc định 8790), chỉ nghe trong máy, bên ngoài vào qua Caddy.
// Tin chữ: new|bản  join|bản|mã  back|bản|mã|ghế|khoá  bye  ping|n   Trả lời: room|mã|khoá  in|mã|khoá  back|1/0  peer|1/0  left  pong|n  no|lý do
import {randomInt, randomBytes} from 'node:crypto';
const env=(k,d)=>Number(process.env[k]??d);
export function start({port=env('PORT',8790), host=process.env.HOST??'127.0.0.1', grace=env('GRACE',10*60e3), idle=env('IDLE',30*60e3), life=env('LIFE',3*3600e3), maxRooms=env('MAXROOMS',2000), perIp=env('PERIP',24), tries=env('TRIES',12), log=console.log}={}){
  const rooms=new Map(), ips=new Map(); let socks=0, made=0, played=0; const born=Date.now();
  const say=(ws,s)=>{ if(ws&&ws.readyState===1) ws.send(s) };
  const ip=a=>{ let r=ips.get(a); if(!r) ips.set(a,r={open:0,miss:0,at:0}); return r };
  // mỗi phút được sai hoặc tạo phòng một số lần nhất định, chống dò mã
  const spent=r=>{ const now=Date.now(); if(now-r.at>60e3){ r.at=now; r.miss=0 } return ++r.miss>tries };
  const drop=(room,why)=>{ if(!rooms.delete(room.code)) return; for(const s of room.seat) if(s?.ws){ say(s.ws,why); s.ws.data.room=null } };
  const sit=(ws,room,n)=>{ const s=room.seat[n]; if(s.ws&&s.ws!==ws){ s.ws.data.room=null; s.ws.close(4000,'moved') } s.ws=ws; s.lost=0; ws.data.room=room; ws.data.n=n };
  const away=(ws)=>{ const room=ws.data.room; if(!room) return; ws.data.room=null; const s=room.seat[ws.data.n]; if(s?.ws!==ws) return; s.ws=null; s.lost=Date.now(); say(room.seat[1-ws.data.n]?.ws,'peer|0') };
  const key=()=>randomBytes(12).toString('hex');
  function word(ws,t){
    const a=t.split('|'), d=ws.data, v=Number(a[1])|0;
    switch(a[0]){
      case 'ping': return say(ws,'pong|'+(a[1]??'').slice(0,16));
      case 'bye': if(d.room){ const r=d.room; say(r.seat[1-d.n]?.ws,'left'); for(const s of r.seat) if(s?.ws) s.ws.data.room=null; rooms.delete(r.code) } return;
      case 'new': {
        if(d.room) return; if(rooms.size>=maxRooms||spent(ip(d.ip))) return say(ws,'no|busy'); let c; do c=String(randomInt(100000,1000000)); while(rooms.has(c));
        const r={code:c,v,at:Date.now(),seat:[{key:key(),ws:null,lost:0},null]}; rooms.set(c,r); sit(ws,r,0); made++; return say(ws,`room|${c}|${r.seat[0].key}`);
      }
      case 'join': {
        if(d.room) return; const who=ip(d.ip), r=rooms.get(a[2]); if(!r) return say(ws,spent(who)?'no|busy':'no|none'); if(r.seat[1]) return say(ws,spent(who)?'no|busy':'no|full'); if(r.v!==v) return say(ws,v<r.v?'no|old':'no|ahead');
        r.seat[1]={key:key(),ws:null,lost:0}; sit(ws,r,1); played++; r.at=Date.now(); say(ws,`in|${r.code}|${r.seat[1].key}`); const on=r.seat[0].ws?1:0; say(ws,'peer|'+on); say(r.seat[0].ws,'peer|1'); return;
      }
      case 'back': {
        if(d.room) return; const r=rooms.get(a[2]), n=Number(a[3])===1?1:0, s=r?.seat[n]; if(!s||s.key!==a[4]) return say(ws,spent(ip(d.ip))?'no|busy':'no|none');
        sit(ws,r,n); const o=r.seat[1-n]?.ws; say(ws,'back|'+(o?1:0)); say(o,'peer|1'); return;
      }
    }
  }
  const server=Bun.serve({ port, hostname:host,
    fetch(q,srv){
      const p=new URL(q.url).pathname; if(p==='/health') return new Response(JSON.stringify({ok:true,rooms:rooms.size,players:socks,made,played,up:Math.round((Date.now()-born)/1000)}),{headers:{'content-type':'application/json','cache-control':'no-store'}});
      if(p!=='/ws') return new Response('Pickleball Center Point',{status:p==='/'?200:404});
      // đứng sau Caddy thì địa chỉ thật nằm ở X-Forwarded-For; Caddy tự ghi đè nên không giả được
      const near=srv.requestIP(q)?.address??'', who=/^(::1|127\.|::ffff:127\.)/.test(near)?(q.headers.get('x-forwarded-for')?.split(',').pop().trim()||near):near;
      if(ip(who).open>=perIp) return new Response('busy',{status:429}); return srv.upgrade(q,{data:{ip:who,room:null,n:0,n0:0,b0:0,t0:0}})?undefined:new Response('ws only',{status:426});
    },
    websocket:{ maxPayloadLength:16384, idleTimeout:30, sendPings:true, backpressureLimit:262144, closeOnBackpressureLimit:true, perMessageDeflate:false,
      open(ws){ socks++; ip(ws.data.ip).open++ },
      message(ws,m){
        const d=ws.data, now=Date.now(); if(now-d.t0>1000){ d.t0=now; d.n0=d.b0=0 } d.n0++; d.b0+=m.length; if(d.n0>240||d.b0>200e3) return ws.close(4008,'too fast');
        if(typeof m==='string'){ if(m.length<200) word(ws,m); return } const r=d.room; if(r){ const o=r.seat[1-d.n]?.ws; if(o&&o.readyState===1) o.send(m) }
      },
      close(ws){ socks--; const r=ips.get(ws.data.ip); if(r) r.open--; away(ws) }
    }
  });
  // dọn phòng: chờ mãi không ai vào, một người mất mạng quá lâu, hoặc mở quá lâu
  const tidy=setInterval(()=>{ const now=Date.now(); for(const r of [...rooms.values()]){ const [a,b]=r.seat; if(now-r.at>life||!b&&now-r.at>idle||a.lost&&now-a.lost>(b?grace:Math.max(grace,5*60e3))||b?.lost&&now-b.lost>grace) drop(r,'left') } for(const [k,v] of ips) if(v.open<=0&&now-v.at>60e3) ips.delete(k) },Math.min(5000,grace/4));
  const note=setInterval(()=>log(new Date().toISOString(),`rooms=${rooms.size} players=${socks} made=${made} played=${played}`),3600e3);
  log(new Date().toISOString(),`listening on ${host}:${server.port}`);
  return {port:server.port,rooms,stop(){ clearInterval(tidy); clearInterval(note); server.stop(true) }};
}
if(import.meta.main) start();
