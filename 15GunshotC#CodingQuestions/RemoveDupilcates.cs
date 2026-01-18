using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class RemoveDupilcates
    {
        public RemoveDupilcates() 
        {
            int[] num = [1, 2, 2, 3, 3, 4, 4];
            int [] nums = new int[num.Length];
            int index = 0;

            for (int i = 0; i < num.Length; i++) 
            {

                bool isBool = false;
                for(int j=0; j< index; j++)
                {
                    if (nums[j] == num[i])
                    {
                        isBool = true;
                        break;
                    }
                }
                if (!isBool)
                {
                    nums[index] = num[i];
                    index++;
                }

            }
           
            

        }
    }
}
