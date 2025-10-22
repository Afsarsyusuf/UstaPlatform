using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Abstractions;

namespace UstaPlatform.Rules.SadakatIndirimi
{
    public class SadakatIndirimKurali : IPricingRule
    {
        public string KuralAdi => "Sadakat İndirimi (-15 TL)";
        public decimal Hesapla(decimal mevcutFiyat)
        {
            return mevcutFiyat - 15.0m;
        }
    }
}
