namespace LeetCode.Problems._0536_Construct_Binary_Tree_from_String;

/// <seealso href="https://leetcode.com/problems/construct-binary-tree-from-string/submissions/2210403904/">Submission</seealso>
[UsedImplicitly]
public class Solution4 : ISolution
{
    public TreeNode? Str2tree(string s)
    {
        if (s.Length == 0)
        {
            return null;
        }

        var index = 0;
        return ParseNode(s, ref index);
    }

    private static TreeNode ParseNode(string s, ref int index)
    {
        var node = new TreeNode(ParseNumber(s, ref index))
        {
            left = ParseChild(s, ref index),
            right = ParseChild(s, ref index)
        };
        return node;
    }

    // child := '(' node ')'   — or nothing
    private static TreeNode? ParseChild(string s, ref int index)
    {
        if (index >= s.Length || s[index] != '(')
        {
            return null;
        }

        index++; // skip '('
        var child = ParseNode(s, ref index);
        index++; // skip ')'
        return child;
    }

    private static int ParseNumber(string s, ref int index)
    {
        var sign = 1;
        if (s[index] == '-')
        {
            sign = -1;
            index++;
        }

        var value = 0;
        while (index < s.Length && char.IsDigit(s[index]))
        {
            value = value * 10 + (s[index] - '0');
            index++;
        }

        return sign * value;
    }
}