public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> d = new Dictionary<int,int>();

        for(int i=0;i<nums.Length;i++){
            int r = target - nums[i];

            if(d.ContainsKey(r)){
                return new int[] { d[r],i};
            }
            else{
                d.Add(nums[i], i);
            }
        }

        return new int[] {-1,-1};
    }
}
