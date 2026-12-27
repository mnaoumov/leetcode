namespace LeetCode.Problems._0536_Construct_Binary_Tree_from_String;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        Assert.That(solution.Str2tree(testCase.S), Is.EqualTo(TreeNode.CreateOrNull(testCase.Output)).Using(TreeNode.StructuralComparer));
    }

    public class TestCase : TestCaseBase
    {
        public string S { get; [UsedImplicitly] init; } = null!;
        public int?[] Output { get; [UsedImplicitly] init; } = null!;
    }
}
