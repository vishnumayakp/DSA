using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dsaapplication
{
    public class HomeWork
    {
        //public bool PowerOfTwo(int num)
        //{
        //    if (num < 1) return false;

        //    while (num%2==0)
        //    {
        //        num /= 2;
        //    }

        //    return num == 1;
        //}


        //public bool PowerOfTwo(int num)
        //{
        //    return (num>0) &&((num&(num-1))==0);


        //}

        //public int Reverse(int num)
        //{
        //    int reversed = 0;
        //   while (num > 0)
        //    {
        //       int rem = num % 10;
        //        reversed = reversed * 10 + rem;
        //        num /= 10;
        //    }
        //   return reversed;
        //}

        //public (int sum, int product) SumProduct(int[] arr)
        //{
        //    int sum = 0;
        //    int product = 1;

        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        sum += arr[i];
        //        product *= arr[i];
        //    }

        //    return (sum, product);
        //}

        //public int[] SwapProducts(int[] arr)
        //{
        //    int min = 0;
        //    int max = 0;
        //    for (int i = 1; i < arr.Length; i++)
        //    {
        //        if (arr[i] < arr[min])
        //        {
        //            min = i;

        //        }
        //        if (arr[i] > arr[max])
        //        {
        //            max = i;
        //        }
        //    }

        //    int temp = arr[min];
        //    arr[min] = arr[max];
        //    arr[max] = temp;


        //    return arr;
        //}

        //public void UniqueElements(int[] arr)
        //{


        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        bool isduplicate = false;

        //        for (int j = 0; j < arr.Length; j++)
        //        {
        //            if (i != j && arr[i] == arr[j])
        //            {
        //                isduplicate = true;
        //                break;
        //            }
        //        }

        //        if (!isduplicate)
        //        {
        //            Console.WriteLine("Array: " + arr[i] + " ");
        //        }
        //    }
        //    Console.WriteLine();
        //}

        //public void IntersectionOfArray(int[] arr1, int[] arr2)
        //{
        //    for (int i = 0; i < arr1.Length; i++)
        //    {
        //        for (int j = 0; j < arr2.Length; j++)
        //        {
        //            if (arr1[i] == arr2[j])
        //            {
        //                Console.WriteLine(arr1[i]);
        //                break;
        //            }
        //        }
        //    }
        //    Console.WriteLine();
        //}

        //public int SingleNumber(int[] arr)
        //{
        //    int result = 0;

        //    for(int i = 0; i < arr.Length; i++)
        //    {
        //        result =result ^ arr[i];
        //    }

        //    return result;
        //}

        //public List<int> ReverseArray(List<int> nums)
        //{
        //    int start = 0;
        //    int end = nums.Count - 1;

        //    while (start < end)
        //    {
        //        int temp = nums[start];
        //        nums[start] = nums[end];
        //        nums[end] = temp;

        //        start++;
        //        end--;
        //    }
        //    return nums;
        //}

        public void UniqueElements(List<int> arr)
        {
            for(int i = 0; i < arr.Count; i++)
            {
                bool isDuplicate = false;
                for (int j = 0; j < arr.Count; j++)
                {
                    if (i != j && arr[i] == arr[j])
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate)
                {
                    Console.WriteLine("Unique Elements are: " + arr[i]);
                }
                Console.WriteLine();
            }
        }
    }
}
