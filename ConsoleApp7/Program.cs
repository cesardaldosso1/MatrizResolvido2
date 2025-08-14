using System;
using System.Numerics;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N, M;
            string[] ss = Console.ReadLine().Split(' ');
            N = int.Parse(ss[0]);
            M = int.Parse(ss[1]);
            int[,] Matriz = new int[N, M];
            int[] vet = new int[N];
            for (int i = 0; i < N; i++)
            {
                string[] s = Console.ReadLine().Split(' ');
                for (int j = 0; j < M; j++)
                {
                    Matriz[i, j] = int.Parse(s[j]);

                }
            }
            vet[0] = 0;
            for (int i = 0; i < N; ++i)
            {
                for (int j = 0; j < M; ++j)
                {
                    vet[i] = Matriz[i, j] + vet[i];
                }
                Console.WriteLine(vet[i].ToString());
            }
            
        }
    }
}