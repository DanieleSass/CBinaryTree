using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBinaryTreeLibrary
{
    public interface IMetodiBinaryTree<T>
    {
        void Inserisci(T valore);
        public CNodo<T> InserisciConPadre(CNodo<T> valorePadre, T valoreDaInserire);   //lo inserisce come figlio del nodo che ha T

        //AGGIUNGI NODO

        T Rimuovi();
        void Clear();
        bool IsEmpty();
        T[] toArray();
        int indexOf(T valore);

        int GetNumeroNodi();
        int GetNumeroNodi(CNodo<T> nodo);    //tutti i nodi a partire dal nodo o dalla radice se si passa null
        int GetGrado(CNodo<T> nodo);
        CNodo<T> GetPadre(CNodo<T> nodo);
        (CNodo<T> figlioSX, CNodo<T> figlioDX) GetFigli(CNodo<T> nodo);
        CNodo<T> AggiungiSottoAlbero(CBinaryTree<T> albero, CNodo<T> nodo);
        CBinaryTree<T> RimuoviSottoAlbero(CNodo<T> nodo);

        string ToString();
    }
}
