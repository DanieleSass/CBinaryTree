using CQueueLibrary;
using CStackLibrary;
using System.Data;
using System.Xml.Linq;

namespace CBinaryTreeLibrary
{
    public class CBinaryTree<T> : IMetodiBinaryTree<T>
    {
        protected CNodo<T> radice { get; set; }    //per poterla usare all' esterno

        public CBinaryTree()
        {
            radice = null;
        }
        public CBinaryTree(CNodo<T> raice)
        {
            radice = raice;
        }

        public void Inserisci(T nuovoValore)
        {
            CNodo<T> nuovoNodo = new CNodo<T>(nuovoValore);
            if(radice == null)
            {
                radice = nuovoNodo;
                return;
            }
            else
            {
                CNodo<T> temp;
                CQueue<CNodo<T>> coda = new();
                coda.Enqueue(radice);

                while (!coda.IsEmpty())
                {
                    temp = coda.Dequeue();

                    if (temp.figlioSinistro == null)
                    {
                        temp.figlioSinistro = nuovoNodo;
                        return;
                    }
                    else
                    {
                        coda.Enqueue(temp.figlioSinistro);
                    }
                    if(temp.figlioDestro == null)
                    {
                        temp.figlioDestro = nuovoNodo;
                        return;
                    }
                    else
                    {
                        coda.Enqueue(temp.figlioDestro);
                    }

                }
            }
        }

        public CNodo<T> InserisciConPadre(CNodo<T> valorePadre, T valoreDaInserire)
        {
            CNodo<T> nodoDaAggiungere = new CNodo<T>(valoreDaInserire);
            if (radice == null)
            {
                radice = nodoDaAggiungere;
                return nodoDaAggiungere;
            }
                
            CNodo<T> temp = null;
            CQueue<CNodo<T>> coda = new();
            coda.Enqueue(radice);
            while (!coda.IsEmpty())
            {
                temp = coda.Dequeue();
                if(temp.CompareTo(valorePadre) == 0)
                {
                    if(temp.figlioSinistro == null)
                    {
                        temp.figlioSinistro = nodoDaAggiungere;
                        return temp.figlioSinistro;
                    }                
                    else if (temp.figlioDestro == null)
                    {
                        temp.figlioDestro = nodoDaAggiungere;
                        return temp.figlioDestro;
                    }                
                    else
                    {
                        throw new Exception("Il padre ha già entrambi i figli");
                    }
                }
                if(temp.figlioSinistro != null)
                {
                    coda.Enqueue(temp.figlioSinistro);
                }
                if(temp.figlioDestro != null)
                {
                    coda.Enqueue(temp.figlioDestro);
                }
            }
            throw new Exception("Padre non trovato");
        }
        public T Rimuovi()
        {
            if (radice == null)
                throw new InvalidOperationException("Albero vuoto");

            CNodo<T> ultimoNodo = ScorriAlberoConQueue();
            if (ultimoNodo == null)
            {
                throw new Exception("Errore rimozione nodo");
            }

            if (ultimoNodo == radice)
            {
                T valoreDaReturnare = radice.value;
                radice = null;
                return valoreDaReturnare;
            }
            else
            {
                CNodo<T> padre = TrovaPadreRicorisvo(radice,ultimoNodo);
                if (padre == null)
                {
                    throw new Exception("Padre non trovato");
                }
                if(padre.figlioDestro != null && padre.figlioDestro == ultimoNodo)
                {
                    padre.figlioDestro = null;
                    
                }
                else if(padre.figlioSinistro != null && padre.figlioSinistro == ultimoNodo)
                {
                    padre.figlioSinistro = null;
                }
                return ultimoNodo.value;
            }

        }
        public void Clear()
        {
            radice = null;  //rimuove logicamente
        }
        public bool IsEmpty()
        {
            return (radice == null);
        }

        public T[] toArray()
        {

            if (radice == null)
            {
                return new T[0];
            }

            T[] array = new T[GetNumeroNodi(radice)];

            //si può fare anche con lista e dopo fare il .toList();
            CQueue<CNodo<T>> coda = new CQueue<CNodo<T>>();

            coda.Enqueue(radice);
            CNodo<T> temp;
            int index = 0;
            while (coda.Count() > 0)
            {
                temp = coda.Dequeue();
                array[index++] = temp.value;

                if (temp.figlioSinistro != null)
                {
                    coda.Enqueue(temp.figlioSinistro);
                }
                if (temp.figlioDestro != null)
                {
                    coda.Enqueue(temp.figlioDestro);
                }
            }

            return array;
        }

        public int indexOf(T valore)
        {
            if(radice == null)
            {
                throw new Exception("Albero vuoto");
            }
            CQueue<CNodo<T>> coda = new CQueue<CNodo<T>>();
            coda.Enqueue(radice);
            CNodo<T> temp;
            int index = 0;
            while (coda.Count() > 0)
            {
                temp = coda.Dequeue();

                if (temp.value.Equals(valore))
                {
                    return index;
                }

                index++;

                if (temp.figlioSinistro != null)
                {
                    coda.Enqueue(temp.figlioSinistro);
                }
                if (temp.figlioDestro != null)
                {
                    coda.Enqueue(temp.figlioDestro);
                }
            }
            return -1;  //elemento non trovato
        }

        public int GetNumeroNodi()
        {
            return GetNumeroNodi(radice);
        }

        public int GetNumeroNodi(CNodo<T> nodo)
        //public int GetNumeroNodi(CNodo<T> nodo = radice)
        {
            if (nodo == null)
                return 0;
            return 1 + GetNumeroNodi(nodo.figlioSinistro) + GetNumeroNodi(nodo.figlioDestro);
        }
        public int GetGrado(CNodo<T> nodo)   //numero dei figli del nodo 
        {
            if (nodo == null)
                throw new Exception("Nodo null");
            int grado = 0;
            if (nodo.figlioSinistro != null)
            {
                grado++;
            }
            if(nodo.figlioDestro != null)
            {
                grado++;
            }
            
            return grado;
        }
        public CNodo<T> GetPadre(CNodo<T> nodo)
        {
            if(nodo == radice)
            {
                return null;
            }

            return TrovaPadreRicorisvo(radice, nodo);
        }
        public (CNodo<T> figlioSX, CNodo<T> figlioDX) GetFigli(CNodo<T> nodo)
        {
            if (nodo == null)
                throw new Exception("Nodo null");
            CNodo<T> fx = nodo.figlioSinistro;
            CNodo<T> dx = nodo.figlioDestro;
            return (fx, dx);
        }
        public CNodo<T> AggiungiSottoAlbero(CBinaryTree<T> albero, CNodo<T> nodo)
        {
            if (nodo == null)
                throw new Exception("Nodo null");
            if (albero.radice == null)
                throw new Exception("Albero vuoto");

            if(nodo.figlioSinistro == null)
            {
                nodo.figlioSinistro = albero.radice;
                
            }
            else if (nodo.figlioDestro == null)
            {
                nodo.figlioDestro = albero.radice;
            }
            else
            {
                throw new Exception("Il nodo ha già entrambi i figli");
            }

            return nodo;
        }
        public CBinaryTree<T> RimuoviSottoAlbero(CNodo<T> nodo)
        {
            if(nodo == null)
            {
                throw new Exception("Nodo null");
            }

            CBinaryTree<T> sottoAlbero = new CBinaryTree<T>();
            sottoAlbero.radice = nodo;

            if (nodo == radice)
            {
                radice = null;
                return sottoAlbero;
            }

            CNodo<T> padre = TrovaPadreRicorisvo(radice, nodo);

            if (padre == null)
                throw new Exception("Padre non trovato");

            if (padre.figlioSinistro == nodo)
                padre.figlioSinistro = null;    //spezza il collegamento logicamente
            else
                padre.figlioDestro = null;

            return sottoAlbero;
        }

        public override string ToString()
        {
            T[] array = toArray();
            string testo = "";
            foreach(T t in array)
            {
                testo += t.ToString()+" ";
            }
            return testo;
        }




        //FUNZIONE DI APPOGGIO PER SCORRERE PER INSERIRE O TOGLIERE ALLA FINE
        private CNodo<T> ScorriAlberoConQueue()
        {
            if (radice == null)
                return null;
            CQueue<CNodo<T>> codaDiAppoggio = new();
            CNodo<T> temp=null;
            codaDiAppoggio.Enqueue(radice);

            while (!codaDiAppoggio.IsEmpty())
            {
                temp = codaDiAppoggio.Dequeue();
                if (temp.figlioSinistro != null)
                {
                    codaDiAppoggio.Enqueue(temp.figlioSinistro);
                }
                if (temp.figlioDestro != null)
                {
                    codaDiAppoggio.Enqueue(temp.figlioDestro);
                }

            }
            return temp;
        }

        private CNodo<T> TrovaPadreRicorisvo(CNodo<T> attuale, CNodo<T> nodoDaCercare)
        {
            if (attuale == null)    //siamo in fondo a un ramo senza aver trovato il padre
                return null;

            //controlla se è il padre
            if((attuale.figlioDestro!=null && attuale.figlioDestro.CompareTo(nodoDaCercare) == 0) || (attuale.figlioSinistro!= null && attuale.figlioSinistro.CompareTo(nodoDaCercare)==0))
            {
                return attuale; //caso base p questo il nodo da trovare
            }

            //passo ricorsivo
            CNodo<T> nodoSx = TrovaPadreRicorisvo(attuale.figlioSinistro, nodoDaCercare);
            if (nodoSx != null)
            {
                return nodoSx;
            }
            //nodoSx==null
            CNodo<T> nodoDx = TrovaPadreRicorisvo(attuale.figlioDestro, nodoDaCercare);
            return nodoDx;
        }
    }
}
