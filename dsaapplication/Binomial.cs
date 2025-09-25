using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class Binomial
    {
       public int Factorial(int n)
        {
            int fact = 1;

            for(int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            return fact;
        }


        public int nCr(int n, int r)
        {
            int fact_n = Factorial(n);
            int fact_r = Factorial(r);
            int factofnr = Factorial(n-r);

            return fact_n / (fact_r * factofnr);
        }
    }
}
