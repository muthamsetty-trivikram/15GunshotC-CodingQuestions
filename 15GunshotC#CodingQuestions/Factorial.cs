using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class Factorial
    {
        public Factorial() 
        {
            int num = 5;
            int fact = 1;
            for(int i = 1; i <= num; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine($"Factorial of a given number {num}  is {fact} ");
        }
    }
}
