using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zabelina_Anna_PR_32_zd_1
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');

            int k = int.Parse(input[0]);
            int n = int.Parse(input[1]);

            int fishFish = n / k;

            Console.WriteLine(fishFish);
        }
    }
}
