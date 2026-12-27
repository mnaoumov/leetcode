namespace LeetCode.Problems._0462_Minimum_Moves_to_Equal_Array_Elements_II;

/// <seealso href="https://leetcode.com/problems/minimum-moves-to-equal-array-elements-ii/submissions/2187454513/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.WrongAnswer)]
public class Solution1 : ISolution
{
    public int MinMoves2(int[] nums)
    {
        var avg = nums.Average();

        return Math.Min(DistanceTo((int) Math.Floor(avg)), DistanceTo((int) Math.Ceiling(avg)));

        int DistanceTo(int value) => nums.Select(num => Math.Abs(num - value)).Sum();
    }
}
