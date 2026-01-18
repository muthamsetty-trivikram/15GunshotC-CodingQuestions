using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class FibanocciSeries
    {
        public FibanocciSeries() 
        {
            int first = 0;
            int second = 1;
            Console.WriteLine("FibanocciSeries");
            Console.WriteLine(first);
            Console.WriteLine(second);
            for(int i = 0; i <= 10; i++)
            {
                int third=first+second;
                first = second;
                second = third;
                Console.WriteLine(third);
            }
        }
    }
}
