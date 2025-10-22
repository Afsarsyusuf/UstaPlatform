using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Abstractions
{
    public interface IPricingRule
    {
        string KuralAdi { get; }
        decimal Hesapla(decimal mevcutFiyat);
    }
}
