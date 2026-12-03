public class Solution {
    private const int INF = int.MaxValue;
    public void islandsAndTreasure(int[][] grid) {
        if (grid == null || grid.Length == 0 || grid[0].Length == 0) {
            return;
        }

        int r = grid.Length;
        int c = grid[0].Length;
        Queue<(int row, int col)> queue = new Queue<(int row, int col)>();

        // Start from every treasure/gate (0) simultaneously
        for (int i = 0; i < r; i++) {
            for (int j = 0; j < c; j++) {
                if (grid[i][j] == 0) {
                    queue.Enqueue((i, j));
                }
            }
        }

        int[][] dirs = new int[][] {
            new int[] { 1, 0 },
            new int[] { -1, 0 },
            new int[] { 0, 1 },
            new int[] { 0, -1 }
        };

        while(queue.Count > 0 ){
            var(row,col) = queue.Dequeue();

            foreach(var dir in dirs){
                int ni = row + dir[0];
                int nj = col + dir[1];
                if (ni < 0 || ni >= r || nj < 0 || nj >= c || grid[ni][nj] != INF) {
                    continue;
                }

                grid[ni][nj] = grid[row][col] + 1;
                queue.Enqueue((ni, nj));
            }
        }
    }

}
