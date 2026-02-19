// Ejercicio 5. Leer un número entero de tres dígitos y determinar en qué posición está el mayor dígito.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa un número entero de TRES dígitos: ");
        int numero = int.Parse(Console.ReadLine());

        // 1. Validamos que sea de 3 dígitos (100 a 999)
        if (numero >= 100 && numero <= 999)
        {
            // 2. Descomponemos el número

            int pos1 = numero / 100;          // (Centena)
            int pos2 = (numero / 10) % 10;    // (Decena)
            int pos3 = numero % 10;           // (Unidad)

            Console.WriteLine($"Analizando: {pos1} - {pos2} - {pos3}");

            // 3. Comparamos para hallar el mayor
            int mayor = pos1;
            string posicion = "Posición 1 (Centena)";

            // Si la posición 2 es mayor que el actual mayor.
            if (pos2 > mayor)
            {
                mayor = pos2;
                posicion = "Posición 2 (Decena)";
            }

            // Si la posición 3 es mayor que el actual mayor.
            if (pos3 > mayor)
            {
                mayor = pos3;
                posicion = "Posición 3 (Unidad)";
            }

            // 4. Resultado
            Console.WriteLine($"El dígito mayor es {mayor} y está en la {posicion}.");

        }
        else
        {
            Console.WriteLine("Error: El número debe ser de tres dígitos (100-999).");
        }
    }
}