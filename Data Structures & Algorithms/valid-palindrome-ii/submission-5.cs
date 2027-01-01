public class Solution {
    public bool ValidPalindrome(string s) {

        int left =0;
        int right = s.Length-1;

        while(left < right){
            if(s[left] != s[right]){
               return (IsPali(left+1, right, s) || IsPali(left, right-1, s)) ? true : false;
            }
            else{
                left++;
                right--;
            }

        }

        return true;
    }

    private bool IsPali(int left, int right, string s){
        while(left < right){
            if(s[left] != s[right]) return false;

            left++;
            right--;
        }

        return true;
    }
}