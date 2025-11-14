internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Exercio 1");

        Console.WriteLine("Digite um número: ");
        int numero = int.Parse(Console.ReadLine());

        if(numero > 0)
        {
            Console.WriteLine("O número é positivo!");
        }
        else
        {
            Console.WriteLine("O número é negativo!");
        }
    }
}