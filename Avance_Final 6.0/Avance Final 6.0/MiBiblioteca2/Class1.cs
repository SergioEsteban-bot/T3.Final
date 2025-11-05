using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MiBiblioteca;
using static MiBiblioteca.Sensores;

namespace MiBiblioteca2
{
    public static class OperacionesSistema
    {
        public static void Monitorear(ref double[] temperaturas, ref double[] humos)
        {
            Random azar = new Random();

            do
            {
                Console.Clear();
                Console.WriteLine("=== ESTADO DE LOS SENSORES ===\n");

                for (int i = 0; i < temperaturas.Length; i++)
                {
                    temperaturas[i] = Sensores.GenerarTemperatura(azar);
                    humos[i] = Sensores.GenerarHumo(azar);
                    MostrarSensor(i + 1, temperaturas[i], humos[i]);
                }

                if (Sensores.TodosNormales(temperaturas, humos))
                    Console.WriteLine("\nNingún sensor activado. Actualizando...");

                Thread.Sleep(3000);

            } while (Sensores.TodosNormales(temperaturas, humos));

            Console.WriteLine("\nAtención: Se detectó un sensor activado.");
            Console.Beep(1000, 300);
            Console.Beep(1200, 300);

            Console.WriteLine("\nPresiona ENTER para ver la estructura del piso...");
            Console.ReadLine();

            MostrarPlano(temperaturas, humos);

            if (!Sensores.TodosNormales(temperaturas, humos))
                Sensores.LlamarBomberos();
        }

        public static void MostrarSensor(int numero, double temperatura, double humo)
        {
            Console.WriteLine($"Sensor {numero}: ");
            Console.Write(" Temperatura: ");
            Sensores.MostrarColor(temperatura, Sensores.maxTemperatura);
            Console.WriteLine();
            Console.Write(" Humo: ");
            Sensores.MostrarColor(humo, Sensores.maxHumo);
            Console.WriteLine("\n");
        }

        public static void MostrarPlano(double[] temperaturas, double[] humos)
        {
            Console.Clear();
            Console.WriteLine("=========== PLANO DE EDIFICIO (3 PISOS) ===========\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 3 - MÁQUINAS 2");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+");
            Console.WriteLine("|                                               MÁQUINAS 2 (S1)                                                         |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.Write("                                   Temp: ");
            Sensores.MostrarColor(temperaturas[0], Sensores.maxTemperatura);
            Console.Write("                                Humo: ");
            Sensores.MostrarColor(humos[0], Sensores.maxHumo);
            Console.WriteLine("                  ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+\n");



            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 2 - MÁQUINAS 1");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+");
            Console.WriteLine("|                                                MÁQUINAS 1 (S2)                                                        |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.Write("                                    Temp: ");
            Sensores.MostrarColor(temperaturas[1], Sensores.maxTemperatura);
            Console.Write("                                Humo: ");
            Sensores.MostrarColor(humos[1], Sensores.maxHumo);
            Console.WriteLine("                 ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+\n");



            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 1 - OFICINA Y ALMACÉN");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------+-----------------------------------------------------------+");
            Console.WriteLine("|                         OFICINA (S3)                      |                         ALMACÉN (S4)                      |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.Write(" Temp: ");
            Sensores.MostrarColor(temperaturas[2], Sensores.maxTemperatura);
            Console.Write("   Humo: ");
            Sensores.MostrarColor(humos[2], Sensores.maxHumo);
            Console.Write("                         Temp: ");
            Sensores.MostrarColor(temperaturas[3], Sensores.maxTemperatura);
            Console.Write("    Humo: ");
            Sensores.MostrarColor(humos[3], Sensores.maxHumo);
            Console.WriteLine("                ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("+--------------------------      ---------------------------+-----------------------------------------------------------+\n");

            if (!Sensores.TodosNormales(temperaturas, humos))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ALERTA: Se detectó un sensor o sensores activado/s ");
                Console.ResetColor();

                for (int i = 0; i < 3; i++)
                {
                    Console.Beep(1000, 300);
                    Console.Beep(1200, 300);
                    Console.Beep(800, 300);
                }
            }

            Console.WriteLine("\nPresiona ENTER para continuar...");
            Console.ReadLine();
        }

        public static void Configuracion()
        {
            Console.Clear();
            Console.WriteLine("=== CONFIGURACIÓN ===\n");
            Console.WriteLine($"Valor máximo actual de TEMPERATURA: {Sensores.maxTemperatura}");
            Console.WriteLine($"Valor máximo actual de HUMO: {Sensores.maxHumo}\n");

            Console.Write("Ingrese nuevo valor máximo de temperatura (ENTER para dejar igual): ");
            string nuevoTemp = Console.ReadLine();
            if (nuevoTemp != "")
                Sensores.maxTemperatura = double.Parse(nuevoTemp);

            Console.Write("Ingrese nuevo valor máximo de humo (ENTER para dejar igual): ");
            string nuevoHumo = Console.ReadLine();
            if (nuevoHumo != "")
                Sensores.maxHumo = double.Parse(nuevoHumo);

            Console.WriteLine("\nConfiguración actualizada.");
            Console.WriteLine("Presiona ENTER para volver al menú...");
            Console.ReadLine();
        }
    }
}
