public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length ==0) return 0;
        Array.Sort(nums);
        int c =1;
        int max =1;

        for(int i=0;i<nums.Length-1;i++){

            if(nums[i] == nums[i+1]){
                continue;
            }
            else if(nums[i+1] == nums[i]+1)
            {
                c++;
                max= Math.Max(c,max);

            }
            else{
                c=1;
            }

        }

        return max;
    }
}
