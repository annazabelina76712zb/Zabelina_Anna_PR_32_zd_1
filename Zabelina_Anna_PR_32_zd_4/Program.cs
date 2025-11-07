using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Zabelina_Anna_PR_32_zd_4
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] inputLine = File.ReadAllLines("input.txt");

            string[] length = inputLine[0].Split();
            int noteLength = int.Parse(length[0]);
            int newpaper = int.Parse(length[1]);

            string notetext = inputLine[1];
            string newpapetext = inputLine[2];

            string[] noteWords = notetext.Split(' ');
            string[] newpapeWords = newpapetext.Split(' ');

            Dictionary<string, int> wordCount = new Dictionary<string, int>();
            foreach (string word in newpapeWords)
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else wordCount[word] = 1;
            }
            string result = "GOOD NOTE";
            foreach (string word in noteWords)
            {
                if (wordCount.ContainsKey(word) && wordCount[word]>0)
                {
                    wordCount[word]--;
                }
                else
                {
                    result = word;
                    break;
                }
            }

            File.WriteAllText("output.txt", result);
            Console.ReadKey();
        }
    }
}
