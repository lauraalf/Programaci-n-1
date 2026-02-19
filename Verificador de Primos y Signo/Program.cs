//Ejercicio 2. Leer un número entero de dos dígitos y determinar si es primo y además si es negativo.

using System;

class Program
{
    static void Main()
    {
        // 1. Capturar por teclado
        Console.Write("Ingresa un número entero de dos dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // 2. Validar si tiene dos dígitos (positivo o negativo)
        // El rango es [-99, -10]  O  [10, 99]
        if ((numero >= 10 && numero <= 99) || (numero >= -99 && numero <= -10))
        {
            // --- PARTE A: Determinar si es negativo ---
            if (numero < 0)
            {
                Console.WriteLine("El número es NEGATIVO.");
            }
            else
            {
                Console.WriteLine("El número NO es negativo (es positivo).");
            }

            // --- PARTE B: Determinar si es Primo ---
            // Por definición, los números negativos y el 1 no son primos.
            if (numero <= 1)
            {
                Console.WriteLine("NO es primo (los primos deben ser mayores que 1).");
            }
            else
            {
                // Lógica para saber si es primo:
                // Asumimos que es primo (true) hasta que encontremos un divisor.
                bool esPrimo = true;

                // Probamos dividir el número por todos los números menores a él, empezando desde el 2.
                for (int i = 2; i < numero; i++)
                {
                    if (numero % i == 0) // Si el residuo es 0, significa que se pudo dividir
                    {
                        esPrimo = false; // Ya no es primo
                        break;
                    }
                }

                if (esPrimo)
                {
                    Console.WriteLine("SÍ es un número PRIMO.");
                }
                else
                {
                    Console.WriteLine("NO es un número primo.");
                }
            }
        }
        else
        {
            Console.WriteLine("Error: El número ingresado no tiene dos dígitos.");
        }
    }
}