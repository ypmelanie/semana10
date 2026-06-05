using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    class Program
    {
        static double CalcularImporte(int cantidad, double precio)
        {
            return cantidad * precio;
        }

        static void Main(string[] args)
        {
            double totalDia = 0;

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"\nPedido {i}");

                Console.Write("Nombre del plato: ");
                string plato = Console.ReadLine();

                Console.Write("Cantidad: ");
                int cantidad = int.Parse(Console.ReadLine());

                Console.Write("Precio unitario: ");
                double precio = double.Parse(Console.ReadLine());

                double importe = CalcularImporte(cantidad, precio);

                totalDia += importe;

                Console.WriteLine($"Importe: S/ {importe:F2}");

                Console.Write("\n¿Desea continuar? (S/N): ");
                string respuesta = Console.ReadLine().ToUpper();

                if (respuesta == "N")
                {
                    break;
                }
            }

            Console.WriteLine($"\nTotal vendido: S/ {totalDia:F2}");
        }
    }
}
