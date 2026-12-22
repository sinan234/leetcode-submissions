public class Solution {
    public string LongestPalindrome(string s) {
        int n = s.Length;
        int max = 1;
        int start=0;
        if(n ==0) return string.Empty;

        bool[,] dp = new bool [n,n];

        for(int i=n-1;i>=0;i--){
            for(int j=0;j<n;j++){
                if(s[i] == s[j]){
                    if(j-i <=2 || dp[i+1,j-1]){
                        dp[i,j] = true;

                        if(j-i+1 > max){
                            max=j-i+1;
                            start =i;
                        }
                    }
                }
            }
        }

        return s.Substring(start,max);
    }
}
