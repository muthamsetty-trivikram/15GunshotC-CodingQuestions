using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class PrimeNumberCheck
    {
        public PrimeNumberCheck() 
        {
            int num = 10;

            int count = 0;

            for (int i = 0; i <= num; i++) 
            {
                if(i % 5 == 0)
                {
                    count++;
                }
            }
            if (count == 2)
            {
                Console.WriteLine("Prime Number");
            }
            else
            {
                Console.WriteLine("Not a Prime Number");
            }

        }
    }
}
