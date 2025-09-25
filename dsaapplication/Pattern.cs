using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class Pattern
    {
        //public void NumPattern()
        //{
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        for (int j = 1; j <= 5; j++)
        //        {
        //            Console.Write(j + " ");
        //        }
        //        Console.WriteLine();
        //    }
        //}



        //public void NumPattern()
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        for (int j = 0; j < 5; j++)
        //        {
        //            Console.Write((char)('A' + j) + " ");
        //        }
        //        Console.WriteLine();
        //    }
        //}


        //public void NumPattern()
        //{
        //    int num = 1;
        //    for (int i = 1; i <= 3; i++)
        //    {
        //        for (int j = 1; j <= 3; j++)
        //        {
        //            Console.Write(num + " ");
        //            num++;
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int num = 65;
        //    for (int i = 1; i <= 3; i++)
        //    {
        //        for (int j = 1; j <= 3; j++)
        //        {
        //            Console.Write((char)num + " ");
        //            num++;
        //        }
        //        Console.WriteLine();
        //    }
        //}


        //public void NumPattern()
        //{
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        for (int j = 1; j <= i; j++)
        //        {
        //            Console.Write("* ");
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        for (int j = 1; j <= i; j++)
        //        {
        //            Console.Write(i + " ");
        //        }
        //        Console.WriteLine();
        //    }
        //}


        //public void NumPattern()
        //{
        //    int num = 65;
        //    for (int i = 0; i < 5; i++)
        //    {
        //        for (int j = 0; j < i+1; j++)
        //        {
        //            Console.Write((char)(num + i)+ " ");
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int num = 65;
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        for (int j = 1; j <= i; j++)
        //        {
        //            Console.Write(j + " ");
        //        }
        //        Console.WriteLine();
        //    }
        //}


        //public void NumPattern()
        //{
        //    int row = 5;

        //    for(int i = 1; i <= row; i++)
        //    {

        //        for(int j=i; j>=1; j--)
        //        {
        //            Console.Write(j+ " ");
        //        }

        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int row = 5;

        //    for (int i = 1; i <= row; i++)
        //    {

        //        for (int j = i; j >= 1; j--)
        //        {
        //            Console.Write(j + " ");
        //        }

        //        Console.WriteLine();
        //    }
        //}


        /*public void NumPattern()
        {
            int row = 5;
            int num = 1;

            for (int i = 1; i <= row; i++)
            {

                for (int j = i; j >= 1; j--)
                {
                    Console.Write(num + " ");
                    num++;
                }

                Console.WriteLine();
            }
        }*/

        //public void NumPattern()
        //{
        //    int row = 5;
        //    int character = 64;

        //    for (int i = 1; i <= row; i++)
        //    {

        //        for (int j = i; j >= 1; j--)
        //        {
        //            Console.Write((char)(character + j)+" ");
        //        }

        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int row = 5;


        //    for (int i = 1; i <= row; i++)
        //    {

        //        for(int s=1;  s <= i; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        for (int j = i; j <=row; j++)
        //        {
        //            Console.Write(i);
        //        }

        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int row = 5;


        //    for (int i = 1; i <= row; i++)
        //    {

        //        for (int s = 1; s <= i; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        for (int j = i; j <= row; j++)
        //        {
        //            Console.Write((char)('A' - 1 + i));
        //        }

        //        Console.WriteLine();
        //    }
        //}


        //public void NumPattern()
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        for(int s =0; s<5-i-1; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        for (int j = 1; j <=i+1; j++)
        //        {
        //            Console.Write(j);
        //        }

        //        for (int j = i; j >0; j--)
        //        {
        //            Console.Write(j);
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public void NumPattern()
        //{
        //    int row = 5;

        //    for (int i = 0; i < row; i++)
        //    {

        //        for (int s = 0; s < row - i - 1; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        Console.Write("*");

        //        if (i != 0)
        //        {
        //            for (int j = 0; j < 2 * i - 1; j++)
        //            {
        //                Console.Write(" ");
        //            }
        //            Console.Write("*");
        //        }

        //        Console.WriteLine();
        //    }

        //    for (int i = row - 2; i >= 0; i--)
        //    {
        //        for (int s = 0; s < row - i - 1; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        Console.Write("*");

        //        if (i != 0)
        //        {
        //            for (int j = 0; j < 2 * i - 1; j++)
        //            {
        //                Console.Write(" ");
        //            }
        //            Console.Write("*");
        //        }

        //        Console.WriteLine();

        //    }
        //}



        public void NumPattern()
        {
            int row = 5;

            for (int i = 1; i <= row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }

                for (int k = 1; k <= 2 * (row - i); k++)
                {
                    Console.Write(" ");
                }

                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }


            for(int i = row-1;i >= 1; i--)
            {
                for(int j = 1;j <= i; j++)
                {
                    Console.Write("*");
                }

                for( int k = 1;k <= 2 * (row - i); k++)
                {
                    Console.Write(" ");
                }

                for(int j =1;j <= i; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }
    }
}
 