public class NumMatrix {

    private int[,] dp;

    public NumMatrix(int[][] matrix) {
        int row = matrix.Length;
        int col = matrix[0].Length;

        dp = new int[row+1,col+1];

        for(int i =0;i<row;i++){
            for(int j=0;j<col;j++){
                dp[i+1,j+1] = matrix[i][j] 
                                 + dp[i, j + 1]      // Box above
                                 + dp[i + 1, j]      // Box left
                                 - dp[i, j];   
                          
            }
        }
    }
    
    public int SumRegion(int row1, int col1, int row2, int col2) {
        return dp[row2 + 1, col2 +1] -
               dp[row1 , col2+1] -
               dp[row2+1, col1] +
               dp[row1,col1] ;

            
    }
}

/**
 * Your NumMatrix object will be instantiated and called as such:
 * NumMatrix obj = new NumMatrix(matrix);
 * int param_1 = obj.SumRegion(row1,col1,row2,col2);
 */