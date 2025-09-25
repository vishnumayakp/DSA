using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace dsaapplication
{
    public class FibonacciClass
    {
        public int Fibonnacci()
        {
            Console.WriteLine("Enter a Number");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num == 0) return 0;
            if(num == 1) return 1;

            int a = 0;
            int b = 1;
            int c = 0;

            for(int i = 2; i <= num; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }

            return b;
        }
    }
}
