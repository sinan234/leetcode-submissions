public class Solution {
    public int Rob(int[] nums) {
        if(nums.Length ==1) return nums[0];

        int a = Result(nums[0..^1]);
        int b =  Result(nums[1..]); 
       
       return Math.Max(a,b);

    }

    private int Result(int[] nums, int prev1=0,int prev2=0){
        for(int i=0;i<nums.Length;i++){
            int curr = Math.Max(prev1,prev2+nums[i]);

            prev2=prev1;
            prev1=curr;
        }
        return prev1;
    }
}
