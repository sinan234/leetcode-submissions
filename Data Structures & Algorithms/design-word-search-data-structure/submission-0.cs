public class WordDictionary {

    public class TrieNode{
        public TrieNode[] children = new TrieNode[26];
        public bool isEnd= false;
    }

    private TrieNode root;

    public WordDictionary() {
        root = new TrieNode();
    }
    
    public void AddWord(string word) {
        TrieNode current = root;

        foreach(char i in word){
            int index = i - 'a';
            if(current.children[index] == null){
                current.children[index] = new TrieNode();
            }
            current = current.children[index];
        }

        current.isEnd = true;
    }
    
    public bool Search(string word) {
        return DFS(word, 0, root);
    }

    private bool DFS(string word, int pos, TrieNode current){
        if(pos== word.Length){
            return current.isEnd;
        }
        
        char c = word[pos];
        if(c=='.'){
            for(int i =0;i<26;i++){
                if(current.children[i] != null &&
                DFS(word, pos+1, current.children[i])){
                    return true;
                }
            }
            return false;
        }
        else{
            int index = c-'a';
            if(current.children[index] == null){
                return false;
            }
            return DFS(word, pos + 1, current.children[index]);
        }
    }
}
