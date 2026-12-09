public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length  != t.Length ){
            return false;
        }
        Dictionary<char,int> dic = new Dictionary<char,int>();
        foreach(char c in s){
            if(dic.ContainsKey(c)){
                dic[c]++;
            }else
            {
                dic[c] = 1;
            }

        }
        foreach(char c in t){
            if(!dic.ContainsKey(c)){
                return false;
            }
            dic[c]--;
            if(dic[c]<0){
                return false;
            }
        }
        return true;
    }
}
