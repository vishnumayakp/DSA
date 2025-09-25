using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication.Array
{
    public class Element
    {
        //public int MajorityElement(int[] nums)
        //{   
        //    int n = nums.Length;
        //    foreach (int i in nums)    // brutte-force Approach
        //    {
        //        int frequency = 0;

        //        foreach (int j in nums)
        //        {
        //            if (i == j)
        //            {
        //                frequency++;
        //            }
        //        }
        //        if (frequency > n / 2)
        //        {
        //            return i;
        //        }
        //    }
        //    return -1;
        //}

        //public int MajorityElement(int[] nums)
        //{
        //    int[] arr = nums.OrderBy(x => x).ToArray();

        //    int freq = 1; int ans = arr[0];

        //    for (int i = 1; i < arr.Length; i++)
        //    {
        //        if (arr[i] == arr[i - 1])     // Optimzed Algorithm
        //        {
        //            freq++;
        //        }
        //        else
        //        {
        //            freq = 1;
        //            ans = arr[i];
        //        }

        //        if(freq > arr.Length/2)
        //        {
        //            return arr[i];
        //        }
        //    }
        //    return ans;
        //}


        public int MajorityElement(int[] nums)
        {
            int freq = 0;
            int ans = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (freq == 0)
                {
                    ans = nums[i];
                }

                if (ans == nums[i])
                {
                    freq++;
                }
                else
                {
                    freq--;
                }
            }

            int count = 0;

            foreach (int i in nums)
            {
                if (i == ans)
                {
                    count++;
                }
            }
            if (count > nums.Length / 2)
            {
                return ans;
            }
            else
            {
                return -1;
            }
                return ans;

        }
    }
}
