using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el primer lado del triangulo:");
        double lado1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo lado:");
        double lado2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer lado:");
        double lado3 = Convert.ToDouble(Console.ReadLine());

        if (lado1 == lado2 && lado2 == lado3)
        {
            Console.WriteLine("El triangulo es equilátero.");
        }
        else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
        {
            Console.WriteLine("El triangulo es isósceles.");
        }
        else
        {
            Console.WriteLine("El triangulo es escaleno.");
        }
    }
}