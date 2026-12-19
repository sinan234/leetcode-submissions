public class Solution {
    public int[] FindRedundantConnection(int[][] edges) {
        int n = edges.Length;
        int[] parent = new int[n+1];

        for(int i=1;i<=n;i++){
            parent [i] =i;
        }

        foreach(var item in edges){
            int u =item[0];
            int v = item[1];

            int bossu = Find(u,parent);
            int bossv = Find(v,parent);

            if(bossu==bossv){
                return item;
            }
            else{
                parent[bossv] = bossu;
            }

        }
        return new int[0];
    }

    private int Find(int x, int[] parent){
        while(parent[x] !=x){
            x=parent[x];
        }
        return x;
    }
}
