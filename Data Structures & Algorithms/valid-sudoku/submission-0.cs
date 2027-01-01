public class Solution {
    public bool IsValidSudoku(char[][] board) {
        bool[,] rows = new bool [9,9];
        bool[,] cols = new bool [9,9];
        bool[,] box = new bool [9,9];

        int row = board.Length;
        int col = board[0].Length;

        for(int i =0; i<row;i++){
            for(int j=0;j<col;j++){
                if(board[i][j] == '.') continue;

                int num = board[i][j] - '1';
                int idx = (i/3) * 3 + (j/3);

                if(rows[i,num] || cols[j,num] || box[idx,num]){
                    return false;
                }

                rows[i,num] = true;
                cols[j,num] = true;
                box[idx,num] = true;
            }
        }

        return true;

    }
}
