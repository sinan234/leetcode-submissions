public class Solution {
    public string MergeAlternately(string word1, string word2) {
        int left =0;
        int right = word1.Length + word2.Length;
        StringBuilder sb = new StringBuilder();

        while(left < right){
            if(left < word1.Length){
                sb.Append(word1[left]);
            }
            if(left < word2.Length){
                sb.Append(word2[left]);
            }
            left++;
        }

        return sb.ToString();
    }
}