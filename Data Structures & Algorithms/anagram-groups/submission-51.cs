public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary <string, List<string> > groups = new ();
        foreach(string word in strs) {
            int[] count = new int[26];
            foreach(char letter in word) {
                count[letter - 'a'] += 1; 
            }
            var sortedWord = string.Join(",", count);
            if(!groups.ContainsKey(sortedWord)){
                groups[sortedWord] = new List<string>();
            }
            groups[sortedWord].Add(word);
        }
        return groups.Values.ToList();
    }
}
