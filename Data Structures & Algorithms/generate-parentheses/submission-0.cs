public class Solution {  
  public List<string> GenerateParenthesis(int n)
{
    List<string> result = new List<string>();
    List<char> path = new List<char>();

    void Go(int opens, int closes)
    {
        if (opens == n && closes == n)                    // finished: 2n characters
        {
            result.Add(new string(path.ToArray()));       // a COPY of path, as a string
            return;
        }

        if (opens < n)                                    // may we add '('?
        {
            path.Add('(');
            Go(opens + 1, closes);
            path.RemoveAt(path.Count - 1);                // undo
        }

        if (opens > closes)                               // may we add ')'? (closes < opens)
        {
            path.Add(')');
            Go(opens, closes + 1);
            path.RemoveAt(path.Count - 1);                // undo
        }
    }

    Go(0, 0);
    return result;
}
}
