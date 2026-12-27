namespace LeetCode.Problems._3884_First_Matching_Character_From_Both_Ends;

/// <seealso href="https://leetcode.com/problems/first-matching-character-from-both-ends/submissions/2208977486/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public int FirstMatchingIndex(string s)
    {
        var n = s.Length;

        for (var i = 0; i <= n / 2; i++)
        {
            if (s[i] == s[n - 1 - i])
            {
                return i;
            }
        }

        return -1;
    }
}
