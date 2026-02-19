//Ejercicio 9. Leer un número entero de cuatro dígitos y determinar si el segundo dígito es igual al penúltimo.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número entero de CUATRO dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // 1. Validar que el número tenga 4 dígitos (1000 a 9999)
        if (numero >= 1000 && numero <= 9999)
        {
            // 2. Extraer el SEGUNDO dígito (Centenas)
            // Dividimos entre 100 para quitar los últimos dos, y tomamos el residuo.
            int segundoDigito = (numero / 100) % 10;

            // 3. Extraer el PENÚLTIMO dígito (Decenas)
            // Dividimos entre 10 para quitar el último, y tomamos el residuo.
            int penultimoDigito = (numero / 10) % 10;

            Console.WriteLine($"Segundo dígito: {segundoDigito}");
            Console.WriteLine($"Penúltimo dígito: {penultimoDigito}");

            // 4. Comparación
            if (segundoDigito == penultimoDigito)
            {
                Console.WriteLine("Resultado: El segundo dígito ES IGUAL al penúltimo.");
            }
            else
            {
                Console.WriteLine("Resultado: El segundo dígito ES DIFERENTE al penúltimo.");
            }
        }
        else
        {
            Console.WriteLine("Error: El número debe ser de cuatro dígitos.");
        }
    }
}