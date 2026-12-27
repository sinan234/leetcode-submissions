public class MyHashSet {

    private int bucketsize = 1000;
    private LinkedList<int> [] buckets;

    public MyHashSet() {
        buckets = new LinkedList<int> [bucketsize];
    }

    private int GetIndex(int key){
        return key % bucketsize;
    }
    
    public void Add(int key) {
        int index = GetIndex(key);

        if(buckets[index] == null){
            buckets[index] = new LinkedList<int>();
        }

        if(!buckets[index].Contains(key)){
            buckets[index].AddLast(key);
        }
    }
    
    public void Remove(int key) {
        int index = GetIndex(key);
        
        if(buckets[index] != null){
            buckets[index].Remove(key);
        }

        
    }
    
    public bool Contains(int key) {
        int index = GetIndex(key);
        
        if(buckets[index] != null && buckets[index].Contains(key)){
            return true;
        }
        return false;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */