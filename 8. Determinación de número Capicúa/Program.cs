// Ejercicio 8. Leer un número entero de cinco dígitos y determinar si es un número Capicúa. 

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número entero de CINCO dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // 1. Validamos que el número tenga exactamente 5 dígitos (10000 - 99999)
        if (numero >= 10000 && numero <= 99999)
        {
            // 2. Descomposición matemática para obtener los dígitos clave

            // Primer dígito (La decena de millar)
            int d1 = numero / 10000;

            // Segundo dígito (La unidad de millar)
            int d2 = (numero / 1000) % 10;

            // Cuarto dígito (La decena)
            int d4 = (numero / 10) % 10;

            // Quinto dígito (La unidad)
            int d5 = numero % 10;

            // 3. Verificamos la simetría (Extremos iguales e Internos iguales)
            if (d1 == d5 && d2 == d4)
            {
                Console.WriteLine($"El número {numero} ES CAPICÚA.");
            }
            else
            {
                Console.WriteLine($"El número {numero} NO es capicúa.");
            }
        }
        else
        {
            Console.WriteLine("Error: El número debe ser de cinco dígitos positivos.");
        }
    }
}