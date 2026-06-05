using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio4
{
    class Program
    {
        // Función para contar la cantidad de dígitos
        static int ContarDigitos(int codigo)
        {
            int contador = 0;

            // Convertimos a positivo por si ingresan negativo
            codigo = Math.Abs(codigo);

            // Si el número es 0, tiene 1 dígito
            if (codigo == 0)
            {
                return 1;
            }

            while (codigo > 0)
            {
                contador = contador + 1;
                codigo = codigo / 10;
            }

            return contador;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== VALIDACIÓN DE COMPROBANTE ===");

            Console.Write("Ingrese el código: ");
            int codigo = int.Parse(Console.ReadLine());

            // Llamamos a la función
            int digitos = ContarDigitos(codigo);

            Console.WriteLine($"Cantidad de dígitos: {digitos}");

            // Validamos si tiene entre 6 y 8 dígitos
            if (digitos >= 6 && digitos <= 8)
            {
                Console.WriteLine("Código válido");
            }
            else
            {
                Console.WriteLine("Código inválido");
            }
        }
    }
}
