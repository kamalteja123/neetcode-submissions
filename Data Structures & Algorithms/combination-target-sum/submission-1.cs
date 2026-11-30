public class Solution {

    public List<List<int>> CombinationSum(int[] nums, int target) {
            List<List<int>> result =new List<List<int>>();
            List<int> path=new List<int>();
           void Go(int index,List<int> path,int remaining)
           {
            if(remaining==0)
            {
                result.Add(new List<int> (path));
                 return;
            }
            if(remaining<0)
            return;
            if(index==nums.Length)
            return;

            path.Add(nums[index]);
            Go(index,path,remaining-nums[index]);
            path.RemoveAt(path.Count-1);
            Go(index+1,path,remaining);
           }
           Go(0,path,target);
           return result;
    }
}
