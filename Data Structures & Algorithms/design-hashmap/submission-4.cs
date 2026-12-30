public class MyHashMap {

    private int[] myarray;

    public MyHashMap() {
        myarray = new int[1000001];
        Array.Fill(myarray, -1);
    }
    
    public void Put(int key, int value) {
        myarray[key] = value;
    }
    
    public int Get(int key) {
            return myarray[key];
      
    }
    
    public void Remove(int key) {
        myarray[key] =-1;
    }
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */