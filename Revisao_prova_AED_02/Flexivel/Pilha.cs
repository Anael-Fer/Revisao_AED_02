using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Proxies;
using System.Text;
using System.Threading.Tasks;

namespace Flexivel
{
    class Pilha
    {
        private Celula topo;

        public Pilha()
        {
            topo = null;
        }

       public void Inserir(int x)
        {
            // cria nova célula com valor x
            Celula temp = new Celula(x);

            // // nova célula aponta pro antigo topo
            temp.Prox = topo;

            // agora o topo é a nova célula
            topo = temp;
        }

        public int Remover()
        {
            // verifica pilha vazia (pop inválido).
            if (topo == null)
                throw new Exception("Erro");

            // guarda valor do topo
            int elemento = topo.Elemento;

            // topo "sobe" (aponta pro próximo)
            topo = topo.Prox;

            // retorna valor desempilhado.
            return elemento;
        }
        public void Mostrar()
        {
            Console.Write("[ ");
            for (Celula i = topo; i != null; i = i.Prox)
            {
                Console.Write(i.Elemento + " ");
            }
            Console.WriteLine("]");
        }

    }
}
