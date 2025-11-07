using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Zabelina_Anna_PR_32_zd_2
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("input.txt");
            int n = int.Parse(lines[0]);

            using (StreamWriter writer = new StreamWriter("output.txt", false))
            {
                for (int i=0; i<=n; i++)
                {
                    string word = lines[i];
                    bool isPal = true;
                    string lower = word.ToLower();

                    for (int j =0; j<lower.Length / 2; j++)
                    {
                        if (lower[j] !=lower[lower.Length - 1 - j])
                        {
                            isPal = false;
                            break;
                        }
                    }
                    writer.WriteLine(isPal ? "Yes" : "No");
                }
            }
            Console.ReadKey();

        }
    }
}
