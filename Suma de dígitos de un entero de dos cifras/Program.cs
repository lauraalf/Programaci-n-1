//Ejercicio 1. Leer un número entero de dos dígitos y determinar a cuánto es igual la suma de sus dígitos.

using System;

class Program
{
    static void Main()
    {
        // 1. Pedir el número al usuario
        Console.Write("Ingresa un número entero de dos dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // 2. Validar que sea de dos dígitos
        if (numero >= 10 && numero <= 99)
        {
            // 3. Lógica para separar los dígitos
            int primerDigito = numero / 10;
            int segundoDigito = numero % 10;

            int suma = primerDigito + segundoDigito;

            // 4. Mostrar el resultado
            Console.WriteLine($"La suma de los dígitos de {numero} es: {suma}");
        }
        else
        {
            Console.WriteLine("Por favor, ingresa un número que tenga exactamente dos dígitos.");
        }
    }
}