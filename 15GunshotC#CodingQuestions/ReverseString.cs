using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class ReverseString
    {
        public ReverseString() 
        {
            string str = "Vicky";

            string rev = string.Empty;

            for(int i = str.Length - 1; i >= 0; i--)
            {
                rev += str[i];
            }
            Console.WriteLine("Given String " + str);
            Console.WriteLine("Reverse String " + rev);
        }
    }
}
