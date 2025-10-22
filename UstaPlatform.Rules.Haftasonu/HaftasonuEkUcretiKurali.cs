using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Abstractions;

namespace UstaPlatform.Rules.Haftasonu
{
        public class HaftasonuEkUcretiKurali : IPricingRule
        {
            public string KuralAdi => "Hafta Sonu Ek Ücreti (%20)";
            public decimal Hesapla(decimal mevcutFiyat)
            {
                var bugun = DayOfWeek.Saturday;
                if (bugun == DayOfWeek.Saturday || bugun == DayOfWeek.Sunday)
                {
                    return mevcutFiyat * 1.20m;
                }
                return mevcutFiyat;
            }
        }
}
