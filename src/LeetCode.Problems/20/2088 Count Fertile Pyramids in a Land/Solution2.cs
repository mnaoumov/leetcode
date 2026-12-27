namespace LeetCode.Problems._2088_Count_Fertile_Pyramids_in_a_Land;

/// <seealso href="https://leetcode.com/problems/count-fertile-pyramids-in-a-land/submissions/2217246273/">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public int CountPyramids(int[][] grid)
    {
        var inverseGrid = grid.Reverse().ToArray();

        return CountStraightPyramids(grid) + CountStraightPyramids(inverseGrid);
    }

    private static int CountStraightPyramids(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        const int fertile = 1;

        var heightDp = new DynamicProgramming<(int apexRow, int apexClumn), int>((key, getOrCalculate) =>
        {
            var (apexRow, apexColumn) = key;

            if (apexRow < 0 || apexRow >= m || apexColumn < 0 || apexColumn >= n)
            {
                return 0;
            }

            if (grid[apexRow][apexColumn] != fertile)
            {
                return 0;
            }

            if (apexRow == m - 1 || grid[apexRow + 1][apexColumn] != fertile)
            {
                return 1;
            }

            return 1 + Math.Min(getOrCalculate((apexRow + 1, apexColumn - 1)),
                getOrCalculate((apexRow + 1, apexColumn + 1)));
        });

        return Enumerable.Range(0, m)
            .Select(row => Enumerable.Range(0, n)
                .Where(column => grid[row][column] == fertile)
                .Select(column => heightDp.GetOrCalculate((row, column)) - 1))
            .SelectMany(x => x).Sum();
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
