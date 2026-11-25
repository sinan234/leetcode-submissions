public class Solution {
    public int NumIslands(char[][] grid) {
        if(grid == null || grid.Length ==0){
            return 0;
        }

        int rows = grid.Length;
        int cols = grid[0].Length;
        int res =0;

        for(int i =0;i<rows;i++){
            for(int j=0;j<cols; j++){
                if(grid[i][j] == '1'){
                    res ++;
                    DFS(i,j,grid, rows,cols);
                }
            }
        }
       return res;
    }

    private void DFS(int i,int j, char[][] grid, int rows,int cols){

        if (i < 0 || i >= rows || j < 0 || j >= cols || grid[i][j] == '0') {
    return;
}

        grid[i][j] ='0';

        DFS(i,j+1,grid, rows,cols);
        DFS(i+1,j,grid, rows,cols);
        DFS(i-1,j,grid, rows,cols);
        DFS(i,j-1,grid, rows,cols);
    }
}
