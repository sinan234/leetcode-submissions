public class Solution {
    public int[] SortArray(int[] nums) {
        if(nums.Length == 1) return nums;
        
        int[] temp = new int[nums.Length];
        MergeSort(nums,temp,0,nums.Length-1);
        return nums;
    }

    private void MergeSort(int [] nums , int[] temp, int left, int right){
        if(left >= right) return;

        int mid = left + (right - left)/2;

        MergeSort(nums, temp, left, mid);
        MergeSort(nums, temp, mid+1, right);
        Merge(nums,temp, mid, left, right); 
    }

    private void Merge(int[] nums, int [] temp, int mid, int left, int right){
        int i = left;
        int j = mid+1;
        int k = left;

        while(i<=mid  && j <=right){
            if(nums[i] <= nums[j]){
                temp[k++] = nums[i++];
            }
            else{
temp[k++] = nums[j++];
            }
        }

        while(i<=mid){
            temp[k++] = nums[i++];
        }

        while(j<=right){
temp[k++] = nums[j++];
        }

        for(int id =left;id<=right;id++){
            nums[id] = temp[id];
        }
    }
    
}