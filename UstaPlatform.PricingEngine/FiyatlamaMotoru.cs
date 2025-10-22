using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain;


namespace UstaPlatform.PricingEngine
{
    public class FiyatlamaMotoru
    {
        private readonly List<IPricingRule> _kurallar = new();

        public FiyatlamaMotoru(string kuralKlasoruYolu)
        {
            if (string.IsNullOrEmpty(kuralKlasoruYolu)) throw new ArgumentNullException(nameof(kuralKlasoruYolu));
            EklentileriYukle(kuralKlasoruYolu);
        }

        private void EklentileriYukle(string klasorYolu)
        {
            if (!Directory.Exists(klasorYolu)) return;

            var kuralDllDosyalari = Directory.GetFiles(klasorYolu, "*.dll");

            foreach (var dosya in kuralDllDosyalari)
            {
                var assembly = Assembly.LoadFrom(dosya);
                var kuralTipleri = assembly.GetTypes().Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface);

                foreach (var tip in kuralTipleri)
                {
                    if (Activator.CreateInstance(tip) is IPricingRule kural)
                    {
                        _kurallar.Add(kural);
                    }
                }
            }
        }

        public decimal FiyatHesapla(IsEmri isEmri)
        {
            decimal hesaplananFiyat = isEmri.TemelFiyat;
            
            Console.WriteLine($"\n--- Fiyatlandırma Başladı: Temel Ücret -> {hesaplananFiyat.ToString("")} TL");

            foreach (var kural in _kurallar)
            {
                decimal oncekiFiyat = hesaplananFiyat;
                hesaplananFiyat = kural.Hesapla(hesaplananFiyat);
                Console.WriteLine($"  - Kural '{kural.KuralAdi}' uygulandı. Fiyat değişimi: {oncekiFiyat.ToString("")} TL -> {hesaplananFiyat.ToString("")} TL");
            }

            isEmri.NihaiFiyat = hesaplananFiyat;
            Console.WriteLine($"--- Fiyatlandırma Bitti: Nihai Ücret -> {isEmri.NihaiFiyat.ToString("")} TL");
            return isEmri.NihaiFiyat;
        }
    }
}
