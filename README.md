Proje: UstaPlatform - Þehrin Uzmanlýk Platformu

Bu proje, Nesne Yönelimli Programlama ve Ýleri C# dersi kapsamýnda, Arcadia þehrindeki uzmanlarla vatandaþlarý buluþturan dinamik ve geniþletilebilir bir platform olarak geliþtirilmiþtir.
Projenin ana odaðý, SOLID prensiplerine uygun bir Plug-in (Eklenti) Mimarisi kurmaktýr.

Çalýþma Prensibi
Proje derlendikten sonra, ana uygulamanýn (UstaPlatform.App.exe) bulunduðu klasörde plugins adýnda bir klasör oluþturulur.
Fiyatlandýrmayý etkileyecek olan kurallarýn .dll dosyalarý bu klasörün içine atýlýr. Program çalýþtýðýnda, plugins klasöründeki tüm kurallarý otomatik olarak bularak hesaplama yapar.

Tasarým Mimarim
Projenin mimarisi, kod deðiþikliði yapmadan sisteme yeni özellikler eklemeyi saðlayan Açýk/Kapalý Prensibi üzerine kurulmuþtur.

Plug-in Mimarisi
Bu dinamik yapý þu þekilde çalýþýr:

IPricingRule Arayüzü: Tüm fiyat kurallarýnýn uymasý gereken ortak bir "sözleþme" tanýmlandý. Her kural bu arayüzü uygulamak zorundadýr.

Baðýmsýz Kural DLL'leri: Her fiyat kuralý (HaftasonuEkUcreti, SadakatIndirimi vb.) kendi projesinde geliþtirilerek baðýmsýz birer .dll dosyasý oluþturur.

FiyatlamaMotoru (PricingEngine): Ana motor, baþlangýçta plugins klasörünü C# Reflection teknolojisi ile tarar. IPricingRule arayüzünü uygulayan tüm sýnýflarý bulur, listesine ekler ve fiyat hesaplamasý sýrasýnda bu listedeki bütün kurallarý sýrayla çalýþtýrýr.

Bu tasarým sayesinde, ana programa hiç dokunmadan, sadece klasöre yeni bir .dll dosyasý atarak sistemin davranýþýný geniþletmek mümkün olmaktadýr.