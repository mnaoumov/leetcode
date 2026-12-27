namespace LeetCode.Problems._0742_Closest_Leaf_in_a_Binary_Tree;

[UsedImplicitly]
public class Tests : TestsBase<ISolution, Tests.TestCase>
{
    protected override void TestCore(ISolution solution, TestCase testCase)
    {
        var root = TreeNode.Create(testCase.Root);
        var actualValue = solution.FindClosestLeaf(root, testCase.K);
        var expectedValue = testCase.Output;

        if (actualValue == expectedValue)
        {
            return;
        }

        var kNode = root.FindNode(testCase.K);
        Assert.That(kNode, Is.Not.Null);

        var actualNode = root.FindNode(actualValue);
        Assert.That(actualNode, Is.Not.Null);
        var isLeaf = actualNode.left == null && actualNode.right == null;
        Assert.That(isLeaf, Is.True, "Node is not a leaf");

        var expectedNode = root.FindNode(expectedValue);
        Assert.That(expectedNode, Is.Not.Null);

        var actualDistance = Distance(root, kNode, actualNode);

        var expectedDistance = Distance(root, kNode, expectedNode);

        Assert.That(actualDistance, Is.EqualTo(expectedDistance),
            $"Expected distance {expectedDistance}. Actual distance {actualDistance}");
    }

    private static int Distance(TreeNode root, TreeNode node1, TreeNode node2)
    {
        var parents = new Dictionary<TreeNode, TreeNode>();
        Dfs(root, null);

        var rootPath1 = RootPath(node1);
        var rootPath2 = RootPath(node2);

        var lastCommonParentIndex = 0;

        while (lastCommonParentIndex + 1 < Math.Min(rootPath1.Count, rootPath2.Count) && rootPath1[lastCommonParentIndex + 1] == rootPath2[lastCommonParentIndex + 1])
        {
            lastCommonParentIndex++;
        }

        return rootPath1.Count + rootPath2.Count - 2 - 2 * lastCommonParentIndex;

        void Dfs(TreeNode? node, TreeNode? parent)
        {
            if (node == null)
            {
                return;
            }

            if (parent != null)
            {
                parents[node] = parent;
            }

            Dfs(node.left, node);
            Dfs(node.right, node);
        }

        List<TreeNode> RootPath(TreeNode node)
        {
            var ans = new List<TreeNode>();
            var node3 = node;

            while (node3 != null)
            {
                ans.Add(node3);
                node3 = parents.GetValueOrDefault(node3);
            }

            return ans;
        }
    }

    public class TestCase : TestCaseBase
    {
        public int?[] Root { get; [UsedImplicitly] init; } = null!;
        public int K
        {
            get; [UsedImplicitly]
            init;
        }
        public int Output
        {
            get; [UsedImplicitly]
            init;
        }
    }
}
