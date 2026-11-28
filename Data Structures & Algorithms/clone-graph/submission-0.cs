/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    private Dictionary<Node,Node> d = new Dictionary<Node,Node>();
    public Node CloneGraph(Node node) {
        if(node == null) return null;

        if(d.ContainsKey(node)){
            return d[node];
        }

        Node copy = new Node(node.val);
        d[node] = copy;

        foreach(Node neihbor in node.neighbors){
            copy.neighbors.Add(CloneGraph(neihbor));
        }

        return copy;
    }
}
