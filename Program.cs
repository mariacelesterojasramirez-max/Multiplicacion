using System;

class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Ingrese un número: ");
        // Repite hasta que el usuario ingrese un entero válido
        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.Write("Entrada inválida. Ingrese un número entero: ");
        }

        // Imprimir la tabla de multiplicar del 1 al 100
        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }
    }
}


