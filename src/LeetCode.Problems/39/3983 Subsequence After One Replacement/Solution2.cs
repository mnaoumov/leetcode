namespace LeetCode.Problems._3983_Subsequence_After_One_Replacement;

/// <seealso href="https://leetcode.com/problems/subsequence-after-one-replacement/submissions/2215037632/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.WrongAnswer)]
public class Solution2 : ISolution
{
    public bool CanMakeSubsequence(string s, string t)
    {
        var m = s.Length;
        var n = t.Length;

        if (m > n)
        {
            return false;
        }

        const int impossible = -1;

        var tEndIndicesOfSPrefixSubsequences = new int[m];
        Array.Fill(tEndIndicesOfSPrefixSubsequences, impossible);

        var j = 0;

        for (var i = 0; i < m; i++)
        {
            while (j < n && t[j] != s[i])
            {
                j++;
            }

            if (j == n)
            {
                break;
            }

            tEndIndicesOfSPrefixSubsequences[i] = j;
        }

        if (tEndIndicesOfSPrefixSubsequences[^1] != impossible)
        {
            return true;
        }

        var tStartIndicesOfSuffixSubsequences = new int[m];
        Array.Fill(tStartIndicesOfSuffixSubsequences, impossible);

        j = n - 1;

        for (var i = m - 1; i >= 0; i--)
        {
            while (j >= 0 && t[j] != s[i])
            {
                j--;
            }

            if (j < 0)
            {
                break;
            }

            tStartIndicesOfSuffixSubsequences[i] = j;
        }

        for (var i = 0; i < m - 1; i++)
        {
            if (i > 0 && tEndIndicesOfSPrefixSubsequences[i - 1] == impossible)
            {
                break;
            }

            if (tStartIndicesOfSuffixSubsequences[i + 1] == impossible)
            {
                continue;
            }

            if (i == 0 || tEndIndicesOfSPrefixSubsequences[i - 1] < tStartIndicesOfSuffixSubsequences[i + 1])
            {
                return true;
            }
        }

        return false;
    }
}