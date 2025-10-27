using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fila_Linear
{

    class Fila
    {
        int[] array;
        int primeiro, ultimo;
        Fila(int tamanho)
        {
            array = new int[tamanho + 1];
            primeiro = ultimo = 0;
        }

        public void Inserir(int x)
        {
            // Exceção caso a fila fique cheia
            if (((ultimo + 1) % array.Length) == primeiro)
                throw new Exception("Erro!");

            // Código para inserir X no fim do vetor e avançar com a fila
            array[ultimo] = x;
            ultimo = (ultimo + 1) % array.Length;
        }

        public int Remover()
        {
            // Exceção caso a fila esteja vazia
            if (primeiro == ultimo)
                throw new Exception("Erro!");

            // Código para remover X no começo do vetor e avançar com a fila
            int resp = array[primeiro];
            primeiro = (primeiro + 1) % array.Length;

            return resp;
        }
        public void Mostrar()
        {
            Console.Write("[");
            int i = primeiro;
            while (i != ultimo)
            {
                Console.Write(array[i] + " ");
                i = (i + 1) % array.Length;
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
