public class Solution {
    public int MajorityElement(int[] nums) {
        int c = 0; 
        int res =0;

        for(int i=0;i<nums.Length;i++){
            if(c==0){
                res = nums[i];
            }

            if(nums[i] == res) c++;
            else c--;
        }

        return res;

    }
}