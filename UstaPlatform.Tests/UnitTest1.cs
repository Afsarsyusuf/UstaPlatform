using Xunit;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain;

namespace UstaPlatform.Tests
{
    public class SabitFiyatEklemeKurali : IPricingRule
    {
        public string KuralAdi => "Test Kuralý (+25 TL)";
        public decimal Hesapla(decimal mevcutFiyat) => mevcutFiyat + 25m;
    }

    
    public class YuzdeselFiyatArtisKurali : IPricingRule
    {
        public string KuralAdi => "Test Kuralý (+%10)";
        public decimal Hesapla(decimal mevcutFiyat) => mevcutFiyat * 1.10m;
    }


    public class PlatformTests 
    {
        // TEST 1: Schedule (Çizelge) Dizinleyicisi
        [Fact]
        public void Schedule_IsEmriEklendiginde_DizinleyiciDogruGunuGetirmeli()
        {
            var testTarihi = new DateOnly(2025, 10, 21);
            var isEmri = new IsEmri { Id = 101, PlanlananTarih = testTarihi };
            var cizelge = new Cizelge();

            cizelge.IsEmriEkle(isEmri);
            var gununIsleri = cizelge[testTarihi]; 

            Assert.NotNull(gununIsleri);           
            Assert.Single(gununIsleri);             
            Assert.Equal(101, gununIsleri[0].Id); 
        }

        [Fact]
        public void PricingEngine_BirdenFazlaKural_FiyatiDogruHesaplamali()
        {
            var isEmri = new IsEmri { TemelFiyat = 100.0m };
            var kural1 = new SabitFiyatEklemeKurali();      
            var kural2 = new YuzdeselFiyatArtisKurali(); 

            decimal araToplam = kural1.Hesapla(isEmri.TemelFiyat); 
            decimal nihaiFiyat = kural2.Hesapla(araToplam);      


            Assert.Equal(137.5m, nihaiFiyat);
        }
    }
}   