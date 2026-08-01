using System;

public class ConversorTemperatura
{
    public static void Main()
    {
        Console.WriteLine("Digite a temperatura em Fahrenheit logo abaixo:");
        int fahrenheit = int.Parse(Console.ReadLine());
        decimal ans = (fahrenheit - 32m) * (5m / 9m);
        Console.WriteLine("Temperatura em Fahrenheit: " + fahrenheit);
        Console.WriteLine($"Em Celsius: {ans:F2}");
    }
}