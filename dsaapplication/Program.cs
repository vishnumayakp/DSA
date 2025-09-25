using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using dsaapplication.Array;

namespace dsaapplication
{
    public class Program
    {
        static void Main(string[] args)
        {
            //printNum num = new printNum();

            //num.Print();

            //Sum sum = new Sum();
            //sum.AddNumbers();

            //FindMaxmum find = new FindMaxmum();
            //find.Maximum();

            //Reverse reverse = new Reverse();
            //reverse.ReverseArr();

            //SumOfNnaturalNumbers sumOfNnatural = new SumOfNnaturalNumbers();

            //Console.WriteLine("Enter a Number :");
            //int n = Convert.ToInt32(Console.ReadLine());

            //int result = sumOfNnatural.sum(n);
            //Console.WriteLine($"Sum of N natural Number is {result} ");

            //Calculator calculator = new Calculator();
            //calculator.Calculate();

            //IFELSE ifelse = new IFELSE();
            //ifelse.LowerCaseOrUpperCase();

            //Prime prime = new Prime();
            //prime.PrimeOrNot();

            //Prime prime = new Prime();
            //prime.PrintPrimes();

            //NormalStar normalStar = new NormalStar();
            //normalStar.Star();

            //FactorialClass factorial = new FactorialClass();
            //factorial.Factorial();

            //Pattern pattern = new Pattern();
            //pattern.NumPattern();


            //Binomial binomial = new Binomial();
            //int n = 8; int r = 2;
            //int result =  binomial.nCr(n, r);
            //Console.WriteLine(result);

            //FibonacciClass fibonacciClass = new FibonacciClass();
            //int result = fibonacciClass.Fibonnacci();
            //Console.WriteLine(result);

            //NumberConversion numberConversion = new NumberConversion();
            //int n = 10110
            //    ;
            //int result = numberConversion.decimalTOBinary(n);
            //Console.WriteLine(result);

            /* HomeWork homeWork = new HomeWork();
             int num = 125;
             int result = homeWork.Reverse(num);
             Console.WriteLine(result);*/

            //LinearSearch linearSearch = new LinearSearch();
            //int[] arr = { 4, 2, 7, 8, 1, 2, 5 };
            //int size = 7;
            //linearSearch.ReverseArray(arr, size);

            //for(int i = 0; i < size; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}

            //SmallestLargest smallest = new SmallestLargest();
            //int[] arr = { 4, 2, 7, 8, 1, 2, 5 };
            //int result = smallest.Largest(arr);
            //Console.WriteLine(result);


            //LinearSearch linearSearch = new LinearSearch();
            //int[] arr = { 4, 2, 7, 8, 1, 2, 5 };
            //(int sum, int product) = linearSearch.SumProduct(arr);
            //Console.WriteLine($"Sum = {sum} Product = {product}");

            //LinearSearch linearSearch = new LinearSearch();
            //int[] arr = { 4, 2, 7, 8, 1, 2, 5 };
            //linearSearch.SwapProducts(arr);

            //Console.WriteLine("Array after sorting: " + String.Join(", ", arr));


            //LinearSearch linearSearch = new LinearSearch();
            //int[] arr = { 4, 2, 7, 8, 1, 2, 5, 4, 8 };
            // linearSearch.UniqueElements(arr);
            //Console.WriteLine(arr);

            //LinearSearch linearSearch = new LinearSearch();
            //int[] arr1 = { 4, 2, 7, 8, 1, 2, 5, 4, 8 };
            //int[] arr2 = { 4,3,10,6,8, };

            //linearSearch.IntersectionOfArray(arr1 , arr2);
            //Console.WriteLine("Original array: " + string.Join(", ", arr1));
            //Console.WriteLine("Original array: " + string.Join(", ", arr2));

            //HomeWork homeWork = new HomeWork();
            //List<int> nums = [4, 1, 2, 1, 2,3];
            //homeWork.UniqueElements(nums);
            //Console.WriteLine(nums);

            //SubArrays subArrays = new SubArrays();
            //int[] arr = [3,-4,5,4,-1,7,-8];
            //int result = subArrays.MaximumSubArrays(arr);
            //Console.WriteLine(result);

            //PairSum pairSum = new PairSum();
            //int[] nums = [2, 7, 11, 15];
            //int target = 13;
            //List<int> result = pairSum.PairOfSum(nums, target);
            //Console.WriteLine("Result : "+ String.Join(", ",result));

            Element element = new Element();
            int[] nums = { 4, 2, 7,  8, 4 , 4, 4, };
            int result = element.MajorityElement(nums);
            Console.WriteLine(result);

        }

    }
}
