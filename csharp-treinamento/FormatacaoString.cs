using System;

public class FormatacaoString
{
    public static void Main()
    {
        Console.WriteLine("Hello \"World\"!"); // permite que eu ponha aspas sem encerrar a string
        Console.WriteLine("c:\\source\\repos"); // a barra invertida é reservada no C#, então se quiser algo com caminho, use barras invertidas duplas e ele imprime com uma 
        Console.WriteLine("c:\tsource\trepos"); // \t funciona como um tab pra a string, dá um espaçamento bom
    }
}