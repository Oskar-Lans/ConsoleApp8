using System;

namespace namn
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = {"Liam","Oskar","Casper","Felix","Alvin"};
            int sorted = 0;
            while (sorted != namn.GetLength(0))
            {
                sorted++;
                for (int i = 1; i < namn.GetLength(0); i++)
                {
                    char[] Namn = namn[i].ToCharArray();
                    char[] jämförNamn = namn[i - 1].ToCharArray();
                    if (Namn[0] < jämförNamn[0])
                    {
                        string holder = namn[i];
                        namn[i] = namn[i - 1];
                        namn[i - 1] = holder;
                        sorted--;
                    }
                }
            }
            for (int i = 0; i < namn.GetLength(0); i++)
            {
                Console.WriteLine(namn[i]);
            }
            



        }
    }
}