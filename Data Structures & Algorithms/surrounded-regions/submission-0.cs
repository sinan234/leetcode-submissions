public class Solution {
    public void Solve(char[][] board) {
        if(board ==null) return;

        int row = board.Length;
        int col = board[0].Length;


        for (int r = 0; r < row; r++) {
            if (board[r][0] == 'O') DFS(r, 0, row, col, board);
            if (board[r][col - 1] == 'O') DFS(r, col - 1, row, col, board);
        }

        for (int c = 0; c < col; c++) {
            if (board[0][c] == 'O') DFS(0, c, row, col, board);
            if (board[row - 1][c] == 'O') DFS(row - 1, c, row, col, board);
        }

        for(int i=0; i<row; i++){
            for(int j=0; j<col;j++){
                if(board[i][j] == 'O'){
                    board[i][j] = 'X';
                }
                else if(board[i][j] == '#'){
                    board[i][j] = 'O';
                }
            }
        }

       
    }

    private void DFS(int i,int j, int row, int col, char[][] grid){
            if(i<0 || i>=row || j<0 || j>=col || grid[i][j] !='O'){
                return;
            }

            grid[i][j] ='#';

            DFS(i+1,j,row,col,grid);
            DFS(i-1,j,row,col,grid);
            DFS(i,j+1,row,col,grid);
            DFS(i,j-1,row,col,grid);

    }
}
