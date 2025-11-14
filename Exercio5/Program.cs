using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Exercio 5\n");

        string[] valores = Console.ReadLine().Split(' ');

        int codigoProduto = int.Parse(valores[0]);
        int quantidadeProduto = int.Parse(valores[1]);

        double total;
        if(codigoProduto == 1)
        {
            total = quantidadeProduto * 4.00;
            Console.WriteLine("Valor total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if(codigoProduto == 2)
        {
            total = quantidadeProduto * 4.50;
            Console.WriteLine("Valor total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if(codigoProduto == 3)
        {
            total = quantidadeProduto * 5.00;
            Console.WriteLine("Valor total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if(codigoProduto == 4)
        {
            total = quantidadeProduto * 2.00;
            Console.WriteLine("Valor total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if(codigoProduto == 5)
        {
            total = quantidadeProduto * 1.50;
            Console.WriteLine("Valor total: " + total.ToString("F2", CultureInfo.InvariantCulture));
        }

       
    }
}