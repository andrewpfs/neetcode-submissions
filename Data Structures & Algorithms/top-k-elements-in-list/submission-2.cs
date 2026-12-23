public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> counts = new ();
        foreach (var num in nums) {
            if(!counts.ContainsKey(num)){
                counts[num] = 1;
            }
            else{
                counts[num] += 1;
            }
            
        }
        int[] result = new int[k]; 
        var sorted = counts.OrderByDescending(p => p.Value).ToList();
       // Console.WriteLine(string.Join(", ", sorted));
         for(int i = 0;i < k; i++ ){
            result [i] = sorted[i].Key;
         }
        return result;
    }
}
