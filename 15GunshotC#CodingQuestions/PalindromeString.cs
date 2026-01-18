using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class PalindromeString
    {
        public PalindromeString() 
        {
            string str = "";
            string rev = string.Empty;

            for (int i = str.Length - 1; i >= 0; i--) 
            {
                rev += str[i];
            }
            if(rev == str)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not a Palidrome");
            }
        }
    }
}
