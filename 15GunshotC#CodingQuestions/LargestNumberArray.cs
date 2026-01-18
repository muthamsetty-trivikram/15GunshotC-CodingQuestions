using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class LargestNumberArray
    {
        public LargestNumberArray() 
        {
            int[] num = new int[5];

            num = [1, 2, 3, 4,5];

            int max = 0;

            for(int i = 0; i < num.Length; i++)
            {
                if (num[i] > max)
                {
                    max = num[i];
                }

            }
            Console.WriteLine("The given array below");
            foreach (int i in num) 
            {
                Console.Write(i);

            }

            Console.WriteLine($"The maximum of the given array  is {max}");

        }
    
    }
}
