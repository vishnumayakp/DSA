using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication.Array
{
    public class SmallestLargest
    {
        //public int Smallest(int[] arr)
        //{
        //    int smallest = 0;

        //    for(int i=0;  i<arr.Length; i++)
        //    {
        //        if (arr[i] < arr[smallest])
        //        {
        //            smallest = i;
        //        }
        //    }
        //    return smallest;
        //}


        public int Largest(int[] arr)
        {
            int smallest = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > arr[smallest])
                {
                    smallest = i;
                }
            }
            return smallest;
        }
    }
}
