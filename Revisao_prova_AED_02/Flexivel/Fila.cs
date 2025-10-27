using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flexivel
{
    class Fila
    {
        private Celula primeiro, ultimo;

        public Fila()
        {
            primeiro = new Celula();
            ultimo = primeiro;
        }

        public void Inserir(int x)
        {
            // liga o novo elemento no fim
            ultimo = new Celula(x);

            // atualiza o ponteiro 'ultimo'
            ultimo = ultimo.Prox;
        }

        public int Remover()
        {

            // fila vazia.
            if (primeiro == ultimo)
                throw new Exception("Erro!");

            // pula o nó cabeça pro próximo
            primeiro = primeiro.Prox;

            // pega valor a ser removido.
            int elemento = primeiro.Elemento;

            return elemento;
        }


        public void Mostrar()
        {
            Console.Write("[");

            for(Celula i = primeiro.Prox; i != null; i = i.Prox)
            {
                Console.WriteLine(i.Elemento + " ");
            }
            Console.WriteLine("]");
        }

    }
}
