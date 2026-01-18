using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class SumOfDigits
    {
        public SumOfDigits()
        {
            int num = 123;

            int sum = 0;

            if(num == 0)
            {
                Console.WriteLine("Sum of digits is 0");
            }
            else
            {
                int digit = 0;

                while (num != 0)
                {
                    digit = num % 10;
                    sum += digit;
                    num = num / 10 ;
                }
            }
            Console.WriteLine(sum);
        }
    }
}
