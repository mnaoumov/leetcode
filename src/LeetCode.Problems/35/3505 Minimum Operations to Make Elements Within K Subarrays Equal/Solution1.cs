namespace LeetCode.Problems._3505_Minimum_Operations_to_Make_Elements_Within_K_Subarrays_Equal;

/// <seealso href="https://leetcode.com/problems/minimum-operations-to-make-elements-within-k-subarrays-equal/submissions/2189067245/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.TimeLimitExceeded)]
public class Solution1 : ISolution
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
                distances[i - x + 1] = median * left.Count - leftSum + rightSum - median * right.Count;
            }
        }

        var dp = new DynamicProgramming<(int index, int subarraysLeft), long>((key, getOrCalculate) =>
        {
            var (index, subarraysLeft) = key;

            if (subarraysLeft == 0)
            {
                return 0L;
            }

            var ans = long.MaxValue;

            if (n - index > subarraysLeft * x)
            {
                ans = getOrCalculate((index + 1, subarraysLeft));
            }

            ans = Math.Min(ans, distances[index] + getOrCalculate((index + x, subarraysLeft - 1)));

            return ans;
        });

        return dp.GetOrCalculate((0, k));
    }

    private sealed class DynamicProgramming<TKey, TValue> where TKey : notnull
    {
        private readonly Func<TKey, Func<TKey, TValue>, TValue> _func;
        private readonly Dictionary<TKey, TValue> _cache = new();

        public DynamicProgramming(Func<TKey, Func<TKey, TValue>, TValue> func) => _func = func;

        public TValue GetOrCalculate(TKey key) => !_cache.TryGetValue(key, out var value)
            ? _cache[key] = _func(key, GetOrCalculate)
            : value;
    }
}
