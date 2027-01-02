public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int read =1;
        int write =1;

        while(read < nums.Length){
            if(nums[read] != nums[read-1]){
                nums[write] = nums[read];
                write++;
            }
            read++;
        }

        return write;
    }
}