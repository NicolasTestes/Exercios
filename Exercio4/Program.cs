internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Exercio 4\n");

        string[] valores = Console.ReadLine().Split(' ');

        int horaIncial = int.Parse(valores[0]);
        int horaFinal = int.Parse(valores[1]);

        int resultado;
        if(horaIncial < horaFinal)
        {
            resultado = horaIncial - horaFinal;
          
        }
        else
        {
            resultado = 24 - horaIncial + horaFinal;
        }

        Console.WriteLine("O jogo durou " + resultado + " Horas");
    }
}