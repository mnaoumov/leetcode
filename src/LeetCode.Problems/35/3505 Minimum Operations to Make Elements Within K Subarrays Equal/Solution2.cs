namespace LeetCode.Problems._3505_Minimum_Operations_to_Make_Elements_Within_K_Subarrays_Equal;

/// <seealso href="https://leetcode.com/problems/minimum-operations-to-make-elements-within-k-subarrays-equal/submissions/2189706941/">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public long MinOperations(int[] nums, int x, int k)
    {
        var n = nums.Length;

        var left = new SortedSet<(int num, int index)>();
        var right = new SortedSet<(int num, int index)>();
        var leftSum = 0L;
        var rightSum = 0L;
        var distances = new long[n - x + 1];

        for (var i = 0; i < n; i++)
        {
            if (i >= x)
            {
                var oldNum = nums[i - x];

                if (left.Contains((oldNum, i - x)))
                {
                    left.Remove((oldNum, i - x));
                    leftSum -= oldNum;
                }
                else
                {
                    right.Remove((oldNum, i - x));
                    rightSum -= oldNum;
                }
            }

            var num = nums[i];

            if (left.Count > 0 && left.Max.num >= num)
            {
                left.Add((num, i));
                leftSum += num;
            }
            else
            {
                right.Add((num, i));
                rightSum += num;
            }

            while (left.Count > right.Count + 1)
            {
                var entry = left.Max;
                left.Remove(entry);
                leftSum -= entry.num;
                right.Add(entry);
                rightSum += entry.num;
            }

            while (left.Count < right.Count)
            {
                var entry = right.Min;
                right.Remove(entry);
                rightSum -= entry.num;
                left.Add(entry);
                leftSum += entry.num;
            }

            if (i >= x - 1)
            {
                var median = left.Max.num;
                distances[i - x + 1] = 1L * median * left.Count - leftSum + rightSum - 1L * median * right.Count;
            }
        }

        var prev = new long[n - x + 1];
        var curr = new long[n - x + 1];
        const long impossible = long.MaxValue / 2;
        
        for (var subarraysLeft = 1; subarraysLeft <= k; subarraysLeft++)
        {
            for (var index = n - x; index >= 0; index--)
            {
                curr[index] = impossible;

                if (n - index > subarraysLeft * x)
                {
                    curr[index] = curr[index + 1];
                }

                long prevValue;

                if (index + x <= n - x)
                {
                    prevValue = prev[index + x];
                }
                else if (subarraysLeft == 1)
                {
                    prevValue = 0;
                }
                else
                {
                    prevValue = impossible;
                }

                curr[index] = Math.Min(curr[index], distances[index] + prevValue);
            }

            prev = curr;
            curr = new long[n - x + 1];
        }

        return prev[0];
    }
}
