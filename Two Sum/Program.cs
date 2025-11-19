using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Two_Sum
{
    public class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            int size = nums.Length;
            for (int i = 0; i < size; i++)
            {
                for (int j = i + 1; j < size; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        int[] result = new int[] { i, j };
                        return result;
                    }
                }
            }
            throw new Exception();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] testNums = { 1, 6, 12, 17, 24, 28, 30 };
            int target = 52;

            Solution solver = new Solution();
            int[] result = solver.TwoSum(testNums, target);

            foreach (int nums in result)
            {
                Console.WriteLine(nums);
            }
        }
    }
}
