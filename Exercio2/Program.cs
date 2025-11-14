using System.Diagnostics;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Excerio 2");

        Console.WriteLine("Digite um número: ");
        int numero = int.Parse(Console.ReadLine());

        if(numero % 2 == 0)
        {
            Console.WriteLine("Número é par!");
        }
        else
        {
            Console.WriteLine("Número é impar!");
        }
    }
}