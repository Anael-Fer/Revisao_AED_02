using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilha_Linear
{

    class Pilha
    {
        int[] array;
        int n;
        Pilha(int tamanho)
        {
            array = new int[tamanho];
            n = 0;
        }

        public void inserirFim(int x)
        {
            // Exceção caso vetor 
            if (n >= array.Length)
                throw new Exception("Erro!");

            array[n] = x;
            n++;
        }

        public int RemoverFim()
        {
            // Exceção caso vetor esteja vazio
            if (n == 0)
                throw new Exception("Erro!");

            n--;
            return array[n];
        }

    }

    class Program
    {

        static void Main(string[] args)
        {
        }
    }
}
