using System.Text;

namespace LeetCode.Problems._1844_Replace_All_Digits_with_Characters;

/// <seealso href="https://leetcode.com/problems/replace-all-digits-with-characters/submissions/2216295954/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public string ReplaceDigits(string s)
    {
        var sb = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            var symbol = s[i];

            if (i % 2 == 0)
            {
                sb.Append(symbol);
            }
            else
            {
                var count = symbol - '0';
                var letter = s[i - 1];
                var shiftedLetter = (char) (letter + count);
                sb.Append(shiftedLetter);
            }
        }

        return sb.ToString();
    }
}
