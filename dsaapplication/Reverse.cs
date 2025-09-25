using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class Reverse
    {
        public void ReverseArr()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
             

            void ReverseArray(int[] arr,int start, int end)
            {
                if (start >= end)
                {
                    return;
                }

                int temp = arr[start];
                arr[start] = arr[end];
                arr[end] = temp;
                ReverseArray(arr, start+1, end-1);
            }
            ReverseArray(arr, 0, arr.Length - 1);
            Console.WriteLine(String.Join(",", arr));

        }
    }
}
