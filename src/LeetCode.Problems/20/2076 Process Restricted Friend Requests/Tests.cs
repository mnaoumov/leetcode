namespace LeetCode.Problems._2076_Process_Restricted_Friend_Requests;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        AssertCollectionEqualWithDetails(solution.FriendRequests(testCase.N, testCase.Restrictions, testCase.Requests), testCase.Output);
    }

    public class TestCase : TestCaseBase
    {
        public int N { get; [UsedImplicitly] init; }
        public int[][] Restrictions { get; [UsedImplicitly] init; } = null!;
        public int[][] Requests { get; [UsedImplicitly] init; } = null!;
        public bool[] Output { get; [UsedImplicitly] init; } = null!;
    }
}
