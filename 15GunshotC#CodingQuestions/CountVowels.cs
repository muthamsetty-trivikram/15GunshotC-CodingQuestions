using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class CountVowels
    {
        public CountVowels() 
        {
            string str = "vicky";

            int count = 0;

            foreach(char i in str)
            {
                if(i == 'a' ||  i =='e' ||  i == 'i' || i == 'o' || i == 'u')
                {
                    count++;

                }

            }
            Console.WriteLine($"No of Vowels {count} in the Given word is {str}");
        }
    }
}
