using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class LeapYearCheck
    {
        public LeapYearCheck() 
        {
            int year = 2024;

            if(year % 4 ==0 && year % 100 != 0 || year % 400 == 0)
            {
                Console.WriteLine("Leap Year");
            }
            else
            {
                Console.WriteLine("Not a Leap Year");
            }
        }
    }
}
