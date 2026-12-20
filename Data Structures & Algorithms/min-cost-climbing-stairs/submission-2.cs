public class Solution {
    public int MinCostClimbingStairs(int[] cost) {

        int two = cost[0];
        int one = cost[1];

        for(int i=2;i<cost.Length;i++){
            int curr = cost[i] + Math.Min(one, two);

            two = one;
            one = curr;
        }

        return Math.Min(one,two);
    }
}
