namespace LeetCode.Problems._2124_Check_if_All_A_s_Appears_Before_All_B_s;

/// <seealso href="https://leetcode.com/problems/check-if-all-as-appears-before-all-bs/submissions/2201552040/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public bool CheckString(string s)
    {
        var lastAIndex = s.LastIndexOf('a');
        var firstBIndex = s.IndexOf('b', StringComparison.Ordinal);
        const int notFoundIndex = -1;

        if (lastAIndex == notFoundIndex || firstBIndex == notFoundIndex)
        {
            return true;
        }

        return lastAIndex < firstBIndex;
    }
}
