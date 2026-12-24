public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        StringBuilder res = new StringBuilder();

        if(strs.Length == 1) return strs[0];

        string start = strs[0];
        

        for(int i =0; i< strs[0].Length;i++){
            int count = 1;
            for(int j=1;j<strs.Length;j++){
                if(i<strs[j].Length && start[i] == strs[j][i]){
                    count++;
                }
            }

            if(count == strs. Length) res.Append(start[i]);
            else{
                break;
            }

            

        }
        return res.ToString();
    }

     
}