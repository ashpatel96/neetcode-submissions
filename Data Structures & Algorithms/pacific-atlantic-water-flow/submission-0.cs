public class Solution {
    private readonly int[][] dirs = new int[][] {
        new int[] {0, 1},
        new int[] {0, -1},
        new int[] {1, 0},
        new int[] {-1, 0}
    };
    public List<List<int>> PacificAtlantic(int[][] heights) {
        
        int m = heights.Length, n = heights[0].Length;

        bool[][] pacificVisited = new bool[m][];
        bool[][] atlanticVisited = new bool[m][];

        for(int r = 0; r < m; r++){
            pacificVisited[r] = new bool[n];
            atlanticVisited[r] = new bool[n];
        }

        // pacific border
        for(int r = 0; r < m; r++){
            DFS(r, 0, heights, pacificVisited);
        }
        for(int c = 0; c < n; c++){
            DFS(0, c, heights, pacificVisited);
        }

        //atlantic border
        for(int r = 0; r < m; r++){
            DFS(r, n-1, heights, atlanticVisited);
        }
        for(int c = 0; c < n; c++){
            DFS(m-1, c, heights, atlanticVisited);
        }

        List<List<int>> result = new List<List<int>>();

        for(int r = 0; r < m; r++){
            for(int c = 0; c < n; c++){
                if(pacificVisited[r][c] && atlanticVisited[r][c]){
                    var cell = new List<int>();
                    cell.Add(r);
                    cell.Add(c);

                    result.Add(cell);
                }
            }
        }
        return result;
    }
    private void DFS(int row, int col, int[][] heights, bool[][] visited){
        if (visited[row][col])
            return;
        visited[row][col] = true;
        
        foreach(var dir in dirs){
            int nr = row + dir[0];
            int nc = col + dir[1];
            
            if (nr < 0 || nr >= heights.Length ||  
                nc < 0 || nc >= heights[0].Length || 
                visited[nr][nc] || 
                heights[nr][nc] < heights[row][col])
            {
                continue;
            }
            DFS(nr, nc, heights, visited);
        }       
    }
}
