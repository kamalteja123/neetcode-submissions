public class Solution {
    public List<List<int>> CombinationSum2(int[] candidates, int target) {
       List<List<int>> result =new List<List<int>>();
            List<int> path=new List<int>();
            Array.Sort(candidates);
           void Go(int index,List<int> path,int remaining)
           {
            if(remaining==0)
            {
                result.Add(new List<int> (path));
                 return;
            }
            if(remaining<0)
            return;
            if(index==candidates.Length)
            return;

            path.Add(candidates[index]);
            Go(index+1,path,remaining-candidates[index]);
            path.RemoveAt(path.Count-1);
  int next = index + 1;
        while (next < candidates.Length && candidates[index ]==candidates[next])   
        {
            next++;
        }

            Go(next,path,remaining);
           }
           Go(0,path,target);
           return result;  
    }
}
