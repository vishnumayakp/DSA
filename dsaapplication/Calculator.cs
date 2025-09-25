using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace dsaapplication
{
    public class Calculator
    {
        public void Calculate()
        {
            Console.WriteLine("Simple Calculator");
            Console.WriteLine("Enter First Number");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter Operator +, -, *, /, % ");
            char op = Convert.ToChar(Console.ReadLine());

            Console.WriteLine("Enter Second Number");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;

            switch(op)
            {
                case '+':
                    result = num1 + num2;
                    break;

                case '-':
                    result = num1 - num2;
                    break;

                case '*':
                    result = num1 * num2;
                    break;

                case '/':
                    if (num1 != 0)
                        result = num1 / num2;

                    else
                        Console.WriteLine("Division is Not possible with 0");
                    break;


                case '%':
                    result = num1 % num2;
                    break;

                default:
                    Console.WriteLine("Invalid Operator");
                    break;
            }

            Console.WriteLine("Result :" + result);



        }

    }
}
