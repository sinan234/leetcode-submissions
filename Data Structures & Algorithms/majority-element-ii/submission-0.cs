public class Solution {
    public List<int> MajorityElement(int[] nums) {
        Dictionary<int,int> d = new Dictionary<int,int>();
        List<int> res = new List<int>();

        foreach(int i in nums){
            if(!d.ContainsKey(i)){
                d[i] =1;
            }
            else{
                d[i]++;
            }
        }

        foreach(var item in d){
            if(item.Value > nums.Length / 3){
                res.Add(item.Key);
            }
        }

        return res;
    }
}