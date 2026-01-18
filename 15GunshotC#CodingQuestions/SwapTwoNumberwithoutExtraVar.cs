using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class SwapTwoNumberwithoutExtraVar
    {
        public SwapTwoNumberwithoutExtraVar() 
        {
            int num1 = 10;
            int num2 = 20;
            Console.WriteLine($"Before Swapping {num1} and {num2}");

            num2 = num2 - num1;
            num1 = num1 + num2;

            Console.WriteLine($"After Swapping {num1} and {num2}");

            

        

        }
    }
}
