// Ejercicio 7. Leer tres números enteros y determinar cuál es el mayor. Usar solamente dos variables.

using System;

class Program
{
    static void Main()
    {
        // Declaramos las dos únicas variables permitidas
        int mayor;      // Almacenará el valor más alto encontrado
        int temporal;   // Variable auxiliar para leer los nuevos valores

        // 1. Leemos el primer número
        // Como es el único que tenemos, se asume inicialmente como el mayor.
        Console.Write("Ingresa el primer número: ");
        mayor = int.Parse(Console.ReadLine());

        // 2. Leemos el segundo número en la variable auxiliar
        Console.Write("Ingresa el segundo número: ");
        temporal = int.Parse(Console.ReadLine());

        // Comparamos: Si el nuevo número es mayor al que teníamos, actualizamos la variable 'mayor'.
        if (temporal > mayor)
        {
            mayor = temporal;
        }

        // 3. Leemos el tercer número reutilizando la variable 'temporal'
        // Al hacer esto, el valor anterior del segundo número se pierde (se sobrescribe).
        Console.Write("Ingresa el tercer número: ");
        temporal = int.Parse(Console.ReadLine());

        // Volvemos a comparar con el mayor actual
        if (temporal > mayor)
        {
            mayor = temporal;
        }

        // Mostramos el resultado final
        Console.WriteLine($"El número mayor es: {mayor}");
    }
}