public class Solution {
   public List<List<int>> SubsetsWithDup(int[] nums)   // copy the exact name from NeetCode
{
    List<List<int>> result = new List<List<int>>();
    List<int> path = new List<int>();

    Array.Sort(nums);                          // change 1: sort first

    void Go(int i)
    {
        if (i == nums.Length)
        {
            result.Add(new List<int>(path));   // a COPY of the bag
            return;
        }

        path.Add(nums[i]);                     // take
        Go(i + 1);                             // after a take, the next card is allowed
        path.RemoveAt(path.Count - 1);         // un-choose

        // skip: leave this card AND all its copies
        int next = i + 1;
        while (next < nums.Length && nums[i]==nums[next])   // <-- YOUR BLANK
        {
            next++;
        }
        Go(next);                              // change 2: jump, not i + 1
    }

    Go(0);
    return result;
}
}
