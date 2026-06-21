using System;
using System.IO;

namespace FITTRACK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MostrarTitulo();

            Console.Write("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            double peso = LeerPeso();
            double altura = LeerAltura();

            double imc = CalcularIMC(peso, altura);
            string categoria = ObtenerCategoriaIMC(imc);

            Console.WriteLine("\n==============================");
            Console.WriteLine("RESULTADOS");
            Console.WriteLine("==============================");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("IMC: " + imc.ToString("F2"));
            Console.WriteLine("Categoría: " + categoria);

            int opcion = MostrarMenuRutinas();

            MostrarRutina(opcion);

            GuardarDatos(nombre, peso, altura, imc, categoria);

            Console.WriteLine("\nDatos guardados correctamente.");
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        // Título principal
        static void MostrarTitulo()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("      FITTRACK FITNESS");
            Console.WriteLine("=================================");
        }

        // Validación del peso
        static double LeerPeso()
        {
            double peso;

            do
            {
                Console.Write("Ingrese su peso (kg): ");
                peso = Convert.ToDouble(Console.ReadLine());

                if (peso <= 0)
                {
                    Console.WriteLine("Ingrese un peso válido.");
                }

            } while (peso <= 0);

            return peso;
        }

        // Validación de altura
        static double LeerAltura()
        {
            double altura;

            do
            {
                Console.Write("Ingrese su altura (m): ");
                altura = Convert.ToDouble(Console.ReadLine());

                if (altura <= 0)
                {
                    Console.WriteLine("Ingrese una altura válida.");
                }

            } while (altura <= 0);

            return altura;
        }

        // Cálculo del IMC
        static double CalcularIMC(double peso, double altura)
        {
            return peso / (altura * altura);
        }

        // Categoría del IMC
        static string ObtenerCategoriaIMC(double imc)
        {
            if (imc < 18.5)
                return "Bajo peso";
            else if (imc < 25)
                return "Peso normal";
            else if (imc < 30)
                return "Sobrepeso";
            else
                return "Obesidad";
        }

        // Menú de rutinas
        static int MostrarMenuRutinas()
        {
            Console.WriteLine("\nSeleccione su objetivo:");
            Console.WriteLine("1. Volumen muscular");
            Console.WriteLine("2. Definición");
            Console.WriteLine("3. Fuerza");

            Console.Write("Opción: ");

            return Convert.ToInt32(Console.ReadLine());
        }

        // Rutinas
        static void MostrarRutina(int opcion)
        {
            Console.WriteLine("\n=== RUTINA RECOMENDADA ===");

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("- Press banca 4x10");
                    Console.WriteLine("- Sentadillas 4x12");
                    Console.WriteLine("- Peso muerto 4x8");
                    break;

                case 2:
                    Console.WriteLine("- Cardio 30 minutos");
                    Console.WriteLine("- Burpees 3x15");
                    Console.WriteLine("- Sentadillas 4x15");
                    break;

                case 3:
                    Console.WriteLine("- Peso muerto 5x5");
                    Console.WriteLine("- Press militar 5x5");
                    Console.WriteLine("- Dominadas 4x8");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }

        // Guardar información
        static void GuardarDatos(string nombre, double peso, double altura, double imc, string categoria)
        {
            StreamWriter archivo = new StreamWriter("datos.txt", true);

            archivo.WriteLine("Fecha: " + DateTime.Now);
            archivo.WriteLine("Nombre: " + nombre);
            archivo.WriteLine("Peso: " + peso + " kg");
            archivo.WriteLine("Altura: " + altura + " m");
            archivo.WriteLine("IMC: " + imc.ToString("F2"));
            archivo.WriteLine("Categoría: " + categoria);
            archivo.WriteLine("--------------------------------");

            archivo.Close();
        }
    }
}