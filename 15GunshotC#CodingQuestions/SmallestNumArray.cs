using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
     public class SmallestNumArray
    {

        public SmallestNumArray() 
        {
            int[] smallestNumArray = [1, 2, 3, 4, 5];

            int Min= smallestNumArray[0];

            for (int i = 0; i < smallestNumArray.Length; i++) 
            {
                if (smallestNumArray[i] < Min)
                {
                    Min = smallestNumArray[i];
                }
            }
            Console.WriteLine(Min);
        }
    }
}
