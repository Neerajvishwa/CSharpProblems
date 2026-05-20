using System.Net.Http.Headers;

namespace ArraysRelated
{
    public static class ArrayProblems
    {
        public static int[] ReverseArray(int[] nums)
        {
            int[] reverseArray = new int[nums.Length];
            for(int i=0;i<nums.Length;i++)
            {
                reverseArray[i] = nums[nums.Length-1-i];
            } 
            return reverseArray;
        }
    
    public static int MaxElement(int[] nums)
        {
            int max = nums[0];
        foreach(int num in nums)
            {
                if(num > max)
                {
                    max= num;
                }
            }
            return max;
        }
    public static int MinElement(int[] nums)
        {
            int min = nums[0];
            foreach(int num in nums)
            {
                if(num<min)
                min=num;
            }
            return min;
        }

}}
