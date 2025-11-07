using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace Zabelina_Anna_PR_32_zd_3
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputName = "input.txt";
            string outputName = "output.txt";

            string[] lines = File.ReadAllLines(inputName);

            int n = int.Parse(lines[0]);

            var diameter = lines[1].Split(' ')
                .Select((d, index) => new { Diameter = int.Parse(d), OriIn = index + 1 });

            var sort = diameter.OrderBy(ball => ball.Diameter).ToList();

            using (StreamWriter writer = new StreamWriter(outputName, false))
            {
                for (int i=0; i<n; i++)
                {
                    writer.WriteLine($"{sort[i + n].OriIn}{sort[i].OriIn}");
                }
            }
        }
    }
}
