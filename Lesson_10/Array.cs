using Lesson_10_Task2;
using Lesson_10_Task3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_10
{
    public class Array : Icalc, IOutput2, ICalc2
    {
        public int[] Arry { get; set; }


        public int Greater(int valueToCompare)
        {
            int say = 0;
            foreach (int i in Arry)
            {
                if (i > valueToCompare)
                    say++;
            }
            return say;
        }

        public int Less(int valueToCompare)
        {
            int say = 0;
            foreach (int i in Arry)
            {
                if (i < valueToCompare)
                    say++;
            }
            return say;
        }

        public void ShowEven()
        {
            foreach (int i in Arry)
            {
                if(i%2==0)
                    Console.WriteLine(i);
            }
        }

        public void ShowOdd()
        {
            foreach (int i in Arry)
            {
                if (i % 2 != 0)
                    Console.WriteLine(i);
            }
        }

        public int CountDistinct()
        {
            int unique = 0;

            foreach (var item in Arry)
            {
                int count = 0;
                foreach (var item1 in Arry)
                {
                    if(item == item1)
                        count++;
                }
                if(count == 1 )
                    unique++;
            }
            return unique;
            
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;
            foreach(var item in Arry)
            {
                if(item == valueToCompare)
                    count++;
            }
            return count;
        }
    }
}
