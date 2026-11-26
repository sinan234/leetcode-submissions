public class Solution {
    private int max =0;

    public int MaxAreaOfIsland(int[][] grid) {
        if(grid.Length == 0) return 0;

        int row = grid.Length;
        int col = grid[0].Length;


        for(int i=0;i<row;i++){
            for(int j=0;j<col;j++){
                if(grid[i][j] ==1)
                {
                    int area= DFS(i,j,row,col,grid);
                    max = Math.Max(max,area);
                }
            }
        }
        
         return max;

    }

    private int DFS(int r,int c, int row,int col,int[][] grid){
        if(r<0 || c<0 || r>=row || c>=col || grid[r][c] != 1){
            return 0;
        }

        int count=1;

        grid[r][c] = 0;

        count+=DFS(r+1,c,row,col,grid);
        count+=DFS(r-1,c,row,col,grid);
        count+=DFS(r,c+1,row,col,grid);
        count+=DFS(r,c-1,row,col,grid);

        return count;
    }
}
