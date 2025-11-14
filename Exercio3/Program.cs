internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Exercio 3\n");

        Console.WriteLine("Digite o valor de A");
        int A = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o valor de B");
        int B = int.Parse(Console.ReadLine());

        if(A % B == 0 || B % A == 0)
        {
            Console.WriteLine("São multiplos");
        }

        else
        {
            Console.WriteLine("Não são Multiplos");
        }
    }
}