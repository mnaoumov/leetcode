namespace LeetCode.Problems._3983_Subsequence_After_One_Replacement;

/// <seealso href="https://leetcode.com/problems/subsequence-after-one-replacement/submissions/2215051847/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.WrongAnswer)]
public class Solution7 : ISolution
{
    public bool CanMakeSubsequence(string s, string t)
    {
        var m = s.Length;
        var n = t.Length;

        if (m > n)
        {
            return false;
        }

        if (m == 1)
        {
            return true;
        }

        var tEndIndicesOfSPrefixSubsequences = new Dictionary<int, int>
        {
            [-1] = 0
        };

        var j = 0;

        for (var i = 0; i < m - 1; i++)
        {
            while (j < n && t[j] != s[i])
            {
                j++;
            }

            tEndIndicesOfSPrefixSubsequences[i] = j;
            j++;
        }

        if (tEndIndicesOfSPrefixSubsequences[m - 2] < n - 1)
        {
            return true;
        }

        var tStartIndicesOfSuffixSubsequences = new Dictionary<int, int>
        {
            [m] = 0
        };

        j = n - 1;

        for (var i = m - 1; i >= 0; i--)
        {
            while (j >= 0 && t[j] != s[i])
            {
                j--;
            }

            tStartIndicesOfSuffixSubsequences[i] = j;
            j--;
        }

        for (var i = 0; i < m; i++)
        {
            if (tEndIndicesOfSPrefixSubsequences[i - 1] < tStartIndicesOfSuffixSubsequences[i + 1])
            {
                return true;
            }
        }

        return false;
    }
}
