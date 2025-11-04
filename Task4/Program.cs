using System;

namespace ArrayExample
{
    class Program
    {
        static void Main()
        {
            // Create an array with 5 favorite numbers
            int[] nums = { 9, 2, 7, 4, 1 };

            // Sort the array in ascending order
            Array.Sort(nums);

            // Reverse the array (to descending order)
            Array.Reverse(nums);

            // Print all array elements
            Console.WriteLine("Array elements:");
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine(nums[i]);
            }

            // Find the position of a specific number (7)
            int pos = Array.IndexOf(nums, 7);
            Console.WriteLine("Position of 7: " + pos);
        }
    }
}
