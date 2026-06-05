using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio5
{
    class Program
    {
        // Función para calcular el porcentaje de asistencia
        static double CalcularPorcentaje(int presentes, int matriculados)
        {
            return (presentes * 100.0) / matriculados;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== CONTROL DE ASISTENCIA ===");

            double sumaPorcentajes = 0;

            // Registro de 4 sesiones
            for (int sesion = 1; sesion <= 4; sesion++)
            {
                Console.WriteLine($"\nSesión {sesion}");

                Console.Write("Estudiantes presentes: ");
                int presentes = int.Parse(Console.ReadLine());

                Console.Write("Estudiantes matriculados: ");
                int matriculados = int.Parse(Console.ReadLine());

                // Calculamos el porcentaje de asistencia
                double porcentaje = CalcularPorcentaje(presentes, matriculados);

                Console.WriteLine($"Asistencia: {porcentaje:F2}%");

                sumaPorcentajes = sumaPorcentajes + porcentaje;
            }

            // Promedio final
            double promedio = sumaPorcentajes / 4;

            Console.WriteLine($"\nPromedio de asistencia: {promedio:F2}%");

            // Validación
            if (promedio >= 75)
            {
                Console.WriteLine("Participación adecuada");
            }
            else
            {
                Console.WriteLine("Reforzar asistencia");
            }
        }
    }
}
