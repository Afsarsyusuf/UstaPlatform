using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class IsEmri
    {
        public int Id { get; init; }
        public Talep? IlgiliTalep { get; set; }
        public Usta? AtanmisUsta { get; set; }
        public decimal TemelFiyat { get; set; }
        public decimal NihaiFiyat { get; set; }
        public DateOnly PlanlananTarih { get; set; }
        public (int X, int Y) Konum { get; set; }
    }
}
