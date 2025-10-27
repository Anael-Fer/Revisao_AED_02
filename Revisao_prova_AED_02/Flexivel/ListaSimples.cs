using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flexivel
{
    class ListaSimples
    {
        private int n;
        private Celula primeiro, ultimo;
        public ListaSimples()
        {
            primeiro = new Celula();
            ultimo = primeiro;
            int n;
        }

        public void InserirInicio(int x)
        {
            //// cria nova célula
            Celula temp = new Celula(x);

            //  nova aponta pro primeiro real
            temp.Prox = primeiro.Prox;

            // Prox recebendo o valor da temporaria
            primeiro.Prox = temp;

            if (primeiro == ultimo)
                ultimo = temp;
        }

        public int RemoverFim()
        {

            // Exceção caso lista esteja vazia
            if (primeiro == ultimo)
                throw new Exception("Erro!");

            // Variavel para percorrer lista
            Celula i;

            // i percorre lista até uma posição antes da ultima
            for (i = primeiro; i.Prox != ultimo; i = i.Prox);
            
            // Variavel para pegar o ultimo elemento da lista
            int elemento = ultimo.Elemento;

            // Ultimo retrocede uma casa na fila
            ultimo = i;

            //ultimo desliga sua conexão com celula sucessora
            ultimo.Prox = null;

            return elemento;
        }

        public void Inserir(int x, int pos)
        {
            if(pos < 0 || pos > n)
            {
                throw new Exception("Erro!");
            }
            else if(pos == 0)
            {
                InserirInicio(x);
            }
            else if(pos == n)
            {
                //InserirFim(x);
            }
            else
            {
                Celula i = primeiro;

                for (int j = 0; j < pos; j++, i = i.Prox);

                Celula temp = new Celula(x);
                temp.Prox = i.Prox;
                i.Prox = temp;
            }
        }

        public int Remover(int pos)
        {
            int elemento = 0;
            if(pos < 0 || pos > n)
            {
                throw new Exception("Erro!");
            }
            else if(pos == 0)
            {
                //elemento = RemoverInicio();
            }
            else if(pos == n - 1)
            {
                elemento = RemoverFim();
            }
            else
            {
                Celula i = primeiro;

                for (int j = 0; j < pos; j++, i = i.Prox);

                Celula temp = i.Prox;
                elemento = temp.Elemento;
                i.Prox = temp.Prox;

            }
            return elemento;
        }

    }
}
