public class Solution {
    public void SortColors(int[] nums) {
        List<int>[] bucket = new List<int>[3];

        for(int i =0;i<3;i++){
            bucket[i] = new List<int>();
        }

        foreach(int i in nums){
            bucket[i].Add(i);
        }

        int k=0;
        for(int i=0;i<3;i++){
            for(int j=0;j<bucket[i].Count;j++){
                nums[k++] = bucket[i][j];
            }
        }

    }
}