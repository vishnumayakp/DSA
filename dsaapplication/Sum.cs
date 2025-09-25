using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class Sum
    {
        //public void AddNumbers()
        //{
        //    int[] numbers = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, };
        //    int sum = 0;

        //    for (int i = 0; i < numbers.Length; i++)
        //    {
        //        sum += numbers[i];
        //    }

        //    Console.WriteLine(sum);
        //}

        //public void AddNumbers()
        //{
        //    Console.WriteLine("Enter Limit");
        //    int count=Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;

        //    for(int i=0; i<=count;i++)
        //    {
        //        if (i % 2 != 0)
        //        {
        //            sum += i;
        //        }
        //    }

        //    Console.WriteLine(sum);
        //}


        //public void AddNumbers()
        //{
        //    Console.WriteLine("Enter Number");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;

        //    for(int i = 0; i <= n; i++)
        //    {
        //        if (i % 3 == 0)
        //        {
        //            sum +=i;
        //        }
        //    }
        //    Console.WriteLine("Sum is : " + sum);
        //}

        //public void AddNumbers()
        //{
        //    Console.WriteLine("Enter Number");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;
        //    int i = 1;

        //    while (i<=n)
        //    {
        //        if(i%3==0)
        //        {
        //            sum += i;

        //        }
        //        i++;
        //    }
        //    Console.WriteLine("Sum is : " + sum);
        //}


        //public void AddNumbers()
        //{
        //    Console.WriteLine("Enter Number");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;
        //    int i = 1;

        //    while (i<=n)
        //    {
        //        if (i % 2 != 0)
        //        {
        //            sum += i;
        //        }
        //        i++;
        //    }
        //    Console.WriteLine("Sum is : " + sum);
        //}

        //public void AddNumbers()
        //{
        //    Console.WriteLine("Enter Number");
        //    int n = Convert.ToInt32(Console.ReadLine());
        //    int sum = 0;
        //    int i = 1;

        //    while (i <= n)
        //    {
        //        if (i % 2 == 0)
        //        {
        //            sum += i;
        //        }
        //        i++;
        //    }
        //    Console.WriteLine("Sum is : " + sum);
        //}

        //public void AddNumbers()
        //{
        //    int num = 324;
        //    int sum = 0;
        //    int [] digit = num.ToString()
        //                    .Select(x => int.Parse(x.ToString()))
        //                    .ToArray();

        //    for(int i = 0; i < digit.Length; i++)
        //    {
        //        sum+= digit[i];
        //    }

        //    Console.WriteLine("Sum is : " + sum);
        //}

        public void AddNumbers()
        {

            int sum = 0;
            int num = 14;

            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            Console.WriteLine("Sum is : " + sum);
        }

    }
}
