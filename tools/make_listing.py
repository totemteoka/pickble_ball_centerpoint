"""Sinh docs/store/<tiếng>.md và kiểm tra giới hạn ký tự của App Store, Google Play. Chạy: python tools/make_listing.py"""
import os, sys
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
NAME='Pickleball: Center Point'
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
# ----- Bản 1.1: phần chế độ chơi, phần cá nhân, câu quảng bá và "Có gì mới" -----
# mã: (quảng bá, [chế độ chơi], [theo ý bạn], có gì mới<=500)
V11={
'en':('Create your own player, learn 16 skills, run your own club and win the cup. Doubles, 1 vs 1 or two players on one phone. No internet needed.',
['Journey: 20 stages with three goals each','1 vs 1: singles matches on Easy, Normal or Pro','Two players on one phone, together or against each other','Center Point Cup, a monthly league and a new challenge every day','Coach: 9 lessons that show which shot to play and where to aim','14 pro-style drills, with a practice wall and third shot drops','My club: guests stroll in, play and spend, and you grow it court by court','Daily tasks and 24 medals to earn'],
['Create your own player, level up and learn 16 special skills','8 more players, each with their own speed, power and control','4 courts with sun, wind, rain and snow','Dozens of outfits, paddles, hats and shoes, bought with coins you earn by playing'],
'A big update!\n• Create your own player, level up and learn 16 skills\n• Run your own club: guests, staff, events and new courts\n• 1 vs 1 and two players on one phone\n• Monthly league and daily challenge\n• Coach lessons and 14 pro-style drills\n• Wind, rain and snow\n• New gear and smoother player movement\n• Next steps guide for new players\n• Runs better on older phones'),
'vi':('Tạo nhân vật riêng, học 16 kĩ năng, quản lý sân của mình và giành cúp. Đánh đôi, 1 vs 1 hoặc hai người chung một máy. Không cần mạng.',
['Hành trình: 20 chặng, mỗi chặng ba mục tiêu','1 vs 1: đánh đơn ba mức Dễ, Bình thường, Khó','Hai người chơi chung một máy, cùng đội hoặc đấu nhau','Cúp Center Point, mùa giải mỗi tháng và thử thách mới mỗi ngày','Thầy dạy: 9 bài chỉ rõ nên đánh cú nào và nhắm vào đâu','14 bài tập kiểu pro, có tường tập và cú thả bóng thứ ba','Quản lý sân: khách ra vào, chơi và tiêu tiền, bạn mở rộng từng sân một','Nhiệm vụ mỗi ngày và 24 danh hiệu'],
['Tạo nhân vật của riêng bạn, lên cấp và học 16 kĩ năng đặc biệt','Thêm 8 nhân vật, mỗi người một tốc độ, sức mạnh và độ chuẩn','4 sân với nắng, gió, mưa và tuyết','Hàng chục bộ đồ, vợt, mũ và giày, mua bằng xu kiếm được khi chơi'],
'Bản cập nhật lớn!\n• Tạo nhân vật riêng, lên cấp và học 16 kĩ năng\n• Quản lý sân: khách, nhân viên, hoạt động và mở thêm sân\n• 1 vs 1 và hai người chung một máy\n• Mùa giải mỗi tháng, thử thách mỗi ngày\n• Thầy dạy và 14 bài tập kiểu pro\n• Gió, mưa và tuyết\n• Thêm đồ mới, nhân vật di chuyển mượt hơn\n• Dẫn đường cho người mới chơi\n• Chạy tốt hơn trên máy cũ'),
'es':('Crea tu jugador, aprende 16 habilidades, dirige tu club y gana la copa. Dobles, 1 vs 1 o dos jugadores en un teléfono. Sin internet.',
['Viaje: 20 etapas con tres objetivos cada una','1 vs 1: individuales en Fácil, Normal o Pro','Dos jugadores en un teléfono, juntos o como rivales','Copa Center Point, liga mensual y un reto nuevo cada día','Entrenador: 9 lecciones sobre qué golpe usar y adónde apuntar','14 ejercicios de estilo pro, con pared de práctica','Mi club: los visitantes llegan, juegan y gastan, y tú lo haces crecer','Tareas diarias y 24 medallas'],
['Crea tu propio jugador, sube de nivel y aprende 16 habilidades','8 jugadores más con distinta velocidad, fuerza y control','4 canchas con sol, viento, lluvia y nieve','Decenas de trajes, palas, gorros y zapatillas que compras con monedas ganadas jugando'],
'¡Gran actualización!\n• Crea tu jugador, sube de nivel y aprende 16 habilidades\n• Dirige tu club: visitantes, personal, eventos y nuevas canchas\n• 1 vs 1 y dos jugadores en un teléfono\n• Liga mensual y reto diario\n• Lecciones y 14 ejercicios de estilo pro\n• Viento, lluvia y nieve\n• Nuevo equipamiento y movimientos más fluidos\n• Guía para nuevos jugadores\n• Funciona mejor en teléfonos antiguos'),
'pt':('Crie seu jogador, aprenda 16 habilidades, cuide do seu clube e vença a copa. Duplas, 1 vs 1 ou dois jogadores em um celular. Sem internet.',
['Jornada: 20 etapas com três metas cada','1 vs 1: partidas de simples no Fácil, Normal ou Pro','Dois jogadores em um celular, juntos ou como rivais','Copa Center Point, liga mensal e um desafio novo por dia','Treinador: 9 aulas sobre qual golpe usar e onde mirar','14 exercícios no estilo profissional, com paredão','Meu clube: visitantes chegam, jogam e gastam, e você faz crescer','Tarefas diárias e 24 medalhas'],
['Crie seu próprio jogador, suba de nível e aprenda 16 habilidades','Mais 8 jogadores com velocidade, força e controle próprios','4 quadras com sol, vento, chuva e neve','Dezenas de roupas, raquetes, chapéus e tênis comprados com moedas ganhas jogando'],
'Uma grande atualização!\n• Crie seu jogador, suba de nível e aprenda 16 habilidades\n• Cuide do seu clube: visitantes, equipe, eventos e novas quadras\n• 1 vs 1 e dois jogadores em um celular\n• Liga mensal e desafio diário\n• Aulas e 14 exercícios no estilo profissional\n• Vento, chuva e neve\n• Novos itens e movimentos mais suaves\n• Guia para novos jogadores\n• Roda melhor em celulares antigos'),
'fr':('Créez votre joueur, apprenez 16 talents, gérez votre club et gagnez la coupe. Double, 1 vs 1 ou deux joueurs sur un téléphone. Hors ligne.',
['Parcours : 20 étapes avec trois objectifs chacune','1 vs 1 : matchs en simple, Facile, Normal ou Pro','Deux joueurs sur un téléphone, ensemble ou face à face','Coupe Center Point, ligue mensuelle et un nouveau défi chaque jour','Coach : 9 leçons pour savoir quel coup jouer et où viser','14 exercices de style pro, avec un mur d\'entraînement','Mon club : les visiteurs arrivent, jouent et dépensent, et vous l\'agrandissez','Tâches du jour et 24 médailles'],
['Créez votre joueur, montez de niveau et apprenez 16 talents','8 autres joueurs avec leur vitesse, leur puissance et leur contrôle','4 terrains avec soleil, vent, pluie et neige','Des dizaines de tenues, raquettes, chapeaux et chaussures, payés avec les pièces gagnées en jouant'],
'Une grande mise à jour !\n• Créez votre joueur, montez de niveau et apprenez 16 talents\n• Gérez votre club : visiteurs, personnel, événements, nouveaux terrains\n• 1 vs 1 et deux joueurs sur un téléphone\n• Ligue mensuelle et défi du jour\n• Leçons et 14 exercices de style pro\n• Vent, pluie et neige\n• Nouvel équipement, mouvements plus fluides\n• Un guide pour les débutants\n• Plus fluide sur les anciens téléphones'),
'de':('Erstelle deinen Spieler, lerne 16 Fähigkeiten, führe deinen Club und hol den Pokal. Doppel, 1 vs 1 oder zu zweit an einem Handy. Offline.',
['Reise: 20 Etappen mit je drei Zielen','1 vs 1: Einzel auf Leicht, Normal oder Profi','Zu zweit an einem Handy, im Team oder gegeneinander','Center Point-Pokal, Monatsliga und jeden Tag eine neue Aufgabe','Trainer: 9 Lektionen, welcher Schlag passt und wohin du zielst','14 Übungen im Profistil, mit Übungswand','Mein Club: Gäste kommen, spielen und zahlen, und du baust ihn aus','Tagesaufgaben und 24 Medaillen'],
['Erstelle deinen Spieler, steige auf und lerne 16 Fähigkeiten','8 weitere Spieler mit eigenem Tempo, eigener Kraft und Kontrolle','4 Plätze mit Sonne, Wind, Regen und Schnee','Dutzende Outfits, Schläger, Hüte und Schuhe für Münzen, die du beim Spielen verdienst'],
'Ein großes Update!\n• Erstelle deinen Spieler, steige auf und lerne 16 Fähigkeiten\n• Führe deinen Club: Gäste, Personal, Events und neue Plätze\n• 1 vs 1 und zu zweit an einem Handy\n• Monatsliga und Tagesaufgabe\n• Lektionen und 14 Übungen im Profistil\n• Wind, Regen und Schnee\n• Neue Ausrüstung, flüssigere Bewegungen\n• Hilfe für neue Spieler\n• Läuft besser auf älteren Handys'),
'id':('Buat pemainmu, pelajari 16 jurus, kelola klubmu, dan rebut piala. Ganda, 1 vs 1, atau berdua di satu ponsel. Tanpa internet.',
['Perjalanan: 20 babak dengan tiga target','1 vs 1: laga tunggal tingkat Mudah, Normal, atau Pro','Berdua di satu ponsel, satu tim atau saling lawan','Piala Center Point, liga bulanan, dan tantangan baru tiap hari','Pelatih: 9 pelajaran tentang pukulan yang tepat dan arah bidikan','14 latihan bergaya pro, dengan tembok latihan','Klubku: tamu datang, bermain, dan belanja, lalu kamu memperluasnya','Tugas harian dan 24 medali'],
['Buat pemainmu sendiri, naik level, dan pelajari 16 jurus','8 pemain lain dengan kecepatan, tenaga, dan kontrol berbeda','4 lapangan dengan cerah, angin, hujan, dan salju','Puluhan pakaian, raket, topi, dan sepatu, dibeli dengan koin hasil bermain'],
'Pembaruan besar!\n• Buat pemainmu, naik level, dan pelajari 16 jurus\n• Kelola klubmu: tamu, staf, acara, dan lapangan baru\n• 1 vs 1 dan berdua di satu ponsel\n• Liga bulanan dan tantangan harian\n• Pelajaran dan 14 latihan bergaya pro\n• Angin, hujan, dan salju\n• Perlengkapan baru, gerakan lebih mulus\n• Panduan untuk pemain baru\n• Lebih lancar di ponsel lama'),
'ja':('自分の選手を作り、16のスキルを覚え、クラブを育ててカップを勝ち取ろう。ダブルス、1 vs 1、1台で2人プレイも。インターネット不要。',
['ジャーニー:3つの目標がある20ステージ','1 vs 1:シングルス、難しさは3段階','1台のスマホで2人プレイ、協力も対戦も','Center Pointカップ、毎月のリーグ、毎日変わるチャレンジ','コーチ:どのショットをどこへ打つか学べる9つのレッスン','壁打ちなど、プロ風の練習が14種類','マイクラブ:お客さんが来て、遊んで、お金を使う。コートを増やして育てよう','デイリータスクと24個のメダル'],
['自分だけの選手を作り、レベルを上げて16のスキルを習得','スピード、パワー、コントロールが違う8人の選手も','晴れ、風、雨、雪がある4つのコート','プレイで集めたコインで買えるウェア、パドル、帽子、シューズが多数'],
'大型アップデート!\n• 自分の選手を作ってレベルアップ、16のスキルを習得\n• クラブ経営:お客さん、スタッフ、イベント、新しいコート\n• 1 vs 1と、1台での2人プレイ\n• 毎月のリーグと毎日のチャレンジ\n• コーチのレッスンとプロ風の練習14種類\n• 風、雨、雪\n• 新しい装備と、よりなめらかな動き\n• はじめての人向けのガイド\n• 古いスマホでも快適に'),
'ko':('나만의 선수를 만들고 16가지 기술을 배우고 클럽을 운영하며 컵을 차지하세요. 복식, 1 vs 1, 한 휴대폰으로 둘이서. 인터넷 불필요.',
['여정: 목표가 세 개씩 있는 20개 스테이지','1 vs 1: 세 가지 난이도의 단식 경기','휴대폰 한 대로 둘이서, 한 팀으로 또는 대결로','Center Point 컵, 매달 열리는 리그, 매일 새로운 도전','코치: 어떤 샷을 어디로 칠지 알려 주는 9개의 수업','연습 벽을 포함한 프로 스타일 훈련 14가지','내 클럽: 손님이 와서 즐기고 돈을 쓰며, 코트를 하나씩 늘려 갑니다','일일 과제와 메달 24개'],
['나만의 선수를 만들고 레벨을 올려 16가지 기술 배우기','속도, 힘, 컨트롤이 서로 다른 선수 8명도 함께','맑음, 바람, 비, 눈이 있는 코트 4곳','경기로 모은 코인으로 사는 수십 가지 의상, 패들, 모자, 신발'],
'대규모 업데이트!\n• 나만의 선수를 만들고 레벨을 올려 16가지 기술 배우기\n• 클럽 운영: 손님, 직원, 행사, 새 코트\n• 1 vs 1, 휴대폰 한 대로 둘이서\n• 월간 리그와 일일 도전\n• 코치 수업과 프로 스타일 훈련 14가지\n• 바람, 비, 눈\n• 새 장비와 더 부드러운 움직임\n• 처음 하는 분을 위한 안내\n• 오래된 휴대폰에서도 더 원활하게'),
}
# Từ bản 1.1 cả hai store đều bán gói kĩ năng, câu cuối dùng chung.
GEND={'en':'Free to play. Optional one-time skill packs are available, and every skill can also be unlocked by playing. No ads and no account. Play offline, anywhere.',
'vi':'Chơi miễn phí. Có gói kĩ năng mua một lần nếu bạn thích, và mọi kĩ năng đều mở được khi chơi. Không quảng cáo, không cần tài khoản. Chơi mọi nơi, không cần mạng.',
'es':'Gratis. Hay paquetes de habilidades opcionales de pago único, y todas las habilidades también se desbloquean jugando. Sin anuncios ni cuenta. Juega sin conexión.',
'pt':'Grátis. Há pacotes de habilidades opcionais de compra única, e todas as habilidades também são liberadas jogando. Sem anúncios e sem conta. Jogue offline.',
'fr':'Gratuit. Des packs de talents optionnels sont proposés en achat unique, et chaque talent se débloque aussi en jouant. Sans publicité ni compte. Jouez hors ligne.',
'de':'Kostenlos spielbar. Es gibt optionale Fähigkeitenpakete als Einmalkauf, und jede Fähigkeit lässt sich auch beim Spielen freischalten. Keine Werbung, kein Konto. Offline spielbar.',
'id':'Gratis dimainkan. Tersedia paket jurus opsional sekali beli, dan semua jurus juga bisa dibuka dengan bermain. Tanpa iklan dan tanpa akun. Bisa dimainkan offline.',
'ja':'基本プレイ無料。スキルパック(買い切り・任意)もありますが、すべてのスキルはプレイで解放できます。広告なし、アカウント不要。オフラインで遊べます。',
'ko':'무료로 플레이할 수 있습니다. 한 번만 구매하는 기술 팩이 있지만 모든 기술은 플레이로도 열 수 있습니다. 광고와 계정이 없습니다. 오프라인으로 즐기세요.'}
# Bản có quảng cáo (iOS 1.2, Android 2.3): chạy "python tools/make_listing.py next", ghi ra docs/store/next.
NEXT='next' in sys.argv; DIR='docs/store/next' if NEXT else 'docs/store'
if NEXT:
    NOAD={'en':('No ads and no account.','Contains ads. A one-time purchase removes the pop-up ones. No account needed.'),'vi':('Không quảng cáo, không cần tài khoản.','Có quảng cáo, mua một lần là bỏ được quảng cáo tự hiện. Không cần tài khoản.'),
    'es':('Sin anuncios ni cuenta.','Contiene anuncios; una compra única quita los emergentes. Sin cuenta.'),'pt':('Sem anúncios e sem conta.','Contém anúncios; uma compra única remove os automáticos. Sem conta.'),'fr':('Sans publicité ni compte.','Contient des publicités ; un achat unique supprime celles qui s\'affichent seules. Sans compte.'),
    'de':('Keine Werbung, kein Konto.','Enthält Werbung; ein Einmalkauf entfernt die automatische. Kein Konto nötig.'),'id':('Tanpa iklan dan tanpa akun.','Berisi iklan; sekali beli menghapus iklan otomatis. Tanpa akun.'),'ja':('広告なし、アカウント不要。','広告あり(買い切りで自動表示の広告を消せます)。アカウント不要。'),'ko':('광고와 계정이 없습니다.','광고가 있으며, 한 번 구매하면 자동 광고가 사라집니다. 계정은 필요 없습니다.')}
    for k,(a,b) in NOAD.items(): assert a in GEND[k],k; GEND[k]=GEND[k].replace(a,b)
    # Bản 2.5: mô tả ngắn, cách chơi bằng một ngón, chơi với bạn qua mạng, padel, có gì mới
    N25={
'en':('3D pickleball. Play offline or online with a friend, and smash hard.',['Play with one finger: swipe up to drive, short for a soft shot, down for a lob','Swipe toward a side to aim','Your player runs to the ball for you, or switch to buttons in Settings','Tips appear in your first matches, right when you need them'],
'Play online with a friend: 1 vs 1, doubles as rivals or as a team','Try a short match of padel on a glass court',
['Play online with a friend: 1 vs 1, as rivals or as a team','If a friend loses connection, AI plays on until they return','Coach: pick the best play, then see what went wrong','Try padel: a glass court where the ball bounces off the walls','New faces, one-finger play and stronger hits','No more bouncing sound after the point ends']),
'vi':('Pickleball 3D. Chơi không cần mạng hoặc đấu qua mạng với bạn bè, đập cực đã.',['Chơi bằng một ngón: vuốt lên đánh mạnh, vuốt ngắn đánh nhẹ, vuốt xuống đánh bổng','Vuốt chếch sang bên nào, bóng đi bên đó','Nhân vật tự chạy tới bóng, hoặc đổi sang nút bấm trong Cài đặt','Mẹo hiện đúng lúc trong những trận đầu'],
'Chơi qua mạng với bạn bè: 1 vs 1, đánh đôi khác đội hoặc cùng đội','Chơi thử một trận padel ngắn trên sân kính',
['Chơi qua mạng với bạn bè: 1 vs 1, khác đội hoặc cùng đội','Bạn bị rớt mạng thì máy đánh thay tới khi bạn quay lại','Thầy dạy: chọn cách xử lý tốt nhất, xem lại vì sao mất điểm','Chơi thử padel: sân kính, bóng bật tường','Nhân vật mới, chơi bằng một ngón, cú đánh đã tay hơn','Hết tiếng bóng nảy dồn sau khi kết thúc điểm']),
'es':('Pickleball en 3D. Juega sin conexión o en línea con un amigo.',['Juega con un dedo: desliza arriba para pegar fuerte, corto para un golpe suave, abajo para un globo','Desliza hacia un lado para apuntar','Tu jugador corre solo hacia la bola, o cambia a botones en Ajustes','Consejos en tus primeros partidos, justo cuando hacen falta'],
'Juega en línea con un amigo: 1 vs 1, dobles como rivales o en equipo','Prueba un partido corto de pádel en una pista de cristal',
['Juega en línea con un amigo: 1 vs 1, como rivales o en equipo','Si tu amigo pierde la conexión, la IA juega hasta que vuelva','Entrenador: elige la mejor jugada y mira qué falló','Prueba el pádel: pista de cristal con rebotes en la pared','Caras nuevas, juego con un dedo y golpes con más fuerza','Sin sonido de botes al terminar el punto']),
'pt':('Pickleball em 3D. Jogue offline ou online com um amigo.',['Jogue com um dedo: deslize para cima para bater forte, curto para um toque leve, para baixo para um lob','Deslize para um lado para mirar','Seu jogador corre sozinho até a bola, ou troque para botões nos Ajustes','Dicas nas primeiras partidas, na hora certa'],
'Jogue online com um amigo: 1 vs 1, duplas como rivais ou no mesmo time','Experimente uma partida curta de padel na quadra de vidro',
['Jogue online com um amigo: 1 vs 1, como rivais ou no mesmo time','Se seu amigo perder a conexão, a IA joga até ele voltar','Treinador: escolha a melhor jogada e veja o que deu errado','Experimente padel: quadra de vidro com rebote na parede','Novos rostos, jogo com um dedo e batidas mais fortes','Sem som de quiques depois do fim do ponto']),
'fr':('Pickleball en 3D. Jouez hors ligne ou en ligne avec un ami.',['Jouez d\'un doigt : glissez vers le haut pour frapper fort, court pour un coup doux, vers le bas pour un lob','Glissez d\'un côté pour viser','Votre joueur court seul vers la balle, ou passez aux boutons dans les réglages','Des conseils au bon moment pendant vos premiers matchs'],
'Jouez en ligne avec un ami : 1 vs 1, double en rivaux ou en équipe','Essayez un court match de padel sur un terrain vitré',
['Jouez en ligne avec un ami : 1 vs 1, en rivaux ou en équipe','Si votre ami perd la connexion, l\'IA joue jusqu\'à son retour','Coach : choisissez le meilleur coup et voyez ce qui a raté','Essayez le padel : terrain vitré, balle qui rebondit sur les parois','Nouveaux visages, jeu à un doigt, frappes plus intenses','Plus de bruit de rebonds après la fin du point']),
'de':('Pickleball in 3D. Spiele offline oder online mit einem Freund.',['Spiele mit einem Finger: nach oben wischen für harte Schläge, kurz für weiche, nach unten für Lobs','Zur Seite wischen, um zu zielen','Dein Spieler läuft von selbst zum Ball, oder wechsle in den Einstellungen zu Tasten','Tipps in den ersten Spielen, genau im richtigen Moment'],
'Online mit einem Freund: 1 vs 1, Doppel als Gegner oder im Team','Probiere ein kurzes Padel-Match auf dem Glasplatz',
['Online mit einem Freund: 1 vs 1, als Gegner oder im Team','Verliert dein Freund die Verbindung, spielt die KI bis zur Rückkehr weiter','Trainer: Wähle den besten Schlag und sieh, was schiefging','Probiere Padel: Glasplatz, der Ball prallt von den Wänden ab','Neue Gesichter, Spielen mit einem Finger, kräftigere Schläge','Kein Aufprallgeräusch mehr nach Punktende']),
'id':('Pickleball 3D. Main offline atau online bersama teman.',['Main dengan satu jari: geser ke atas untuk pukulan keras, pendek untuk pelan, ke bawah untuk lob','Geser ke samping untuk membidik','Pemainmu berlari sendiri ke bola, atau ganti ke tombol di Pengaturan','Tips muncul di laga pertama, tepat saat dibutuhkan'],
'Main online bersama teman: 1 vs 1, ganda sebagai lawan atau satu tim','Coba laga padel singkat di lapangan kaca',
['Main online bersama teman: 1 vs 1, sebagai lawan atau satu tim','Jika koneksi temanmu putus, AI bermain sampai dia kembali','Pelatih: pilih pukulan terbaik, lalu lihat apa yang salah','Coba padel: lapangan kaca, bola memantul dari dinding','Wajah baru, main satu jari, dan pukulan lebih mantap','Tidak ada lagi suara pantulan setelah poin selesai']),
'ja':('3Dピックルボール。オフラインでも、友だちとオンラインでも遊べる。',['指1本でプレイ:上にスワイプで強打、短くでソフト、下でロブ','左右にスワイプしてねらう','移動は自動。設定でボタン操作にも変更可能','最初の試合では、必要なときにヒントを表示'],
'友だちとオンライン対戦:1 vs 1、ダブルスで対戦または協力','ガラスのコートでパデルの短い試合も体験',
['友だちとオンラインで遊べる:1 vs 1、対戦、協力','友だちの接続が切れたら、戻るまでAIが代わりにプレイ','コーチ:最善のショットを選び、ミスの理由を見直せる','パデル体験:壁ではね返るガラスのコート','新しい顔、指1本の操作、打球の迫力アップ','ポイント終了後に続くバウンド音を修正']),
'ko':('3D 피클볼. 오프라인으로, 또는 친구와 온라인으로 즐기세요.',['한 손가락 플레이: 위로 밀면 강타, 짧게 밀면 소프트 샷, 아래로 밀면 로브','좌우로 밀어 방향 선택','선수가 알아서 공으로 달려가며, 설정에서 버튼으로 바꿀 수 있음','첫 경기에서 필요한 순간에 팁 표시'],
'친구와 온라인 플레이: 1 vs 1, 상대 팀 또는 같은 팀 복식','유리 코트에서 짧은 파델 경기 체험',
['친구와 온라인 플레이: 1 vs 1, 상대 팀 또는 같은 팀','친구의 연결이 끊기면 돌아올 때까지 AI가 대신 플레이','코치: 최고의 샷을 고르고 무엇이 잘못됐는지 확인','파델 체험: 공이 벽에 튕기는 유리 코트','새로운 얼굴, 한 손가락 플레이, 더 강한 타구','포인트가 끝난 뒤 이어지던 바운드 소리 제거'])}
    BIG={k:v[3].split('\n') for k,v in V11.items()}   # iPhone đi thẳng từ 1.0 lên 1.2 nên gộp cả phần mới của 1.1
    for k,(sh,easy,on,pad,news) in N25.items():
        v=list(L[k]); v[5]=sh; v[8]=[(v[8][0][0],easy)]+v[8][1:]; L[k]=tuple(v); pr,todo,mine,_=V11[k]; V11[k]=(pr,[on]+todo+[pad],mine,'\n'.join('• '+x for x in news))
    TAG={'en':'en-US','vi':'vi','es':'es-ES','pt':'pt-BR','fr':'fr-FR','de':'de-DE','id':'id','ja':'ja-JP','ko':'ko-KR'}
    open('docs/store/whats_new_2.5.0.txt','w',encoding='utf-8',newline='\n').write('\n'.join(f'<{TAG[k]}>\n{V11[k][3]}\n</{TAG[k]}>' for k in V11)+'\n')
    open('docs/store/whats_new_ios_1.2.0.txt','w',encoding='utf-8',newline='\n').write('\n'.join(f'<{TAG[k]}>\n'+'\n'.join([BIG[k][0],'• '+N25[k][4][0],'• '+N25[k][4][3],*BIG[k][1:-2],'• '+N25[k][4][4]])+f'\n</{TAG[k]}>' for k in V11)+'\n')
# mã gói: tên (<=55) và mô tả (<=200) dán vào Play Console
PACK=[('pack.icefire','Ice and fire','Ice shot and Dragon fire, with all the gear needed to use them. Buy once, keep forever.'),
('pack.magic','Magic tricks','Ghost ball and Copycat balls, with all the gear needed to use them. Buy once, keep forever.'),
('pack.all','Complete set','All four special skills: Ice shot, Dragon fire, Ghost ball and Copycat balls, with all the gear. Buy once, keep forever.')]
if NEXT: PACK[2]=('pack.all','Complete set','All four special skills with all the gear, and no more pop-up ads. Reward videos stay optional. Buy once, keep forever.'); PACK+=[('pack.noads','Remove ads','No more pop-up ads. Reward videos stay optional. Buy once, keep forever.')]
for i,n,d in PACK: chk('*','tên gói',n,55); chk('*','mô tả gói',d,200)
for k,(pr,todo,mine,news) in V11.items():
    v=list(L[k]); v[6]=pr; v[8]=[v[8][0],(v[8][1][0],todo),(v[8][2][0],mine)]; v[9]=GEND[k]; L[k]=tuple(v); chk(k,'có gì mới',news,500)
os.makedirs(DIR,exist_ok=True); chk('*','tên',NAME,30)
for k,(lang,ios,gp,sub,kw,short,promo,intro,secs,end) in L.items():
    chk(k,'phụ đề',sub,30); chk(k,'từ khoá',kw,100); chk(k,'mô tả ngắn',short,80); chk(k,'quảng bá',promo,170)
    d=intro+'\n\n'+'\n\n'.join(h+'\n'+'\n'.join('• '+x for x in b) for h,b in secs)+'\n\n'+end; chk(k,'mô tả',d,4000); assert len(secs)==3
    f=lambda t,s:f'## {t}\n\n```\n{s}\n```\n\n'
    open(f'{DIR}/{k}.md','w',encoding='utf-8',newline='\n').write(f'# {lang}\n\nApp Store: {ios}. Google Play: {gp}.\n\n'+f('Tên (cả hai store)',NAME)+f('Subtitle (App Store)',sub)+f('Keywords (App Store)',kw)+f('Promotional text (App Store)',promo)+f('Short description (Google Play)',short)+f('Description (App Store) và Full description (Google Play)',d)+f('Có gì mới, bản '+('kế tiếp' if NEXT else '1.1')+' (What\'s New và Release notes)',V11[k][3]))
# Gói trên App Store: tên <=30, mô tả <=45. Tên gói và kĩ năng lấy đúng chữ trong game.
ALL4={'en':'All 4 special skills with all their gear','vi':'Đủ 4 kĩ năng đặc biệt, kèm đủ đồ','es':'Los 4 poderes especiales con todo el equipo','pt':'Os 4 poderes especiais com equipamento','fr':'Les 4 pouvoirs spéciaux avec équipement','de':'Alle 4 Spezialfähigkeiten mit Ausrüstung','id':'4 jurus spesial beserta perlengkapannya','ja':'特別なスキル4種と必要な装備のセット','ko':'특별한 기술 4가지와 필요한 장비 모두'}
if NEXT: ALL4={'en':'4 special skills and gear, no pop-up ads','vi':'4 kĩ năng, đủ đồ, hết quảng cáo tự hiện','es':'4 poderes con equipo, sin anuncios solos','pt':'4 poderes, equipamento, sem anúncios auto','fr':'4 pouvoirs, équipement, sans pubs auto','de':'4 Fähigkeiten, Ausrüstung, ohne Autowerbung','id':'4 jurus, perlengkapan, tanpa iklan otomatis','ja':'スキル4種と装備、自動広告なし','ko':'기술 4가지와 장비, 자동 광고 없음'}
NONE={'en':'No pop-up ads. Reward videos stay optional','vi':'Hết quảng cáo tự hiện, video thưởng tuỳ bạn','es':'Sin anuncios solos; videos con premio, aparte','pt':'Sem anúncios automáticos; vídeos opcionais','fr':'Plus de pubs auto ; vidéos bonus au choix','de':'Keine Autowerbung, Bonusvideos freiwillig','id':'Tanpa iklan otomatis; video hadiah opsional','ja':'自動で出る広告なし。ごほうび動画は任意','ko':'자동 광고 없음, 보상 영상은 선택'}
AND={'en':' and ','vi':' và ','es':' y ','pt':' e ','fr':' et ','de':' und ','id':' dan ','ja':'と','ko':', '}
GEAR={'en':', gear included','vi':', kèm đủ đồ','es':', con equipo','pt':' + equipamento','fr':' + équipement','de':', mit Ausrüstung','id':', plus alat','ja':'(装備つき)','ko':', 장비 포함'}
o='# Gói kĩ năng trên App Store\n\nLoại Non-Consumable. Dán tên vào Display Name (tối đa 30 ký tự), mô tả vào Description (tối đa 45). Chỉ bắt buộc English (U.S.), các tiếng khác thêm sau cũng được.\n'
for i,n,a in (('pack.icefire','Ice and fire',('Ice shot','Dragon fire')),('pack.magic','Magic tricks',('Ghost ball','Copycat balls')),('pack.all','Complete set',None))+((('pack.noads','Remove ads',None),) if NEXT else ()):
    o+=f'\n## {i}\n\n| Ngôn ngữ | Display Name | Description |\n|---|---|---|\n'
    for k in L:
        W=dict(x.split('|',1) for x in open(f'Assets/Resources/Lang/{k}.txt',encoding='utf-8').read().splitlines() if '|' in x) if k!='en' else {}
        w=lambda s:W.get(s,s); d=(NONE if i=='pack.noads' else ALL4)[k] if a is None else w(a[0])+AND[k]+(w(a[1]) if k in('en','de','ja','ko') else w(a[1])[0].lower()+w(a[1])[1:])+GEAR[k]
        if k=='en' and a: d=a[0]+' and '+a[1]+', gear included'
        o+=f"| {L[k][0]} | {chk(k,'tên gói App Store',w(n),30)} | {chk(k,'mô tả gói App Store',d,45)} |\n"
open(DIR+'/app_store_packs.md','w',encoding='utf-8',newline='\n').write(o)
print(len(L),'tiếng; quá dài:',bad)
raise SystemExit(bool(bad))
