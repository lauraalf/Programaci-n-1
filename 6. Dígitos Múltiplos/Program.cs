// Ejercicio 6. Leer un número entero de tres dígitos y determinar si algún dígito es múltiplo de los otros.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número entero de TRES dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero >= 100 && numero <= 999)
        {
            // 1. Descomponer
            int d1 = numero / 100;       // Centena
            int d2 = (numero / 10) % 10; // Decena
            int d3 = numero % 10;        // Unidad

            Console.WriteLine($"-> Analizando dígitos: {d1}, {d2}, {d3}");

            bool seEncontroMultiplo = false;

            // 2. Comparaciones

            // --- Revisando la CENTENA (d1) ---
            if (d2 != 0 && d1 % d2 == 0)
            {
                Console.WriteLine($"   * {d1} es múltiplo de {d2}.");
                seEncontroMultiplo = true;
            }
            if (d3 != 0 && d1 % d3 == 0)
            {
                Console.WriteLine($"   * {d1} es múltiplo de {d3}.");
                seEncontroMultiplo = true;
            }

            // --- Revisando la DECENA (d2) ---
            if (d1 != 0 && d2 % d1 == 0)
            {
                Console.WriteLine($"   * {d2} es múltiplo de {d1}.");
                seEncontroMultiplo = true;
            }
            if (d3 != 0 && d2 % d3 == 0)
            {
                Console.WriteLine($"   * {d2} es múltiplo de {d3}.");
                seEncontroMultiplo = true;
            }

            // --- Revisando la UNIDAD (d3) ---
            if (d1 != 0 && d3 % d1 == 0)
            {
                Console.WriteLine($"   * {d3} es múltiplo de {d1}.");
                seEncontroMultiplo = true;
            }
            if (d2 != 0 && d3 % d2 == 0)
            {
                Console.WriteLine($"   * {d3} es múltiplo de {d2}.");
                seEncontroMultiplo = true;
            }

            // 3. Conclusión final
            if (!seEncontroMultiplo)
            {
                Console.WriteLine("-> Ningún dígito es múltiplo de los otros.");
            }
        }
        else
        {
            Console.WriteLine("Error: El número debe ser de tres dígitos.");
        }
    }
}