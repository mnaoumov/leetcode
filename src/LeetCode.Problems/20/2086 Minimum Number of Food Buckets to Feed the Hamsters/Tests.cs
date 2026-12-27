namespace LeetCode.Problems._2086_Minimum_Number_of_Food_Buckets_to_Feed_the_Hamsters;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        Assert.That(solution.MinimumBuckets(testCase.Hamsters), Is.EqualTo(testCase.Output));
    }

    public class TestCase : TestCaseBase
    {
        public string Hamsters { get; [UsedImplicitly] init; } = null!;
        public int Output { get; [UsedImplicitly] init; }
    }
}
