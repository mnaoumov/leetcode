namespace LeetCode.Problems._1882_Process_Tasks_Using_Servers;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        AssertCollectionEqualWithDetails(solution.AssignTasks(testCase.Servers, testCase.Tasks), testCase.Output);
    }

    public class TestCase : TestCaseBase
    {
        public int[] Servers { get; [UsedImplicitly] init; } = null!;
        public int[] Tasks { get; [UsedImplicitly] init; } = null!;
        public int[] Output { get; [UsedImplicitly] init; } = null!;
    }
}
