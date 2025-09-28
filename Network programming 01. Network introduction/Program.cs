 Şəbəkə Proqramlaşdırma Modelləri

Şəbəkə proqramlaşdırma modelləri — məlumatların şəbəkə üzərindən necə ötürüləcəyini, idarə olunacağını və hansı qaydalarla işləyəcəyini müəyyənləşdirən prinsiplər toplusudur. Onlar həm protokolların, həm də müxtəlif istehsalçı cihazların bir-birini başa düşməsi üçün “ümumi dil” rolunu oynayır.

Əsas məqsədləri:
	•	Verilənləri hissələrə bölmək və idarə etmək (hər təbəqə öz işini görür).
	•	Şəbəkə istehsalçıları (Cisco, HP, Microsoft və s.) üçün vahid standart yaratmaq.
	•	Problemlərin harda yarandığını tapmaq üçün “bələdçi xəritə” rolunu oynamaq.

⸻

OSI Modeli

OSI (Open Systems Interconnection) – şəbəkə əlaqələrini 7 ayrı qat üzrə izah edən nəzəri modeldir.
	1.	Physical Layer (Fiziki qat) – kabel, elektrik siqnalı, optik lif, switch kimi tam fiziki elementləri idarə edir.
	2.	Data Link Layer (Əlaqə qatı) – səhv aşkarlanması və MAC ünvanı ilə tanınmanı təmin edir. Burada NIC (Network Interface Card) işləyir. Hər kartın unikal MAC ünvanı olur:
	•	İlk 24 bit – istehsalçı kodu
	•	Sonrakı 24 bit – cihazın özünə aid kod
	3.	Network Layer (Şəbəkə qatı) – məlumat paketlərinin ünvanlanması və marşrutlaşdırılması. Burada IP ünvanı və routerlər işə düşür. Məsələn: 127.0.0.1.
	4.	Transport Layer (Nəqliyyat qatı) – etibarlı ötürmə və axın nəzarəti. Burada:
	•	TCP – ardıcıllıq və dəqiqlik (məsələn, veb səhifələr)
	•	UDP – sürət, amma zəif etibarlılıq (video, oyunlar)
	5.	Session Layer (Sessiya qatı) – əlaqə yaradıb, idarə edib, qapatmaq.
	6.	Presentation Layer (Təqdimat qatı) – şifrələmə, sıxılma, formatlama. (Məsələn, SSL/TLS).
	7.	Application Layer (Tətbiq qatı) – istifadəçinin gördüyü səviyyə: HTTP, FTP, SMTP və s.

⸻

TCP/IP Modeli

TCP/IP (Transmission Control Protocol / Internet Protocol) – praktik olaraq internetdə istifadə olunan əsas modeldir. OSI-dən fərqli olaraq sadəcə 4 qat var:
	1.	Network Interface – fiziki əlaqə və siqnallar
	2.	Internet Layer – ünvanlama və marşrutlaşdırma (IP)
	3.	Transport Layer – TCP və UDP protokolları
	4.	Application Layer – HTTP, FTP, SMTP və digər xidmətlər

⸻

Şəbəkə Protokolları

Protokol – kompüterlərin şəbəkədə ünsiyyət üçün istifadə etdiyi “ortaq dil”dir.
	•	FTP – fayl köçürmək üçün. Təhlükəsizlik zəifdir.
	•	SMTP – e-mail göndərmək üçün. Qəbul funksiyası yoxdur.
	•	POP3 – mail serverdən mesajı yükləyir, çox vaxt silinir.
	•	IMAP – server üzərində maili idarə etmək, sinxron qalır.
	•	HTTP – veb səhifələrin əsas protokolu.
	•	HTTPS – şifrələnmiş HTTP, təhlükəsiz giriş üçün.
	•	RDP – Microsoft-un uzaq masaüstü protokolu.

⸻

Portlar

Port – IP ünvan daxilində tətbiqlərin istifadə etdiyi “qapı”dır. Ev ünvanı = IP, otaq = Port.

Nümunə:
	•	192.168.1.10:80 → HTTP xidməti
	•	192.168.1.10:3389 → RDP xidməti

Port növləri:
	1.	Well-known (0–1023) – sabit protokollar üçün
	2.	Registered (1024–49151) – proqram və xidmətlər üçün
	3.	Dynamic (49152–65535) – müvəqqəti əlaqələr üçün

Məşhur portlar:
	•	FTP → 20/21
	•	SMTP → 25, 465, 587
	•	POP3 → 110, 995
	•	IMAP → 143, 993
	•	HTTP → 80
	•	HTTPS → 443
	•	RDP → 3389

⸻

IP Ünvanlar

IP (Internet Protocol) – şəbəkədə hər cihazın unikal ünvanıdır. İstifadəsi:
	1.	Ünvanlama (Adressing)
	2.	Marşrutlaşdırma (Routing)
	3.	Tanıma (Identification)

IPv4
	•	32 bit → təxminən 4.3 milyard ünvan
	•	Yazılış: 127.0.0.1
	•	Problem: ünvanlar çatışmazlığı

IPv6
	•	128 bit → demək olar sonsuz sayda ünvan
	•	Yazılış: 2001:0db8:85a2:0001:0001:8a2e:0371:7121
	•	Üstünlüklər:
	•	Daha sürətli yönləndirmə
	•	Daxili IPsec dəstəyi
	•	Mobil şəbəkələr üçün uyğun
	•	Genişlənən yeni standart


