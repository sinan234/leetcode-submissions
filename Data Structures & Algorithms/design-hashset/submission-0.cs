public class MyHashSet {

    private Dictionary<int, bool> d = new Dictionary<int, bool>();

    public MyHashSet() {
        
    }
    
    public void Add(int key) {
        if(!d.ContainsKey(key)){
            d[key] = true;
        }
        
    }
    
    public void Remove(int key) {
        if(d.ContainsKey(key)){
            d.Remove(key);
        }
        
    }
    
    public bool Contains(int key) {
        return d.ContainsKey(key) ? true : false;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */