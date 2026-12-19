public class Solution {
    public int ClimbStairs(int n) {
        if (n <= 2) return n;

        int twoStepsBack = 1; // Represents step 1
        int oneStepBack = 2;  // Represents step 2

        for (int i = 3; i <= n; i++) {
            int current = oneStepBack + twoStepsBack;
            
            // Slide the window forward for the next step
            twoStepsBack = oneStepBack;
            oneStepBack = current;
        }

        return oneStepBack;
    }
}
