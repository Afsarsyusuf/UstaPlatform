using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Rota : IEnumerable<(int X, int Y)>
    {
        private readonly List<(int X, int Y)> _duraklar = new();
        public void Add(int X, int Y) => _duraklar.Add((X, Y));
        public IEnumerator<(int X, int Y)> GetEnumerator() => _duraklar.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
