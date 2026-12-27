namespace LeetCode.Problems._1961_Check_If_String_Is_a_Prefix_of_Array;

/// <seealso href="https://leetcode.com/problems/check-if-string-is-a-prefix-of-array/submissions/2220127886/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public bool IsPrefixString(string s, string[] words)
    {
        var joinedLength = 0;

        foreach (var word in words)
        {
            var newJoinedLength = joinedLength + word.Length;

            if (newJoinedLength > s.Length)
            {
                return false;
            }

            for (var j = 0; j < word.Length; j++)
            {
                if (s[joinedLength + j] != word[j])
                {
                    return false;
                }
            }

            if (newJoinedLength == s.Length)
            {
                return true;
            }

            joinedLength = newJoinedLength;
        }

        return false;
    }
}
