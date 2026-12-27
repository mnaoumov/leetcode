namespace LeetCode.Problems._0742_Closest_Leaf_in_a_Binary_Tree;

/// <seealso href="https://leetcode.com/problems/closest-leaf-in-a-binary-tree/submissions/2216491779/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public int FindClosestLeaf(TreeNode root, int k)
    {
        var parents = new Dictionary<TreeNode, TreeNode>();
        var depths = new Dictionary<TreeNode, int>();
        var leaves = new List<TreeNode>();

        TreeNode? kNode = null;

        Dfs(root, null, 0);

        if (kNode == null)
        {
            throw new InvalidOperationException($"Node with value {k} not found");
        }

        var kRootPathNodes = new HashSet<TreeNode>();

        for (var node = kNode; node != null; node = parents.GetValueOrDefault(node))
        {
            kRootPathNodes.Add(node);
        }

        var shortestLeafDistance = int.MaxValue;
        var ans = 0;

        foreach (var leaf in leaves)
        {
            var commonAncestorNode = leaf;
            var commonAncestorDistance = 0;
            while (!kRootPathNodes.Contains(commonAncestorNode))
            {
                commonAncestorNode = parents[commonAncestorNode];
                commonAncestorDistance++;

                if (commonAncestorDistance > shortestLeafDistance)
                {
                    break;
                }
            }

            if (commonAncestorDistance > shortestLeafDistance)
            {
                continue;
            }

            var distance = depths[leaf] + depths[kNode] - 2 * depths[commonAncestorNode];

            if (distance < shortestLeafDistance)
            {
                shortestLeafDistance = distance;
                ans = leaf.val;
            }
        }

        return ans;

        void Dfs(TreeNode? node, TreeNode? parent, int depth)
        {
            if (node == null)
            {
                return;
            }

            if (parent != null)
            {
                parents.Add(node, parent);
            }

            depths[node] = depth;

            if (node.val == k)
            {
                kNode = node;
            }

            if (node.left == null && node.right == null)
            {
                leaves.Add(node);
            }

            Dfs(node.left, node, depth+1);
            Dfs(node.right, node, depth + 1);
        }
    }
}
