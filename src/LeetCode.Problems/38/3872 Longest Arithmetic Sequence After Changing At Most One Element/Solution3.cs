namespace LeetCode.Problems._3872_Longest_Arithmetic_Sequence_After_Changing_At_Most_One_Element;

/// <seealso href="https://leetcode.com/problems/longest-arithmetic-sequence-after-changing-at-most-one-element/submissions/2218774379/">Submission</seealso>
[UsedImplicitly]
public class Solution3 : ISolution
{
    public int LongestArithmetic(int[] nums)
    {
        var n = nums.Length;
        var maxSubarrayLengthEndingAt = new int[n];
        maxSubarrayLengthEndingAt[0] = 1;
        maxSubarrayLengthEndingAt[1] = 2;

        for (var i = 2; i < n; i++)
        {
            var diff = nums[i] - nums[i - 1];
            var previousDiff = nums[i - 1] - nums[i - 2];
            maxSubarrayLengthEndingAt[i] = diff == previousDiff ? maxSubarrayLengthEndingAt[i - 1] + 1 : 2;
        }

        var maxSubarrayLengthStartingAt = new int[n];
        maxSubarrayLengthStartingAt[n - 1] = 1;
        maxSubarrayLengthStartingAt[n - 2] = 2;

        for (var i = n - 3; i >= 0; i--)
        {
            var diff = nums[i + 1] - nums[i];
            var nextDiff = nums[i + 2] - nums[i + 1];
            maxSubarrayLengthStartingAt[i] = diff == nextDiff ? maxSubarrayLengthStartingAt[i + 1] + 1 : 2;
        }

        var ans = 0;

        for (var i = 0; i < n; i++)
        {
            var leftLength = i > 0 ? maxSubarrayLengthEndingAt[i - 1] : 0;
            var rightLength = i < n - 1 ? maxSubarrayLengthStartingAt[i + 1] : 0;

            ans = Math.Max(ans, leftLength + 1);
            ans = Math.Max(ans, 1 + rightLength);

            if (i == 0 || i == n - 1)
            {
                continue;
            }

            var neighborDiff = nums[i + 1] - nums[i - 1];

            if (neighborDiff % 2 != 0)
            {
                continue;
            }

            var midDiff = neighborDiff / 2;
            var leftDiff = i > 1 ? nums[i - 1] - nums[i - 2] : midDiff;
            var rightDiff = i < n - 2 ? nums[i + 2] - nums[i + 1] : midDiff;

            if (leftDiff == midDiff)
            {
                ans = Math.Max(ans, leftLength + 2);
            }

            if (rightDiff == midDiff)
            {
                ans = Math.Max(ans, 2 + rightLength);
            }

            if (leftDiff == midDiff && rightDiff == midDiff)
            {
                ans = Math.Max(ans, leftLength + 1 + rightLength);
            }
        }

        return ans;
    }
}
