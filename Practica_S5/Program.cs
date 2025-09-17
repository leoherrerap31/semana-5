using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_S5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }
        static void ejer1()
        {
            double precio, descuento, precioFinal;
            int codigo;

            Console.WriteLine("Ingrese el precio del producto: ");
            precio = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su código de descuento en función a su estado actual: ");
            Console.WriteLine("[1] = Estudiante");
            Console.WriteLine("[2] = Empleado");
            Console.WriteLine("[3] = Cliente Frecuente");
            codigo = int.Parse(Console.ReadLine());

            switch (codigo)
            {
                case 1:
                    descuento = 0.10;
                    break;
                case 2:
                    descuento = 0.15;
                    break;
                case 3:
                    descuento = 0.20;
                    break;
                default:
                    Console.WriteLine("El codigo ingresado no es valido!");
                    descuento = 0;
                    break;
            }

            precioFinal = precio - (precio * descuento);

            if (precio > 500 && codigo >= 1 && codigo <= 3)
            {
                precioFinal = precioFinal - (precioFinal * 0.05);
            }
            Console.WriteLine($"El precio final es: {precioFinal:F2}");
        }
        static void ejer2()
        {
            int nota;

            Console.Write("Ingrese una nota (0-20): ");
            nota = int.Parse(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: La nota debe estar entre 0 y 20.");
            }
            else
            {
                switch (nota)
                {
                    case int n when (n >= 0 && n <= 10):
                        Console.WriteLine("Desaprobado");
                        break;
                    case int n when (n >= 11 && n <= 13):
                        Console.WriteLine("Regular");
                        break;
                    case int n when (n >= 14 && n <= 17):
                        Console.WriteLine("Bueno");
                        break;
                    case int n when (n >= 18 && n <= 20):
                        Console.WriteLine("Excelente");
                        break;
                }

                if (nota >= 14 && nota % 2 == 0)
                {
                    Console.WriteLine("Buen desempeño con nota par");
                }

                if (nota % 2 != 0 && nota < 11)
                {
                    Console.WriteLine("Necesita reforzar");
                }

                double raiz = Math.Sqrt(nota);
                double cubo = Math.Pow(nota, 3);

                Console.WriteLine($"Raíz cuadrada de la nota: {raiz:F1}");
                Console.WriteLine($"Nota al cubo: {cubo}");
            }
        }
    }
}




