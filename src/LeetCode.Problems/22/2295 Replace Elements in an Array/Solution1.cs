namespace LeetCode.Problems._2295_Replace_Elements_in_an_Array;

/// <seealso href="https://leetcode.com/problems/replace-elements-in-an-array/submissions/2213527727/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var numToIndexMap = new Dictionary<int, int>();
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            numToIndexMap[nums[i]] = i;
        }

        foreach (var operation in operations)
        {
            var old = operation[0];
            var @new = operation[1];

            var index = numToIndexMap[old];
            numToIndexMap.Remove(old);
            numToIndexMap[@new] = index;
        }

        var ans = new int[n];

        foreach (var (num, index) in numToIndexMap)
        {
            ans[index] = num;
        }

        return ans;
    }
}
