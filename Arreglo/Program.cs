using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CASO_T3;

namespace CASO_T3
{
    internal class Program
    {
        static void Menu()
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("[1] Mostrar todos los elementos");
            Console.WriteLine("[2] Elevar a una potencia");
            Console.WriteLine("[3] Modificar una posición del arreglo");
            Console.WriteLine("[4] Mostrar valores en orden descendente (burbuja)");
            Console.WriteLine("[5] Salir");
        }

        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de números aleatorios: ");
            int n = int.Parse(Console.ReadLine());

            Arreglo arreglo = new Arreglo(n);

            string opcion;
            do
            {
                Menu();
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        arreglo.Mostrar();
                        break;

                    case "2":
                        Console.Write("Ingrese la potencia: ");
                        int p = int.Parse(Console.ReadLine());
                        arreglo.ElevarPotencia(p);
                        break;

                    case "3":
                        Console.Write("Posición a modificar (0-based): ");
                        int pos = int.Parse(Console.ReadLine());

                        Console.Write("Nuevo valor: ");
                        int val = int.Parse(Console.ReadLine());

                        arreglo.ModificarPosicion(pos, val);
                        break;

                    case "4":
                        arreglo.OrdenarDescendenteBurbuja();
                        break;

                    case "5":
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != "5");
        }
    }

}
