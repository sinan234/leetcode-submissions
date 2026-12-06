public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> h = new HashSet<int>();

        foreach(int i in  nums){
            if(h.Contains(i)){
                return true;
            }
            else{
                h.Add(i);
            }
        }

        return false;
    }
}