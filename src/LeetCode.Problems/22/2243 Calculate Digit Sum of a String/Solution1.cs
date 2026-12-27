using System.Globalization;
using System.Text;

namespace LeetCode.Problems._2243_Calculate_Digit_Sum_of_a_String;

/// <seealso href="https://leetcode.com/problems/calculate-digit-sum-of-a-string/submissions/2196944927/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public string DigitSum(string s, int k)
    {
        var sb = new StringBuilder(s);

        while (sb.Length > k)
        {
            var sb2 = new StringBuilder();

            var sum = 0;

            for (var i = 0; i < sb.Length; i++)
            {
                sum += (sb[i] - '0');

                if ((i + 1) % k != 0 && i != sb.Length - 1)
                {
                    continue;
                }

                sb2.Append(sum.ToString(CultureInfo.InvariantCulture));
                sum = 0;
            }

            sb = sb2;
        }

        return sb.ToString();
    }
}
