DROP TABLE IF EXISTS diyaloglar;
DROP TABLE IF EXISTS supheliler;
DROP TABLE IF EXISTS senaryo;

CREATE TABLE senaryo (
senaryo_id SERIAL PRIMARY KEY,
baslik VARCHAR(150),
hikaye_metni TEXT
);

CREATE TABLE supheliler (
supheli_id SERIAL PRIMARY KEY,
ad VARCHAR(50),
unvan VARCHAR(50),
suclu_mu BOOLEAN
);

CREATE TABLE diyaloglar (
diyalog_id SERIAL PRIMARY KEY,
supheli_id INT REFERENCES supheliler(supheli_id),
soru TEXT,
cevap TEXT
);

INSERT INTO senaryo (baslik, hikaye_metni) VALUES (
'VAKA #01: KÖŞKTEKİ GÖLGE (Müfettiş Yasin)',
'Mekân: Yağmurlu bir gecede, ıssız bir köşk. Yağmur saat 21:00''de şiddetle başladı.' || E'\n' ||
'Olay: Arkeolog Prof. Nuri Aksoy, saat 22:00''de çalışma odasında bronz kağıtlığın darbesiyle ölü bulundu. Profesör, müzeye verilecek koleksiyonda sahte parçalar olduğunu fark etmişti.' || E'\n\n' ||
'[OLAY YERİ RAPORU]:' || E'\n' ||
'- Masadaki kırık saat 21:15''te durmuş (Kesin ölüm saati).' || E'\n' ||
'- Küllükte yarım sönmüş bir Küba purosu var.' || E'\n' ||
'- Masada kurşun kalemle daire içine alınmış, üzerinde şirket mührü olan bir sertifika duruyor.' || E'\n' ||
'- Cinayet aleti olan bronz kağıtlıkta hiç mürekkep izi yok.'
);

INSERT INTO supheliler (ad, unvan, suclu_mu) VALUES
('Sıla', 'Asistan', FALSE),
('Betül', 'İş Ortağı', TRUE),
('Ebru', 'Kâhya', FALSE);

INSERT INTO diyaloglar (supheli_id, soru, cevap) VALUES
(1, 'Saat 21:15 civarında neredeydin?', 'Arşiv odasından çıkıp çay mutfağına geçmiştim. Su ısıtıcısının düdüğü çaldığında kâhya Ebru da yanımdaydı.'),
(1, 'Ellerindeki bu mavi mürekkep lekeleri ne?', 'Bütün gece müze koleksiyonunun arşiv etiketlerini mühürledim, elimden çıkmadı.'),
(1, 'Profesör ile iş ortağı Betül''ün arası nasıldı?', 'Son günlerde çok gergindiler. Profesör bazı eserlerin sahte olduğunu söyleyip duruyordu.'),
(2, 'Saat 21:15 civarında neredeydin?', 'Sabahtan beri arka bahçedeydim, hava almak istedim. Çalışma odasına hiç girmedim.'),
(2, 'Bahçedeydin ama ceketin kupkuru ve paçaların tertemiz?', 'Şey... Çardağın altında duruyordum, oraya yağmur yağmıyor! Hem beni sorgulayacağınıza önlüğü kanlı kâhya Ebru''ya bakın!'),
(2, 'Çalışma odasındaki Küba purosu ve mühürlü sertifika hakkında ne diyorsun?', 'Bu köşkte benden başka puro içen yok ama... O puroyu öğleden sonra bırakmış olmalıyım! Sertifika da sadece rutin bir evrak!'),
(3, 'Saat 21:15 civarında neredeydin?', 'Mutfaktaydım Müfettiş Yasin. Tam 21:15''te su ısıtıcısı öttü, asistan Sıla da çay almaya gelmişti, şahidimdir.'),
(3, 'Önlüğündeki bu kırmızı leke nedir?', 'Aman efendim o kan değil! Az önce mutfak tezgâhında kavanozu devirdim, vişne reçeli döküldü. Gidip bakabilirsiniz, kavanoz hâlâ açık.'),
(3, 'Köşkte kimler puro içer?', 'Sadece Betül Hanım içer efendim. Başka kimse ağzına sürmez.');

SELECT * FROM supheliler;