namespace LeetCode.Problems._3789_Minimum_Cost_to_Acquire_Required_Items;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        Assert.That(solution.MinimumCost(testCase.Cost1, testCase.Cost2, testCase.CostBoth, testCase.Need1, testCase.Need2), Is.EqualTo(testCase.Output));
    }

    public class TestCase : TestCaseBase
    {
        public int Cost1 { get; [UsedImplicitly] init; }
        public int Cost2 { get; [UsedImplicitly] init; }
        public int CostBoth { get; [UsedImplicitly] init; }
        public int Need1 { get; [UsedImplicitly] init; }
        public int Need2 { get; [UsedImplicitly] init; }
        public long Output { get; [UsedImplicitly] init; }
    }
}
