using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class Sensores
    {
        public static double maxTemperatura = 57;
        public static double maxHumo = 12.5;

        public static double GenerarTemperatura(Random azar)
        {
            return azar.Next(1, 71);
        }

        public static double GenerarHumo(Random azar)
        {
            return azar.Next(1, 15);
        }


        public static bool TodosNormales(double[] temperaturas, double[] humos)
        {
            return temperaturas[0] < maxTemperatura && temperaturas[1] < maxTemperatura &&
                   temperaturas[2] < maxTemperatura && temperaturas[3] < maxTemperatura &&
                   humos[0] < maxHumo && humos[1] < maxHumo &&
                   humos[2] < maxHumo && humos[3] < maxHumo;
        }

        public static void MostrarColor(double valor, double maxValor)
        {
            if (maxValor == maxTemperatura)
            {
                if (valor >= maxTemperatura)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"[{valor}] ACTIVADO");
                }
                else if (valor >= 30)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"[{valor}] Riesgoso");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{valor}] Normal");
                }
            }
            else if (maxValor == maxHumo)
            {
                if (valor >= maxHumo)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"[{valor}] ACTIVADO");
                }
                else if (valor >= 7.5)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"[{valor}] Riesgoso");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{valor}] Normal");
                }
            }

            Console.ResetColor();
        }

        public static void LlamarBomberos()
        {
            Console.Clear();
            Console.WriteLine("Llamando a los bomberos...");
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Llamando...");
                Console.Beep(600, 200);
                Thread.Sleep(300);
            }
            Console.WriteLine("Los bomberos fueron notificados.");
            Console.WriteLine("Presiona ENTER para volver al menú...");
            Console.ReadLine();
        }

        public static class UtilidadesSistema
        {
            public static void MostrarMenu()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("======================");
                Console.WriteLine(" SISTEMA DE MONITOREO ");
                Console.WriteLine("======================\n");
                Console.WriteLine("1. Monitorear");
                Console.WriteLine("2. Reiniciar");
                Console.WriteLine("3. Configuración");
                Console.WriteLine("4. Salir\n");
                Console.ResetColor();
            }

            public static void Reiniciar(ref double[] temperaturas, ref double[] humos)
            {
                for (int i = 0; i < temperaturas.Length; i++)
                {
                    temperaturas[i] = 0;
                    humos[i] = 0;
                }
                Console.Clear();
                Console.WriteLine("Sistema reiniciado correctamente.");
                Console.WriteLine("Presiona ENTER para volver al menú...");
                Console.ReadLine();
            }
        }
    }
}
