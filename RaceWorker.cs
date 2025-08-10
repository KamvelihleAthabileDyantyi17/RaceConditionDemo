using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaceConditionDemo
{
   public class RaceWorker
    {
        public static int counter = 0;

        public void Increment()
        {
            for (int i = 0; i < 1000; i++)
            {
                // Simulate some work
                System.Threading.Thread.Sleep(1);
                counter++;
            }
        }
    }
}
