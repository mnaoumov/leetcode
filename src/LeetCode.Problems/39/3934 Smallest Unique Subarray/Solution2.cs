namespace LeetCode.Problems._3934_Smallest_Unique_Subarray;

/// <seealso href="https://leetcode.com/problems/smallest-unique-subarray/submissions/2202911743/">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public int SmallestUniqueSubarray(int[] nums)
    {
        var n = nums.Length;

        const int prime = 1_000_000_7;

        var low = 1;
        var high = n;

        while (low <= high)
        {
            var mid = (low + high) / 2;

            if (HasUniqueSubarray(mid))
            {
                high = mid - 1;
            }
            else
            {
                low = mid + 1;
            }
        }

        return low;

        bool HasUniqueSubarray(int length)
        {
            var hashes = new HashSet<int>();
            var uniqueHashes = new HashSet<int>();

            var primePower = 1;

            for (var i = 0; i < length; i++)
            {
                primePower *= prime;
            }

            var hash = 0;

            for (var i = 0; i < n; i++)
            {
                hash = hash * prime + nums[i];

                if (i < length - 1)
                {
                    continue;
                }

                if (i >= length)
                {
                    hash -= nums[i - length] * primePower;
                }

                if (hashes.Add(hash))
                {
                    uniqueHashes.Add(hash);
                }
                else
                {
                    uniqueHashes.Remove(hash);
                }
            }

            return uniqueHashes.Count > 0;
        }
    }
}
