public class Solution {
            HashSet<int> h =new HashSet<int>();
        Dictionary<int,List<int>> d = new  Dictionary<int,List<int>>();
    public int CountComponents(int n, int[][] edges) {
        int res =0;


        foreach(var item in edges){
            if(!d.ContainsKey(item[0])){
                d[item[0]] = new List<int> {item[1]};
            }
            else if(d.ContainsKey(item[0])){
                d[item[0]].Add(item[1]);
            }
            if(!d.ContainsKey(item[1])){
                d[item[1]] = new List<int> {item[0]};
            }
            else if(d.ContainsKey(item[1])){
                d[item[1]].Add(item[0]);
            }
        }

for (int node = 0; node < n; node++)
{
            if(!h.Contains(node))
            {
                res++;
                DFS(node,edges);
            }
        }

        return res;
    }

    private void DFS(int item , int[][] edges){
        if(h.Contains(item)) return;
                        h.Add(item);

        if(d.TryGetValue(item, out List<int> items)){
            foreach(int i in items){

                DFS(i,edges);
            }
        }

    }
}
