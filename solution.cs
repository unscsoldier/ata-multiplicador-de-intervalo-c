using System;

class Program
{
    static void Main()
    {
        string[] numeros = Console.ReadLine().Split();
        int multiplicacao = 1;

        int A = int.Parse(numeros[0]);
        int B = int.Parse(numeros[1]);

        if(A > B)
        {
          Console.WriteLine(0);
          return;
        }

        for(int i = A; i <= B; i++)
        {
          multiplicacao *= i;
        }

        Console.WriteLine(multiplicacao);

    }
}