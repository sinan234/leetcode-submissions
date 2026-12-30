public class MyHashMap {

    private LinkedList<(int key, int value)> [] b;

    public MyHashMap() {
        b = new LinkedList<(int key, int value)> [1000];
    }

    private int GetIndex(int key){
        return key % 1000;
    }

    private LinkedListNode<(int key,int value)> GetNode(int key){
        int index = GetIndex( key);

        if(b[index] != null){
            var curr = b[index].First;

            while(curr != null){
                if(curr.Value.key == key){
                    return curr;
                }

                curr = curr.Next;
            }
        }

        return null;
    }
    
    public void Put(int key, int value) {
        var node = GetNode(key);

        if(node !=null){
            node.Value= (key,value);
        }
        else{
            int index = GetIndex(key);
        if (b[index] == null) {
            b[index] = new LinkedList<(int key, int value)>();
        }            b[index].AddLast((key,value));
        }

    }
    
    public int Get(int key) {
        var node = GetNode(key);

        if(node != null){
            return node.Value.value;
        }

        return -1;
    }
    
    public void Remove(int key) {
        var node = GetNode(key);
        int index = GetIndex(key);

        if(node != null){
            b[index].Remove(node);
        }
    }
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */