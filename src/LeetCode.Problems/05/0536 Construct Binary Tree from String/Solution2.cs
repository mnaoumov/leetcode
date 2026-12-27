using System.Globalization;
using System.Text;

namespace LeetCode.Problems._0536_Construct_Binary_Tree_from_String;

/// <seealso href="https://leetcode.com/problems/construct-binary-tree-from-string/submissions/2210401376/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.RuntimeError)]
public class Solution2 : ISolution
{
    public TreeNode? Str2tree(string s) => Parse(s, 0).node;

    private static (TreeNode? node, int endIndex) Parse(string s, int startIndex)
    {
        const char open = '(';
        const char close = ')';

        var endIndex = startIndex;
        if (startIndex >= s.Length)
        {
            return (null, endIndex);
        }

        var node = new TreeNode();

        var valueBuilder = new StringBuilder();

        while (endIndex < s.Length)
        {
            var symbol = s[endIndex];

            switch (symbol)
            {
                case open:
                case close:
                    var num = int.Parse(valueBuilder.ToString(), CultureInfo.InvariantCulture);
                    node.val = num;

                    if (symbol == open)
                    {
                        (var left, endIndex) = Parse(s, endIndex + 1);
                        node.left = left;

                        if (s[endIndex] == open)
                        {
                            (var right, endIndex) = Parse(s, endIndex + 1);
                            node.right = right;
                        }
                    }

                    return (node, endIndex + 1);
                case '-':
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    valueBuilder.Append(symbol);
                    break;
                default:
                    throw new NotSupportedException($"Not supported symbol: {symbol}");
            }

            endIndex++;
        }

        if (valueBuilder.Length > 0)
        {
            var num = int.Parse(valueBuilder.ToString(), CultureInfo.InvariantCulture);
            node.val = num;
        }

        return (node, endIndex: startIndex);
    }
}
