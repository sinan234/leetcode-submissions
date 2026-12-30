public class Solution {
    public int FirstMissingPositive(int[] nums) {
        int minpositive = 1;

        HashSet<int> h = new HashSet<int> (nums);

        for(int i= 0;i<nums.Length;i++){
            if(!h.Contains(minpositive)){
                return minpositive;
            }
            else{
                minpositive ++;
            }
        }

        return minpositive;
    }
}