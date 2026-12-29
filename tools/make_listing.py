"""Sinh docs/store/<tiếng>.md và kiểm tra giới hạn ký tự của App Store, Google Play. Chạy: python tools/make_listing.py"""
import os
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
NAME='Pickble Ball Center Point'
# mã: (tên tiếng, mã App Store, mã Google Play, phụ đề<=30, từ khoá<=100, mô tả ngắn<=80, quảng bá<=170, mở đầu, [(đề mục,[gạch đầu dòng])], kết)
L={}
L['en']=('English (U.S.)','en-US','en-US','Offline doubles court game','pickleball,paddle,tennis,sport,smash,serve,rally,kitchen,3d,match,cup,net,racket,badminton','3D doubles pickleball. Play offline, smash hard and master the kitchen.',
'Pick your player and partner, travel through 20 stages on four courts, and win the cup. No internet needed.',
'Step onto the court for fast, friendly doubles pickleball in 3D. Pick your player, choose a partner and play with real rules: the two-bounce rule, the kitchen and side-out scoring.',
[('EASY TO PLAY',['Three buttons: drive, soft shot and lob','Hold longer to hit deeper, push the stick to aim','Your player can run to the ball for you, or you can move freely','Tips appear in your first matches, right when you need them']),
('LOTS TO DO',['Journey: 20 stages with three goals each','Center Point Cup: a knockout tournament','Quick match: choose players, court, difficulty and points','Practice: aim and smash training','Watch mode: sit back while four top players battle it out','Daily tasks and 12 medals to earn']),
('MAKE IT YOURS',['8 players, each with their own speed, power and control','4 courts: Center Point, beach, indoor arena and village','Morning, sunset and night matches','24 outfits, paddles and hats, bought with coins you earn by playing'])],
'No ads, no in-app purchases and no account. Play offline, anywhere.')
L['vi']=('Tiếng Việt','vi','vi','Đánh đôi 3D, không cần mạng','bóng,vợt,thể thao,đánh đôi,tennis,cầu lông,đập bóng,giải đấu,sân,offline,pickleball','Pickleball đánh đôi 3D. Chơi không cần mạng, đập bóng và làm chủ khu bếp.',
'Chọn nhân vật và đồng đội, đi qua 20 chặng trên bốn sân rồi giành cúp. Không cần mạng.',
'Ra sân đánh đôi pickleball 3D, nhanh và vui. Chọn nhân vật, chọn đồng đội rồi chơi theo luật thật: luật hai lần nảy, khu bếp và chỉ đội giao bóng được ghi điểm.',
[('DỄ CHƠI',['Ba nút: đánh mạnh, đánh nhẹ và lốp bóng','Giữ lâu hơn để đánh sâu hơn, đẩy cần để chọn hướng','Nhân vật tự chạy tới bóng, hoặc bạn tự điều khiển','Mẹo hiện đúng lúc cần trong những trận đầu']),
('NHIỀU THỨ ĐỂ CHƠI',['Hành trình: 20 chặng, mỗi chặng ba mục tiêu','Cúp Center Point: giải đấu loại trực tiếp','Đánh nhanh: tự chọn người, sân, độ khó và số điểm','Tập luyện: tập ngắm và tập đập bóng','Tự giao lưu: ngồi xem bốn cao thủ đấu với nhau','Nhiệm vụ mỗi ngày và 12 danh hiệu']),
('THEO Ý BẠN',['8 nhân vật, mỗi người một tốc độ, sức mạnh và độ chuẩn','4 sân: Center Point, bãi biển, nhà thi đấu và làng quê','Đấu buổi sáng, hoàng hôn và buổi tối','24 bộ đồ, vợt và mũ, mua bằng xu kiếm được khi chơi'])],
'Không quảng cáo, không mua hàng trong game, không cần tài khoản. Chơi mọi nơi, không cần mạng.')
L['es']=('Español','es-ES (thêm es-MX nếu muốn)','es-ES','Dobles en 3D sin conexión','pickleball,pala,tenis,deporte,remate,saque,pista,cancha,torneo,copa,raqueta,offline,padel','Pickleball de dobles en 3D. Juega sin conexión, remata y domina la cocina.',
'Elige jugador y pareja, recorre 20 etapas en cuatro canchas y gana la copa. Sin conexión a internet.',
'Sal a la cancha y juega al pickleball de dobles en 3D. Elige jugador y pareja, y juega con reglas reales: la regla de los dos botes, la cocina y puntos solo para quien saca.',
[('FÁCIL DE JUGAR',['Tres botones: golpe fuerte, golpe suave y globo','Mantén más tiempo para llegar más lejos y usa el stick para apuntar','Tu jugador corre solo hacia la bola, o lo mueves tú','Consejos en tus primeros partidos, justo cuando hacen falta']),
('MUCHO POR HACER',['Viaje: 20 etapas con tres objetivos cada una','Copa Center Point: torneo eliminatorio','Partido rápido: elige jugadores, cancha, dificultad y puntos','Práctica: puntería y remates','Modo espectador: mira a cuatro grandes jugadores','Tareas diarias y 12 medallas']),
('A TU GUSTO',['8 jugadores con distinta velocidad, fuerza y control','4 canchas: Center Point, playa, pabellón y pueblo','Partidos de mañana, al atardecer y de noche','24 trajes, palas y gorros que compras con monedas ganadas jugando'])],
'Sin anuncios, sin compras integradas y sin cuenta. Juega sin conexión donde quieras.')
L['pt']=('Português (Brasil)','pt-BR','pt-BR','Duplas em 3D, sem internet','pickleball,raquete,tênis,esporte,saque,smash,quadra,torneio,copa,offline,beach tennis,rede','Pickleball de duplas em 3D. Jogue offline, dê smashes e domine a cozinha.',
'Escolha seu jogador e parceiro, passe por 20 etapas em quatro quadras e vença a copa. Não precisa de internet.',
'Entre em quadra para jogar pickleball de duplas em 3D. Escolha jogador e parceiro e jogue com regras reais: a regra dos dois quiques, a cozinha e pontos só para quem saca.',
[('FÁCIL DE JOGAR',['Três botões: batida forte, batida leve e lob','Segure mais para mandar mais fundo e use o direcional para mirar','Seu jogador corre sozinho até a bola, ou você o controla','Dicas nas primeiras partidas, na hora certa']),
('MUITO PARA FAZER',['Jornada: 20 etapas com três metas cada','Copa Center Point: torneio mata-mata','Partida rápida: escolha jogadores, quadra, dificuldade e pontos','Treino: mira e smash','Modo assistir: veja quatro craques em ação','Tarefas diárias e 12 medalhas']),
('DO SEU JEITO',['8 jogadores com velocidade, força e controle próprios','4 quadras: Center Point, praia, ginásio e vila','Partidas de manhã, ao pôr do sol e à noite','24 roupas, raquetes e chapéus comprados com moedas ganhas jogando'])],
'Sem anúncios, sem compras no app e sem conta. Jogue offline em qualquer lugar.')
L['fr']=('Français','fr-FR','fr-FR','Double en 3D, hors ligne','pickleball,raquette,tennis,sport,smash,service,filet,terrain,tournoi,coupe,échange,match','Pickleball en double en 3D. Jouez hors ligne et maîtrisez la cuisine.',
'Choisissez joueur et partenaire, parcourez 20 étapes sur quatre terrains et gagnez la coupe. Sans connexion.',
'Entrez sur le terrain pour du pickleball en double en 3D. Choisissez votre joueur et votre partenaire, avec les vraies règles : la règle des deux rebonds, la cuisine et le point réservé au service.',
[('FACILE À JOUER',['Trois boutons : frappe forte, frappe douce et lob','Maintenez plus longtemps pour jouer plus loin, visez avec le stick','Votre joueur court seul vers la balle, ou vous le dirigez','Des conseils au bon moment pendant vos premiers matchs']),
('BEAUCOUP À FAIRE',['Parcours : 20 étapes avec trois objectifs chacune','Coupe Center Point : un tournoi à élimination directe','Match rapide : joueurs, terrain, difficulté et points au choix','Entraînement : visée et smash','Mode spectateur : regardez quatre champions s\'affronter','Tâches du jour et 12 médailles']),
('À VOTRE GOÛT',['8 joueurs avec leur vitesse, leur puissance et leur contrôle','4 terrains : Center Point, plage, salle et village','Matchs le matin, au coucher du soleil et la nuit','24 tenues, raquettes et chapeaux, payés avec les pièces gagnées en jouant'])],
'Sans pub, sans achat intégré et sans compte. Jouez hors ligne, partout.')
L['de']=('Deutsch','de-DE','de-DE','3D-Doppel ganz ohne Internet','pickleball,schläger,tennis,sport,schmettern,aufschlag,platz,turnier,pokal,netz,badminton,offline','Pickleball-Doppel in 3D. Offline spielen, schmettern, die Küche meistern.',
'Wähle Spieler und Partner, reise durch 20 Etappen auf vier Plätzen und hol den Pokal. Ganz ohne Internet.',
'Ab auf den Platz: Pickleball im Doppel, in 3D. Wähle Spieler und Partner und spiele nach echten Regeln: Zwei-Aufsprung-Regel, Küche und Punkte nur bei eigenem Aufschlag.',
[('LEICHT ZU SPIELEN',['Drei Tasten: harter Schlag, weicher Schlag und Lob','Länger halten für tiefere Bälle, mit dem Stick zielen','Dein Spieler läuft von selbst zum Ball, oder du steuerst ihn','Tipps in den ersten Spielen, genau im richtigen Moment']),
('VIEL ZU TUN',['Reise: 20 Etappen mit je drei Zielen','Center Point-Pokal: ein K.-o.-Turnier','Schnelles Spiel: Spieler, Platz, Schwierigkeit und Punkte wählen','Training: Zielen und Schmettern','Zuschauen: Vier Spitzenspieler treten gegeneinander an','Tagesaufgaben und 12 Medaillen']),
('GANZ DEIN STIL',['8 Spieler mit eigenem Tempo, eigener Kraft und Kontrolle','4 Plätze: Center Point, Strand, Halle und Dorf','Spiele am Morgen, bei Sonnenuntergang und in der Nacht','24 Outfits, Schläger und Hüte für Münzen, die du beim Spielen verdienst'])],
'Keine Werbung, keine In-App-Käufe, kein Konto. Überall offline spielbar.')
L['id']=('Bahasa Indonesia','id','id','Ganda 3D tanpa internet','pickleball,raket,tenis,olahraga,smash,servis,lapangan,turnamen,piala,offline,bulu tangkis,net','Pickleball ganda 3D. Main offline, smash keras, dan kuasai area dapur.',
'Pilih pemain dan rekan, lewati 20 babak di empat lapangan, lalu rebut piala. Tanpa internet.',
'Masuk ke lapangan dan mainkan pickleball ganda 3D. Pilih pemain dan rekanmu, lalu bermain dengan aturan asli: aturan dua pantulan, area dapur, dan poin hanya untuk tim yang servis.',
[('MUDAH DIMAINKAN',['Tiga tombol: pukulan keras, pukulan pelan, dan lob','Tahan lebih lama agar bola lebih dalam, dorong stik untuk mengarahkan','Pemainmu berlari sendiri ke bola, atau kamu yang menggerakkan','Tips muncul di laga pertama, tepat saat dibutuhkan']),
('BANYAK YANG BISA DILAKUKAN',['Perjalanan: 20 babak dengan tiga target','Piala Center Point: turnamen sistem gugur','Laga cepat: pilih pemain, lapangan, kesulitan, dan poin','Latihan: membidik dan smash','Mode tonton: lihat empat jagoan bertanding','Tugas harian dan 12 medali']),
('SESUAI GAYAMU',['8 pemain dengan kecepatan, tenaga, dan kontrol berbeda','4 lapangan: Center Point, pantai, arena, dan desa','Laga pagi, senja, dan malam','24 pakaian, raket, dan topi, dibeli dengan koin hasil bermain'])],
'Tanpa iklan, tanpa pembelian dalam aplikasi, tanpa akun. Main offline di mana saja.')
L['ja']=('日本語','ja','ja-JP','オフラインで遊べる3Dダブルス','ピックルボール,テニス,スポーツ,ラケット,スマッシュ,サーブ,ダブルス,大会,バドミントン,3D,コート,試合,パドル','3Dのダブルス・ピックルボール。オフラインで遊べて、スマッシュが気持ちいい。',
'選手とパートナーを選び、4つのコートで20ステージに挑戦。カップを勝ち取ろう。インターネット不要。',
'3Dのダブルス・ピックルボールを楽しもう。選手とパートナーを選び、本物のルールで対戦します。ツーバウンドルール、キッチン、サーブ側だけの得点にも対応。',
[('かんたん操作',['ボタンは3つ:強打、ソフト、ロブ','長押しで深く、スティックで方向を選ぶ','移動は自動でも手動でもOK','最初の試合では、必要なときにヒントを表示']),
('遊び方いろいろ',['ジャーニー:3つの目標がある20ステージ','Center Pointカップ:勝ち抜きトーナメント','クイックマッチ:選手、コート、難易度、点数を選べる','練習:ねらい打ちとスマッシュ','観戦モード:4人の強豪の対戦を見る','デイリータスクと12個のメダル']),
('自分らしく',['スピード、パワー、コントロールが違う8人の選手','4つのコート:Center Point、ビーチ、アリーナ、村','朝、夕暮れ、夜の試合','プレイで集めたコインで買える24種のウェア、パドル、帽子'])],
'広告なし、アプリ内課金なし、アカウント不要。どこでもオフラインで遊べます。')
L['ko']=('한국어','ko','ko-KR','인터넷 없이 즐기는 3D 복식','피클볼,테니스,스포츠,라켓,스매시,서브,복식,대회,배드민턴,3D,코트,경기,패들,오프라인','3D 복식 피클볼. 오프라인으로 즐기는 시원한 스매시와 짜릿한 랠리.',
'선수와 파트너를 고르고 네 개의 코트에서 20개 스테이지를 지나 컵을 차지하세요. 인터넷이 필요 없습니다.',
'3D 복식 피클볼 코트로 나가 보세요. 선수와 파트너를 고르고 실제 규칙으로 경기합니다. 투 바운스 규칙, 키친, 서브 팀만 득점하는 방식까지 담았습니다.',
[('쉬운 조작',['버튼 세 개: 강타, 소프트 샷, 로브','오래 누르면 더 깊게, 스틱으로 방향 선택','선수가 알아서 공으로 달려가거나 직접 움직이기','첫 경기에서 필요한 순간에 팁 표시']),
('다양한 즐길 거리',['여정: 목표가 세 개씩 있는 20개 스테이지','Center Point 컵: 토너먼트','빠른 경기: 선수, 코트, 난이도, 점수 선택','연습: 조준과 스매시 훈련','관전 모드: 네 명의 강자가 펼치는 경기 감상','일일 과제와 메달 12개']),
('나만의 스타일',['속도, 힘, 컨트롤이 서로 다른 선수 8명','코트 4곳: Center Point, 해변, 실내 경기장, 마을','아침, 노을, 밤 경기','경기로 모은 코인으로 사는 의상, 패들, 모자 24종'])],
'광고도, 인앱 구매도, 계정도 없습니다. 어디서나 오프라인으로 즐기세요.')
bad=[]
def chk(k,n,s,m,b=False):
    x=len(s.encode()) if b else len(s)
    if x>m: bad.append((k,n,x,m))
    return s
ONE={'en':'1 vs 1: singles matches on Easy, Normal or Pro','vi':'1 vs 1: đánh đơn ba mức Dễ, Bình thường, Khó','es':'1 vs 1: individuales en Fácil, Normal o Pro','pt':'1 vs 1: partidas de simples no Fácil, Normal ou Pro','fr':'1 vs 1 : matchs en simple, Facile, Normal ou Pro','de':'1 vs 1: Einzel auf Leicht, Normal oder Profi','id':'1 vs 1: laga tunggal tingkat Mudah, Normal, atau Pro','ja':'1 vs 1:シングルス、難しさは3段階','ko':'1 vs 1: 세 가지 난이도의 단식 경기'}
for k,v in L.items(): v[8][1][1].insert(1,ONE[k])   # dòng thứ hai của phần chế độ chơi
os.makedirs('docs/store',exist_ok=True); chk('*','tên',NAME,30)
for k,(lang,ios,gp,sub,kw,short,promo,intro,secs,end) in L.items():
    chk(k,'phụ đề',sub,30); chk(k,'từ khoá',kw,100); chk(k,'mô tả ngắn',short,80); chk(k,'quảng bá',promo,170)
    d=intro+'\n\n'+'\n\n'.join(h+'\n'+'\n'.join('• '+x for x in b) for h,b in secs)+'\n\n'+end; chk(k,'mô tả',d,4000); assert len(secs)==3
    f=lambda t,s:f'## {t}\n\n```\n{s}\n```\n\n'
    open(f'docs/store/{k}.md','w',encoding='utf-8',newline='\n').write(f'# {lang}\n\nApp Store: {ios}. Google Play: {gp}.\n\n'+f('Tên (cả hai store)',NAME)+f('Subtitle (App Store)',sub)+f('Keywords (App Store)',kw)+f('Promotional text (App Store)',promo)+f('Short description (Google Play)',short)+f('Description (cả hai store)',d))
print(len(L),'tiếng; quá dài:',bad)
raise SystemExit(bool(bad))
