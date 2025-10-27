using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Revisao_prova_AED_02
{

    class Lista 
    {
        int[] array;
        int n;
        Lista(int tamanho)
        {
            array = new int[tamanho];
            n = 0;
        }
        
        // MÉTODOS DE INSERÇÃO
        //------------------------------------------------------

        public void InserirInicio(int x)
        {
            // Exceção caso n for maior que o array
            if (n >= array.Length)
                throw new Exception("Erro!");
        
            // For para adicionar número a esquerda
            for (int i = n; i > 0; i--)
            {
                array[i] = array[i - 1];
            }

            // Adição de valor X na posição 0
            array[0] = x;
            n++;
        }

        public void InserirFim(int x)
        {
            // Exceção caso n for maior que o array
            if (n >= array.Length)
                throw new Exception("Erro!");

            // Adição de valor X na posição n
            array[n] = x;
            n++;
        }

        public void Inserir(int x, int pos)
        {
            // Exceções caso n for maior que o array OU "pos" for menor que 0 ou maior que n
            if (n >= array.Length || (pos < 0 || pos > n))
                throw new Exception("Erro!");

            // For para adicionar número a direita
            for (int i = n; i > pos; i--)
            {
                array[i] = array[i - 1];
            }

            // Adição de valor X na variavel pos
            array[pos] = x;
            n++;
        }

        // MÉTODOS DE REMOÇÃO
        //------------------------------------------------------

        public int RemoverInicio()
        {
            // Exceção caso o array esteja vazio
            if (n == 0)
                throw new Exception("Erro!");

            // Variável para receber número do início da lista
            int resp = array[0];
            n--;

            // For para adicionar número a direita
            for (int i = 0; i < n; i++)
            {
                array[i] = array[i + 1];
            }

            return resp;
        }

        public int RemoverFim()
        {
            // Exceção caso o array esteja vazio
            if (n == 0)
                throw new Exception("Erro!");

            n--;

            return array[n];
        }

        public int Remover(int pos)
        {
            // Exceções caso o array esteja vazio OU "pos" for menor que 0 ou maior que n
            if (n == 0 || (pos < 0 || pos > n))
                throw new Exception("Erro!");

            int resp = array[pos];
            n--;

            // For para adicionar número a esquerda
            for (int i = pos; i < n; i++)
            {
                array[i] = array[i + 1];
            }

            return resp;
        }

        public void Mostrar()
        {
            Console.Write("[");

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine(array[i] + "");
            }
            Console.WriteLine("]");
        }

    }


    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
