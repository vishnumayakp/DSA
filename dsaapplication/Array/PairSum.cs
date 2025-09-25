using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication.Array
{
    public class PairSum
    {
        public List<int> PairOfSum(int[] nums, int target)
        {
            List<int> result = new List<int>();

            //for(int i = 0; i < nums.Length; i++)
            //{
            //    for(int j = i+1; j < nums.Length; j++)
            //    {
            //        if (nums[i] + nums[j] == target)
            //        {
            //            result.Add(i);
            //            result.Add(j);
            //        }
            //    }
            //}


            int start = 0;
            int end = nums.Length - 1;
           
            while (start < end)
            {
                int ps = nums[start] + nums[end];
                if ( ps > target)
                {
                    end--;
                }else if(ps < target)
                {
                    start++;
                }
                else
                {
                    result.Add(start);
                    result.Add(end);
                    break;
                }
            }
            return result;
        }
    }
}
