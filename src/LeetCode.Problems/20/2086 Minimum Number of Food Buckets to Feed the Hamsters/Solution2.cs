namespace LeetCode.Problems._2086_Minimum_Number_of_Food_Buckets_to_Feed_the_Hamsters;

/// <seealso href="https://leetcode.com/problems/minimum-number-of-food-buckets-to-feed-the-hamsters/submissions/2211951469/">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public int MinimumBuckets(string hamsters)
    {
        var arr = hamsters.ToCharArray();

        const char hamster = 'H';
        const char food = 'F';
        const char empty = '.';

        const int impossible = -1;

        var ans = 0;

        var n = hamsters.Length;

        for (var i = 0; i < n; i++)
        {
            var symbol = hamsters[i];
            var isHamster = symbol == hamster;

            if (isHamster)
            {
                if (i > 0 && arr[i - 1] == food)
                {
                    continue;
                }

                if (i < n -1 && arr[i + 1] == empty)
                {
                    arr[i + 1] = food;
                    ans++;
                    continue;
                }

                if (i > 0 && arr[i - 1] == empty)
                {
                    arr[i - 1] = food;
                    ans++;
                    continue;
                }

                return impossible;
            }
        }

        return ans;
    }
}