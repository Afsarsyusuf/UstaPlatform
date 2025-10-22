using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Cizelge
    {
        private readonly Dictionary<DateOnly, List<IsEmri>> _gunlukIsler = new();

        public List<IsEmri> this[DateOnly gun]
        {
            get
            {
                if (!_gunlukIsler.ContainsKey(gun))
                {
                    _gunlukIsler[gun] = new List<IsEmri>();
                }
                return _gunlukIsler[gun];
            }
        }

        public void IsEmriEkle(IsEmri isEmri)
        {
            this[isEmri.PlanlananTarih].Add(isEmri);
        }
    }
}
