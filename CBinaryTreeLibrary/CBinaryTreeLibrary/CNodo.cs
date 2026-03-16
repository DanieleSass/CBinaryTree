using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CBinaryTreeLibrary
{
    public class CNodo<T> : IComparable<CNodo<T>>
    {
        public T value { get; set; }
        public CNodo<T> figlioSinistro { get; set; }
        public CNodo<T> figlioDestro { get; set; }

        public CNodo(T valore)
        {
            value = valore;
            figlioDestro = null;
            figlioSinistro = null;
        }

        public int CompareTo(CNodo<T> other)
        {
            int risultato;
            risultato = Comparer<T>.Default.Compare(value, other.value);
            return risultato;
        }
    }
}
