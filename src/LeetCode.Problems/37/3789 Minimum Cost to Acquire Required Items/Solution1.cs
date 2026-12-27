namespace LeetCode.Problems._3789_Minimum_Cost_to_Acquire_Required_Items;

/// <seealso href="https://leetcode.com/problems/minimum-cost-to-acquire-required-items/submissions/2194187949/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public long MinimumCost(int cost1, int cost2, int costBoth, int need1, int need2)
    {
        var count1 = 0;
        var count2 = 0;
        var countBoth = 0;

        var min = Math.Min(need1, need2);

        if (costBoth <= cost1 + cost2)
        {
            countBoth = min;
        }
        else
        {
            count1 = min;
            count2 = min;
        }

        var rest1 = need1 - count1 - countBoth;

        if (rest1 > 0)
        {
            if (costBoth <= cost1)
            {
                countBoth += rest1;
            }
            else
            {
                count1 += rest1;
            }
        }

        var rest2 = need2 - count2 - countBoth;

        if (rest2 > 0)
        {
            if (costBoth <= cost2)
            {
                countBoth += rest2;
            }
            else
            {
                count2 += rest2;
            }
        }

        return 1L * count1 * cost1 + 1L * count2 * cost2 + 1L * countBoth * costBoth;
    }
}
