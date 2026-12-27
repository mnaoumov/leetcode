namespace LeetCode.Problems._3500_Minimum_Cost_to_Divide_Array_Into_Subarrays;

/// <seealso href="https://leetcode.com/problems/minimum-cost-to-divide-array-into-subarrays/submissions/2219546869/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.WrongAnswer)]
public class Solution3 : ISolution
{
    public long MinimumCost(int[] nums, int[] cost, int k)
    {
        var n = nums.Length;
        var numsPrefixSums = new int[n + 1];
        var costPrefixSums = new int[n + 1];
        for (var i = 0; i < n; i++)
        {
            numsPrefixSums[i + 1] = numsPrefixSums[i] + nums[i];
            costPrefixSums[i + 1] = costPrefixSums[i] + cost[i];
        }

        var dp = new DynamicProgramming<int, long>((lastIndex, recursiveFunc) =>
        {
            if (lastIndex == 0)
            {
                return 0;
            }

            var ans = long.MaxValue;

            for (var j = 0; j < lastIndex; j++)
            {
                var splitCost = recursiveFunc(j) + numsPrefixSums[lastIndex] * (costPrefixSums[lastIndex] - costPrefixSums[j]) + k * (costPrefixSums[n] - costPrefixSums[j]);
                ans = Math.Min(ans, splitCost);
            }

            return ans;
        });

        return dp.GetOrCalculate(n);
    }

    private class DynamicProgramming<TKey, TValue> where TKey : notnull
    {
        private readonly Func<TKey, Func<TKey, TValue>, TValue> _func;
        private readonly Dictionary<TKey, TValue> _cache = new();

        public DynamicProgramming(Func<TKey, Func<TKey, TValue>, TValue> func) => _func = func;

        public TValue GetOrCalculate(TKey key) => !_cache.TryGetValue(key, out var value)
            ? _cache[key] = _func(key, GetOrCalculate)
            : value;
    }
}
