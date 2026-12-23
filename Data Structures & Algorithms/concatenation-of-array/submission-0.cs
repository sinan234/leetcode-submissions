public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int n = nums.Length;
        if(n==0) return new int[0];

        int[] res = new int[2*n];

        int j=0;
        int k=0;

        while(j<res.Length){
            res[j] = nums[k];

            j++;
            k++;

            if(k == n){
                k=0;
            }
        }

        return res;
    }
}