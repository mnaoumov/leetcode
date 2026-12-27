namespace LeetCode.Problems._3934_Smallest_Unique_Subarray;

/// <seealso href="https://leetcode.com/problems/smallest-unique-subarray/submissions/2202908043/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.TimeLimitExceeded)]
public class Solution1 : ISolution
{
    public int SmallestUniqueSubarray(int[] nums)
    {
        var n = nums.Length;

        const int prime = 1_000_000_7;

        var hashes = new int[n];

        for (var i = 1; i <= n; i++)
        {
            var allHashes = new HashSet<int>();
            var uniqueHashes = new HashSet<int>();

            for (var j = i - 1; j < n; j++)
            {
                var hash = hashes[j - i + 1] * prime + nums[j];
                hashes[j - i + 1] = hash;

                if (allHashes.Add(hash))
                {
                    uniqueHashes.Add(hash);
                }
                else
                {
                    uniqueHashes.Remove(hash);
                }
            }

            if (uniqueHashes.Count > 0)
            {
                return i;
            }
        }

        return n;
    }
}
