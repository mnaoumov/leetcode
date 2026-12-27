namespace LeetCode.Problems._2086_Minimum_Number_of_Food_Buckets_to_Feed_the_Hamsters;

/// <seealso href="https://leetcode.com/problems/minimum-number-of-food-buckets-to-feed-the-hamsters/submissions/2211944542/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public int MinimumBuckets(string hamsters)
    {
        var n = hamsters.Length;

        const char hamster = 'H';
        const int impossible = -1;

        var dp = new DynamicProgramming<(int index, bool hasHungryHamsterToTheLeft, bool hasFoodToTheLeft), int>((key, getOrCalculate) =>
        {
            var (index, hasHungryHamsterToTheLeft, hasFoodToTheLeft) = key;

            if (index == n)
            {
                return hasHungryHamsterToTheLeft ? impossible : 0;
            }

            var isHamsterHere = hamsters[index] == hamster;

            if (isHamsterHere)
            {
                if (hasHungryHamsterToTheLeft)
                {
                    return impossible;
                }

                return getOrCalculate((index + 1, !hasFoodToTheLeft, false));
            }

            var ans = IncrementSafe(getOrCalculate((index + 1, false, true)));

            if (hasHungryHamsterToTheLeft)
            {
                return ans;
            }

            var skipResult = getOrCalculate((index + 1, false, false));
            ans = MinSafe(ans, skipResult);
            return ans;
        });

        return dp.GetOrCalculate((0, false, false));

        static int IncrementSafe(int value) => value == impossible ? impossible : value + 1;

        static int MinSafe(int x, int y)
        {
            if (x == impossible)
            {
                return y;
            }

            if (y == impossible)
            {
                return x;
            }

            return Math.Min(x, y);
        }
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
