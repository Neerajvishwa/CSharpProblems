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
    }
}
