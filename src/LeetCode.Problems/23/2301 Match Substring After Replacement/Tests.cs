namespace LeetCode.Problems._2301_Match_Substring_After_Replacement;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        Assert.That(solution.MatchReplacement(testCase.S, testCase.Sub, testCase.Mappings), Is.EqualTo(testCase.Output));
    }

    public class TestCase : TestCaseBase
    {
        public string S { get; [UsedImplicitly] init; } = null!;
        public string Sub { get; [UsedImplicitly] init; } = null!;
        public char[][] Mappings { get; [UsedImplicitly] init; } = null!;
        public bool Output { get; [UsedImplicitly] init; }
    }
}
