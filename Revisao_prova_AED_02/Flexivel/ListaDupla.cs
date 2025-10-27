using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Flexivel
{
    class ListaDupla
    {
        private CelulaDupla primeiro, ultimo;
        public ListaDupla()
        {
            primeiro = new CelulaDupla();
            ultimo = primeiro;
        }

        public void InserirInicio(int x)
        {
            CelulaDupla temp = new CelulaDupla(x); // Declaração de Classe nova
            temp.Ant = primeiro; // temp.Ant novo
            temp.Prox = primeiro.Prox;
            primeiro.Prox = temp;

            if (primeiro == ultimo)
            {
                ultimo = temp;
            }
            else
            {
                temp.Prox.Ant = temp; // temp.Prox.Ant novo
            }
        }

        public void InserirFim(int x)
        {
            ultimo.Prox = new CelulaDupla(x); // Declaração de Classe nova
            ultimo.Prox.Ant = ultimo; // ultimo.Prox.Ant novo
            ultimo = ultimo.Prox;
        }

        public int RemoverInicio()
        {
            if (primeiro == ultimo)
                throw new Exception("Erro!");

            primeiro = primeiro.Prox;
            int elemento = primeiro.Elemento;
            primeiro.Ant = null; // primeiro.Ant = null novo
            return elemento;
        }

        public int RemoverFim()
        {
            if (primeiro == ultimo)
                throw new Exception("Erro!");

            //Sem for

            int elemento = ultimo.Elemento;
            ultimo = ultimo.Ant; //ultimo.Ant novo
            ultimo.Prox = null;
            return elemento;
        }

        public void Inserir(int x, int pos)
        {
            if (pos < 0 || pos > n)
            {
                throw new Exception("Erro!");
            }
            else if (pos == 0)
            {
                InserirInicio(x);
            }
            else if (pos == n)
            {
                //InserirFim(x);
            }
            else
            {
                CelulaDupla i = primeiro;

                for (int j = 0; j < pos; j++, i = i.Prox) ;

                CelulaDupla temp = new CelulaDupla(x);
                temp.Ant = i; // temp.Ant = i novo
                temp.Prox = i.Prox;
                i.Prox = temp;
                temp.Prox.Ant = temp; // temp.Prox.Ant = temp novo

            }

        }

        public int Remover(int pos)
        {
            int elemento = 0;
            if (pos < 0 || pos > n)
            {
                throw new Exception("Erro!");
            }
            else if (pos == 0)
            {
                //elemento = RemoverInicio();
            }
            else if (pos == n - 1)
            {
                elemento = RemoverFim();
            }
            else
            {
                CelulaDupla i = primeiro.Prox;

                for (int j = 0; j < pos; j++, i = i.Prox) ;

                CelulaDupla temp = i.Prox; //temp = i.Prox novo
                elemento = temp.Elemento; // elemento = temp.Elemento novo
                i.Prox = temp.Prox; // i.Prox = temp.Prox novo

            }
            return elemento;
        }

    }
}   

