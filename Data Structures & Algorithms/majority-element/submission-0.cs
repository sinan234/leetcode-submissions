public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary <int,int> d = new Dictionary<int,int>();
        int maxcount = 0; 
        int res =0;

        foreach(int i in nums){
            if(!d.ContainsKey(i)){
                d[i] =1;
            }
            else{
                d[i]++;
            }

            if(d[i] > maxcount){
                maxcount = d[i];
                res = i;
            }
        }

        return res;

    }
}