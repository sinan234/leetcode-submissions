public class Solution {
    public List<int> MajorityElement(int[] nums) {
        List<int> res = new List<int>();
        int cand1=0,cand2=0,count1=0,count2=0;

        foreach(int i in  nums){
            if(i == cand1){
                count1++;
            }
            else if(i == cand2){
                count2 ++;
            }
            else if(count1 ==0){
                cand1 = i;
                count1++;
            }
            else if(count2 == 0){
                cand2 = i;
                count2 ++;
            }
            else{
                count1--;
                count2--;
            }
        }

        count1=0;
        count2=0;

        foreach(int i in nums){
            if(i == cand1) count1++;
            else if(i== cand2) count2 ++;
        }

        if(count1 > nums.Length/3) res.Add(cand1);
        if(count2 > nums.Length/3) res.Add(cand2);



        return res;
    }
}