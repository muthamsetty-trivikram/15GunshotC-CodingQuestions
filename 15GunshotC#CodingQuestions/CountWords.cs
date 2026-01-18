using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15GunshotC_CodingQuestions
{
    public class CountWords
    {
        public CountWords() 
        {
            string text = "Hi My Name is Vikram";
            int Count = 0;
            for(int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ')
                {
                    Count++;
                }
            }
            Console.WriteLine(Count);
        }

    }
}
