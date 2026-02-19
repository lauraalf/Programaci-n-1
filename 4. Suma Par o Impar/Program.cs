//Ejercicio 4. Leer dos números enteros de dos dígitos y determinar si la suma de los dos números origina un número par.

using System;

class Program
{
    static void Main()
    {
        // 1. Capturamos el PRIMER número
        Console.Write("Ingresa el primer número de dos dígitos: ");
        int num1 = int.Parse(Console.ReadLine());

        // 2. Capturamos el SEGUNDO número
        Console.Write("Ingresa el segundo número de dos dígitos: ");
        int num2 = int.Parse(Console.ReadLine());

        // 3. Validamos que AMBOS sean de dos dígitos (10 a 99)
        if ((num1 >= 10 && num1 <= 99) && (num2 >= 10 && num2 <= 99))
        {
            // 4. Realizamos la suma
            int suma = num1 + num2;

            // 5. Verificamos la paridad
            // Si el residuo de dividir entre 2 es cero, es par.
            if (suma % 2 == 0)
            {
                Console.WriteLine($"La suma es {suma} y es un número PAR.");
            }
            else
            {
                Console.WriteLine($"La suma es {suma} y es un número IMPAR.");
            }
        }
        else
        {
            Console.WriteLine("Error: Ambos números deben tener dos dígitos.");
        }
    }
}