public class Solution {
    List<List<int>> res = new List<List<int>>();

    public List<List<int>> PacificAtlantic(int[][] heights) {
        if(heights is null || heights.Length <=0) return null;

        int row = heights.Length;
        int col = heights[0].Length;

        bool[,] pacific = new bool[heights.Length, heights[0].Length];
        bool[,] atlantic = new bool[heights.Length, heights[0].Length];

        for(int i=0; i<row;i++){
            for(int j=0;j<col;j++){
                if((i==0 || j==0)){
                    DFS(i,j,row,col,pacific,heights);
                }
                 if(i==row-1 || j==col-1){
                    DFS(i,j,row,col,atlantic,heights);
                }
            }
        }

        for(int i=0; i<row;i++){
            for(int j=0;j<col;j++){
                if(pacific[i,j] == true && atlantic[i,j] == true){
                    res.Add(new List<int>{i,j});
                }
            }
        }

        return res;
    
    }

    private void DFS(int i,int j, int row,int col, bool[,]  pa,int[][] heights ){
        if(i<0 || j<0 || i>=row|| j>=col || pa[i,j] !=false){
            return;
        }

        pa[i,j] = true;

        if(i+1 < row && heights[i][j] <= heights[i+1][j]  && pa[i+1,j] == false){
            DFS(i+1,j,row,col,pa,heights);
        }

        if(i-1 >=0 && heights[i][j] <= heights[i-1][j]  && pa[i-1,j] == false){
            DFS(i-1,j,row,col,pa,heights);
        }

        if(j+1 <col &&  heights[i][j] <= heights[i][j+1]  && pa[i,j+1] == false){
            DFS(i,j+1,row,col,pa,heights);
        }


        if(j-1>=0 && heights[i][j] <= heights[i][j-1]  && pa[i,j-1] == false){
            DFS(i,j-1,row,col,pa,heights);
        }

    }
}
