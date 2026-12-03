public class Solution {
    public List<List<int>> CombinationSum2(int[] candidates, int target) {
    
    List<List<int>> result = new List<List<int>>();
    List<int> path = new List<int>();

    Array.Sort(candidates);                        
int remainder;
    void Go(int i,int remainder)
    {
        if(remainder==0)
{
     result.Add(new List<int>(path));  
            return;
}
if(remainder<0) return;
        if (i == candidates.Length) return;

        path.Add(candidates[i]);                     
        Go(i + 1,remainder-candidates[i]);                             
        path.RemoveAt(path.Count - 1);        

     
        int next = i + 1;
        while (next < candidates.Length && candidates[i]==candidates[next])   
        {
            next++;
        }
        Go(next,remainder);                             
    }

    Go(0,target);
    return result;

      }
}
