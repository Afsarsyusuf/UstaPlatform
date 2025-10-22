// See https://aka.ms/new-console-template for more information

using UstaPlatform.Domain;
using UstaPlatform.PricingEngine;

Console.Title = "UstaPlatform - Şehrin Uzmanlık Platformu";
Console.WriteLine("UstaPlatform Uygulaması Başlatılıyor...");

// 1. Eklenti (Plug-in) klasörünün yolunu belirle
var calismaDizini = AppDomain.CurrentDomain.BaseDirectory;
var eklentiKlasoru = Path.Combine(calismaDizini, "plugins");
if (!Directory.Exists(eklentiKlasoru)) Directory.CreateDirectory(eklentiKlasoru);
Console.WriteLine($"Eklenti kuralları bu klasörden okunacak: {eklentiKlasoru}");
Console.WriteLine("\n");
Console.WriteLine("Senaryoyu çalıştırmak için bir tuşa basın...");
Console.ReadKey();

// 2. Temel verileri oluştur 
var vatandas = new Vatandas { Id = 1, AdSoyad = "Ahmet Yılmaz" };
var usta = new Usta { Id = 101, AdSoyad = "Mehmet Usta", UzmanlikAlani = "Tesisat", Puan = 4.8 };
var talep = new Talep
{
    Id = 1001,
    TalepEden = vatandas,
    IsTanimi = "Mutfak lavabosu sızdırıyor.",
    KayitZamani = DateTime.Now // init-only
};

var isEmri = new IsEmri
{
    Id = 5001, // init-only
    IlgiliTalep = talep,
    AtanmisUsta = usta,
    TemelFiyat = 200.0m,
    PlanlananTarih = DateOnly.FromDateTime(DateTime.Now),
    Konum = (15, 42)
};

// 3. Fiyatlama Motorunu eklenti klasörüyle başlat
var fiyatMotoru = new FiyatlamaMotoru(eklentiKlasoru);
fiyatMotoru.FiyatHesapla(isEmri);

// 4. Usta'nın Çizelgesini ve Rotasını yönet 
var ustaCizelgesi = new Cizelge();
ustaCizelgesi.IsEmriEkle(isEmri);

var bugununTarihi = DateOnly.FromDateTime(DateTime.Now);
Console.WriteLine($"\n Usta Takvim Kontrolü ({bugununTarihi}) ");
var bugununIsleri = ustaCizelgesi[bugununTarihi]; // Indexer kullanımı
Console.WriteLine($"'{usta.AdSoyad}' için bugün {bugununIsleri.Count} adet iş emri var.");
foreach (var isler in bugununIsleri)
{
    Console.WriteLine($" - İş: {isler.IlgiliTalep.IsTanimi}, Müşteri: {isler.IlgiliTalep.TalepEden.AdSoyad}");
}


var ustaRotasi = new Rota { { 10, 20 }, { isEmri.Konum.X, isEmri.Konum.Y }, { 50, 60 } };
Console.WriteLine("\n  Ustanın Günlük Rotası ");
int durakNo = 1;
foreach (var durak in ustaRotasi) // IEnumerable kullanımı
{
    Console.WriteLine($" Durak {durakNo++}: Konum({durak.X}, {durak.Y})");
}

Console.WriteLine("\n\nUygulama bitti. Çıkmak için bir tuşa basın.");
Console.ReadKey();
