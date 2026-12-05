public class Solution {
    private int res =0;
    private int fc =0;
    private Queue<(int,int)> q = new Queue<(int,int)>();

    public int OrangesRotting(int[][] grid) {
        if(grid==null) return -1;

        int row = grid.Length;
        int col = grid[0].Length;

        for(int i=0;i<row;i++){
            for(int j=0;j<col;j++){
                if(grid[i][j] ==2){
                    q.Enqueue((i,j));
                }
                if(grid[i][j] ==1){
                    fc++;
                }
            }
        }

        if(fc==0) return 0;

        int[][] dirs = new int[][] {
            new int[] { 1, 0 },
            new int[] { -1, 0 },
            new int[] { 0, 1 },
            new int[] { 0, -1 }
        };


        while(q.Count > 0){
            int levelSize = q.Count;
            bool r=false;


            for (int k = 0; k < levelSize; k++) {
                var (rowa, colb) = q.Dequeue();

                foreach (var dir in dirs) {
                    int a = rowa + dir[0];
                    int b = colb + dir[1];

                    if (a < 0 || a >= row || b < 0 || b >= col || grid[a][b] != 1) {
                        continue;
                    }

                    grid[a][b] = 2;
                    fc--;
                    r = true;
                    q.Enqueue((a, b));
                }
            }

            if (r) {
                res++;
            }
        }

return fc == 0 ? res : -1;
    }
}

    
