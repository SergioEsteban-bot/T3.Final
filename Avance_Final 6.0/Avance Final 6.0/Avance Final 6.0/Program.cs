using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiBiblioteca;
using static MiBiblioteca.Sensores;
using static MiBiblioteca2.OperacionesSistema;


namespace Avance_Final_6._0
{
    internal class Program
    {
        static void Main()
        {
            int opcion = 0;
            double[] temperaturas = new double[4];
            double[] humos = new double[4];

            while (opcion != 4)
            {
                Console.Clear();
                Sensores.UtilidadesSistema.MostrarMenu();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Elige una opción: ");
                Console.ResetColor();
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Monitorear(ref temperaturas, ref humos);
                        break;
                    case 2:
                        Sensores.UtilidadesSistema.Reiniciar(ref temperaturas, ref humos);
                        break;
                    case 3:
                        Configuracion();
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("Saliendo del sistema...");
                        Console.WriteLine("Presiona ENTER para terminar.");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presiona ENTER para intentar de nuevo.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
