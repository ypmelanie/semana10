using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio6
{
    class Program
    {
        // Función para calcular la venta de un turno
        static double CalcularVenta(int cantidad, double precio)
        {
            return cantidad * precio;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== VENTAS POR TURNOS ===");

            double totalDia = 0;

            // Registro de 3 turnos
            for (int turno = 1; turno <= 3; turno++)
            {
                Console.WriteLine($"\nTurno {turno}");

                int cantidad;
                double precio;

                // Validación de cantidad
                do
                {
                    Console.Write("Cantidad de productos: ");
                    cantidad = int.Parse(Console.ReadLine());

                    if (cantidad <= 0)
                    {
                        Console.WriteLine("Error: la cantidad debe ser mayor que 0");
                    }

                } while (cantidad <= 0);

                // Validación de precio
                do
                {
                    Console.Write("Precio unitario: ");
                    precio = double.Parse(Console.ReadLine());

                    if (precio <= 0)
                    {
                        Console.WriteLine("Error: el precio debe ser mayor que 0");
                    }

                } while (precio <= 0);

                // Calculamos la venta
                double venta = CalcularVenta(cantidad, precio);

                totalDia = totalDia + venta;

                Console.WriteLine($"Venta del turno: S/ {venta:F2}");
            }

            Console.WriteLine($"\nTotal vendido del día: S/ {totalDia:F2}");
        }
    }
}
