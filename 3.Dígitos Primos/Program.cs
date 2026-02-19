//Ejercicio 3. Leer un número entero de dos dígitos y determinar si sus dos dígitos son primos.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número de dos dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // Validamos que sea de dos dígitos positivos (10 al 99)
        if (numero >= 10 && numero <= 99)
        {
            int digito1 = numero / 10; // Decenas
            int digito2 = numero % 10; // Unidades

            // Creamos una variable bool para cada dígito
            // Un dígito es primo SOLO si es 2, 3, 5 o 7.
            bool d1EsPrimo = (digito1 == 2 || digito1 == 3 || digito1 == 5 || digito1 == 7);
            bool d2EsPrimo = (digito2 == 2 || digito2 == 3 || digito2 == 5 || digito2 == 7);

            // Evaluamos los dos juntos
            if (d1EsPrimo && d2EsPrimo)
            {
                Console.WriteLine("-> ¡Ambos dígitos son PRIMOS!");
            }
            else
            {
                Console.WriteLine("-> No se cumple. Al menos uno de los dígitos NO es primo.");
                // Mostrar cuál falló
                Console.WriteLine($"   (Dígito {digito1}: {(d1EsPrimo ? "Primo" : "No Primo")})");
                Console.WriteLine($"   (Dígito {digito2}: {(d2EsPrimo ? "Primo" : "No Primo")})");
            }
        }
        else
        {
            Console.WriteLine("Por favor, ingresa un número positivo de dos dígitos (10-99).");
        }
    }
}