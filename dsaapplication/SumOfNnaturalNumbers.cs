using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class SumOfNnaturalNumbers
    {
        public int sum(int n)
        {
            int sum =0;

            for(int i = 0; i <= n; i++)
            {
                sum += i;
            }
            return sum;
        }
    }
}
