namespace LeetCode.Problems._0672_Bulb_Switcher_II;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        Assert.That(solution.FlipLights(testCase.N, testCase.Presses), Is.EqualTo(testCase.Output));
    }

    public class TestCase : TestCaseBase
    {
        public int N { get; [UsedImplicitly] init; }
        public int Presses { get; [UsedImplicitly] init; }
        public int Output { get; [UsedImplicitly] init; }
    }
}
