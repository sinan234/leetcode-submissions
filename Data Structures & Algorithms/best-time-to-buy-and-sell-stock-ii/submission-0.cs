public class Solution {
    public int MaxProfit(int[] prices) {
        int min = prices[0];
        int max =0;

        for(int i =0 ;i<prices.Length;i++){

            if(i > 0 && prices[i] > prices[i-1]){
                max+= prices[i] - prices[i-1];
            }

        }

        return max;
    }
}