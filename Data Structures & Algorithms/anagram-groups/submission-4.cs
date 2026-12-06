public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> res = new List<List<string>> ();
        Dictionary<string, int> d = new  Dictionary<string, int>();
        
        for(int i=0; i<strs.Length;i++){
            char[] s  = strs[i].ToCharArray();
            Array.Sort(s);
            string word = new String(s);

            if(d.ContainsKey(word)){
                int index = d[word];
                res[index].Add(strs[i]);
            }
            else{
                d[word] = res.Count;
                res.Add(new List<string> {strs[i]});
            }
        }

        return res;
    }
}
