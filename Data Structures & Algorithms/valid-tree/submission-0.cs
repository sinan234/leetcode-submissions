public class Solution {
    public bool ValidTree(int n, int[][] edges) {
        if (edges.Length != n - 1) return false;
                if (n == 1) return true; // Single node with 0 edges is a valid tree
        Dictionary<int,List<int>> d = new Dictionary<int,List<int>>();

        foreach(var item in edges){
            int a = item[0];
            int b = item[1];

            if(!d.ContainsKey(a)){
                d[a] = new List<int>{b};
            }
            else{
                d[a].Add(b);
            }

            if(!d.ContainsKey(b)){
                d[b] = new List<int>{a};
            }
            else{
                d[b].Add(a);
            }
        }

        HashSet<int> h = new HashSet<int>();
        if (!d.ContainsKey(0)) return false;
        
        if (!Dfs(0, -1, d, h)) {
            return false;
        }

        // All n nodes must be reachable (1 connected component)
        return h.Count == n;
    }

private bool Dfs(int current, int parent, Dictionary<int, List<int>> adj, HashSet<int> visited) {
    visited.Add(current);

        foreach (int neighbor in adj[current]) {
            if (neighbor == parent) {
                // Ignore the edge leading back to the node we just came from
                continue;
            }

            if (visited.Contains(neighbor)) {
                // Reaching an already-visited non-parent node means a cycle exists
                return false;
            }

            if (!Dfs(neighbor, current, adj, visited)) {
                return false;
            }
        }

        return true;
    }
}
