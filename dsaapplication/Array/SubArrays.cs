using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication.Array
{
    public class SubArrays
    {
        public int MaximumSubArrays(int[] arr)
        {
            //int maxSum = int.MinValue;

            //for(int start =  0; start < arr.Length; start++)
            //{
            //    for(int end = start;  end < arr.Length; end++)
            //    {
            //        int currentSum = 0;

            //        for(int i = start; i <= end; i++)
            //        {
            //            currentSum += arr[i];
            //        }

            //        maxSum = Math.Max(maxSum, currentSum);

            //        if(currentSum < 0)
            //        {
            //            currentSum = 0;
            //        }
            //    }
            //}
            //return maxSum;


            int currentSum = arr[0];
            int maxSum = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                currentSum = Math.Max(arr[i], currentSum + arr[i]);
                maxSum = Math.Max(maxSum, currentSum);
            }

            return maxSum;


        }
    }
}
