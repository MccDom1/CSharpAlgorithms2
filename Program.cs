using System;

namespace CSharpAlgorithms2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // Question 1: Find the Added Letter
            // -------------------------------
            Console.Write("Enter string s: ");
            string s = Console.ReadLine() ?? "";

            Console.Write("Enter string t: ");
            string t = Console.ReadLine() ?? "";

            char added = FindTheDifference(s, t);
            Console.WriteLine("Added letter: " + added);

            Console.WriteLine();

            // -------------------------------
            // Question 2: Merge Sorted Arrays
            // -------------------------------
            int[] nums1 = { 1, 2, 3, 0, 0, 0 };
            int m = 3;
            int[] nums2 = { 2, 5, 6 };
            int n = 3;

            Merge(nums1, m, nums2, n);

            Console.WriteLine("Merged array: [" + string.Join(",", nums1) + "]");
        }

        // ----------------------------------------
        // Q1: Return the added letter
        static char FindTheDifference(string s, string t)
        {
            int result = 0;

            foreach (char c in s)
                result ^= c;

            foreach (char c in t)
                result ^= c;

            return (char)result;
        }

        // ----------------------------------------
        // Q2: Merge nums2 into nums1 in-place
        static void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            int i = m - 1;         // last valid index in nums1
            int j = n - 1;         // last index in nums2
            int k = m + n - 1;     // last total index in nums1

            while (i >= 0 && j >= 0)
            {
                if (nums1[i] > nums2[j])
                {
                    nums1[k] = nums1[i];
                    i--;
                }
                else
                {
                    nums1[k] = nums2[j];
                    j--;
                }
                k--;
            }

            // If nums2 still has elements, copy them
            while (j >= 0)
            {
                nums1[k] = nums2[j];
                j--;
                k--;
            }
        }
    }
}