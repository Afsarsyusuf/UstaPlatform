using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Usta
    {
        public int Id { get; init; }
        public string AdSoyad { get; set; }
        public string UzmanlikAlani { get; set; }
        public double Puan { get; set; }
    }
}
