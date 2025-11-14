using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CASO_T3
{
    public class Arreglo
    {
        private int[] valores;

        public Arreglo(int n)
        {
            Random rnd = new Random();
            valores = new int[n];

            for (int i = 0; i < n; i++)
                valores[i] = rnd.Next(1, 101); // números aleatorios 1–100
        }

        public void Mostrar()
        {
            Console.WriteLine("Elementos del arreglo:");
            Console.WriteLine(string.Join(", ", valores));
        }

        public void ElevarPotencia(int p)
        {
            Console.WriteLine($"Valores elevados a la potencia {p}:");

            int[] resultado = new int[valores.Length];
            for (int i = 0; i < valores.Length; i++)
                resultado[i] = (int)Math.Pow(valores[i], p);

            Console.WriteLine(string.Join(", ", resultado));
        }

        public void ModificarPosicion(int posicion, int nuevoValor)
        {
            if (posicion >= 0 && posicion < valores.Length)
            {
                valores[posicion] = nuevoValor;
                Console.WriteLine($"Posición {posicion} modificada exitosamente.");
            }
            else
            {
                Console.WriteLine("❌ Error: posición fuera de rango.");
            }
        }

        public void OrdenarDescendenteBurbuja()
        {
            int n = valores.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (valores[j] < valores[j + 1])
                    {
                        int temp = valores[j];
                        valores[j] = valores[j + 1];
                        valores[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Arreglo ordenado en forma descendente (burbuja):");
            Console.WriteLine(string.Join(", ", valores));
        }
    }
}

