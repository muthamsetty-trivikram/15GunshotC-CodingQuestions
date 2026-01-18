using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class BubbleSort
    {
        public BubbleSort() 
        {
            int[] arr = { 100, 44, 20 };

            for (int i = 0; i < arr.Length; i++) 
            {
                for(int j=i+1; j <arr.Length; j++)
                {
                    if(arr[i] > arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
            Console.WriteLine(arr);
        }
    }
}
