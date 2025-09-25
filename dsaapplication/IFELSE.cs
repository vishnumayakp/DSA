using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class IFELSE
    {
        //public void LowerCaseOrUpperCase()
        //{
        //    Console.WriteLine("Enter a Letter :");
        //    char character = Convert.ToChar(Console.ReadLine());

        //    if(character >= 'a' && character <='z')
        //    {
        //        Console.WriteLine(character + "is Lowercase");

        //    }
        //    else if(character >= 'A' && character <= 'Z')
        //    {
        //        Console.WriteLine(character + "is UpperCase");
        //    }
        //    else
        //    {
        //        Console.WriteLine(character + "Is not a Alphabet");
        //    }

        //}

        //public void LowerCaseOrUpperCase()
        //{
        //    Console.WriteLine("Enter a Letter :");
        //    char character = Convert.ToChar(Console.ReadLine());

        //    if ((int)character >=65 && (int)character <= 90)
        //    {
        //        Console.WriteLine(character + "is Uppercase");

        //    }
        //    else if ((int)character >= 97 && (int)character <= 122)
        //    {
        //        Console.WriteLine(character + "is LowerCase");
        //    }
        //    else
        //    {
        //        Console.WriteLine(character + "Is not a Alphabet");
        //    }

        //}



        public void LowerCaseOrUpperCase()
        {
            Console.WriteLine("Enter a Letter :");
            char character = Convert.ToChar(Console.ReadLine());

            if (char.IsLower(character))
            {
                Console.WriteLine(character   + " " + "is Lowercase");

            }
            else if (char.IsUpper(character))
            {
                Console.WriteLine(character  + " " + "is UpperCase");
            }
            else
            {
                Console.WriteLine(character   + " " + "Is not a Alphabet");
            }

        }
    }
}
