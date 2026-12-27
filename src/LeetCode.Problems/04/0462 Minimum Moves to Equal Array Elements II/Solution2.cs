namespace LeetCode.Problems._0462_Minimum_Moves_to_Equal_Array_Elements_II;

/// <seealso href="TODO url">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public int MinMoves2(int[] nums)
    {
        Array.Sort(nums);

        var n = nums.Length;
        var medianDistance = DistanceTo(nums[n / 2]);
        return n % 2 == 1 ? medianDistance : Math.Min(medianDistance, DistanceTo(nums[n / 2] - 1));

        int DistanceTo(int value) => nums.Select(num => Math.Abs(num - value)).Sum();
    }
}
