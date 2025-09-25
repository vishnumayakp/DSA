using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class Prime
    {
        //public void PrimeOrNot()
        //{
        //    Console.WriteLine("Enter a Number: ");
        //    int num = Convert.ToInt32(Console.ReadLine());

        //    int i = 2;
        //    bool isPrime = true;

        //    while (i < num)
        //    {
        //        if(num%i == 0)
        //        {
        //            isPrime = false;
        //            break;
        //        }
        //        i++;
        //    }

        //    if(isPrime)
        //    {
        //        Console.WriteLine("Prime Number");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Not a Prime Number");
        //    }
        //}


        public void PrimeOrNot()
        {
            Console.WriteLine("Enter a Number");
            int num = Convert.ToInt32(Console.ReadLine());
            bool isPrime = true;

            for (int i = 2; i < num - 1; i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                }
            }

            if (isPrime)
            {
                Console.WriteLine("Prime Number");
            }
            else
            {
                Console.WriteLine("Not prime");
            }
        }


        public void PrintPrimes()
        {
            Console.WriteLine("Enter a Number Range");
            int range = Convert.ToInt32(Console.ReadLine());

            for (int i = 2; i <= range; i++)
            {
                int count = 0;

                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0)
                    {
                        count++;
                    }
                }

                if (count == 2)
                {
                    Console.WriteLine(i);
                }
            }  
        }
    }
}
