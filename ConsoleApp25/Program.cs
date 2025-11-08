using System;

namespace MenuOpciones
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            while (opcion != 6)
            {
                Console.WriteLine("Examen Final - 008 Algoritmos");
                Console.WriteLine("UMG");
                Console.WriteLine("Bienvenido al sistema. Selccione una opción");
                Console.WriteLine("1. Mostrar nombre completo");
                Console.WriteLine("2. Mostrar número de carné");
                Console.WriteLine("3. Mostrar DPI");
                Console.WriteLine("4. Mostrar Fecha de Nacimiento");
                Console.WriteLine("5. Calcular Factorial de un Numero");
                Console.WriteLine("6. Salir");
 Console.Write("Elija una opción: ");
  opcion = Convert.ToInt32(Console.ReadLine());

   switch (opcion)
           {
               case 1:
                       ShowNombreCompleto();
                       break;
               case 2:
                   ShowNumeroCarne();
                     break;
                 case 3:
                     ShowDPI();
                      break;
                   case 4:
                     ShowFechaNacimiento();
                    break;
                    case 5:
                  CalcularFactorialRecursivo();
                    break;
                }

      Console.WriteLine("¿Desea realizar otra operación? (s/n)");
             string respuesta = Console.ReadLine().ToLower();
  while (respuesta != "s" && respuesta != "n")
             {
         Console.Write("Por favor, responda con 's' o 'n': ");
           respuesta = Console.ReadLine().ToLower();
              }
        }

    Console.WriteLine("Adiós!");
            return;
        }

        static void ShowNombreCompleto()
        {
            Console.WriteLine("Nombre Completo: Alan Josué Alonzo Enríquez");
        }

        static void ShowNumeroCarne()
        {
            Console.WriteLine("Numero de Carmé: 1790-25-23114");
        }

        static void ShowDPI()
        {
            Console.WriteLine("Numero de DPI: 3088 75613 0608");
        }

        static void ShowFechaNacimiento()
        {
            Console.WriteLine("Fecha de Nacimiento: 19/11/2006");
        }

        static void CalcularFactorialRecursivo()
        {
            int numero;
            Console.Write("Ingrese un número entero: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out numero))
            {
                long factorial = FactorialRecursivo(numero);
                Console.WriteLine($"El factorial de {numero} es: {factorial}");
            }
            else
            {
                Console.WriteLine("Error al leer el número");
            }
        }

        static long FactorialRecursivo(int n)
        {
            if (n == 0 || n == 1) return 1;
            return n * FactorialRecursivo(n - 1);
        }
    }
}