using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class CharFrequency
    {
        public CharFrequency() 
        {
            string str = "hello";

            bool[] visited = new bool[str.Length];

            for (int i = 0; i < str.Length; i++) 
            {
                if (visited[i]) continue;
                int count = 1;
                for(int j = i+1; j <str.Length; j++) 
                {
                    if (str[i] == str[j])
                    {
                        count++;
                        visited[j] = true;
                    }
                }
                Console.WriteLine($" {str[i]} : {count}");
            }
        }
    }
}
