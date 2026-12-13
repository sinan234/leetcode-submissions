public class Solution {
    public bool CanFinish(int numCourses, int[][] prerequisites) {
        if(numCourses == null || prerequisites == null) return false;
        Dictionary<int,List<int>> d = new Dictionary<int,List<int>>();

        foreach(var item in prerequisites){
            if(!d.ContainsKey(item[0])){
                d[item[0]]= new List<int>{item[1]};
            }
            else{
                d[item[0]].Add(item[1]);
            }
        }

        int[] state = new int[numCourses];

        for (int i = 0; i < numCourses; i++) {
            if (state[i] == 0) {
                if (!Dfs(i, d, state)) {
                    return false; // Cycle found
                }
            }
        }

        return true;
    }

private bool Dfs(int course, Dictionary<int, List<int>> adj, int[] state) {
        if (state[course] == 1) {
            return false; // Reached a course currently active on this path -> cycle
        }
        if (state[course] == 2) {
            return true;  // Already checked and confirmed safe
        }
    state[course] = 1; // Mark as Visiting

        if (adj.TryGetValue(course, out List<int> prereqs)) {
            foreach (int prereq in prereqs) {
                if (!Dfs(prereq, adj, state)) {
                    return false;
                }
            }
        }

        state[course] = 2; // Mark as Visited / safe
        return true;
}
}
