public class Solution {
    public int Rob(int[] nums) {
        int a =0;
        int b = 0;

        for(int i = 0; i<nums.Length;i++){
            int current = Math.Max(a, b+nums[i]);

            b=a;
            a=current;
        }

        return a;
    }
}
