namespace LeetCode.Problems._2301_Match_Substring_After_Replacement;

/// <seealso href="https://leetcode.com/problems/match-substring-after-replacement/submissions/2212776658/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.WrongAnswer)]
public class Solution1 : ISolution
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        var dict = new Dictionary<char, HashSet<char>>();

        foreach (var mapping in mappings)
        {
            var old = mapping[0];
            var @new = mapping[1];
            dict.TryAdd(old, new HashSet<char>());
            dict[old].Add(@new);
        }

        var n = s.Length;
        var m = sub.Length;

        for (var i = 0; i <= n - m; i++)
        {
            var isMatch = true;
            var usedMappings = new Dictionary<char, char>();

            for (var j = 0; j < m; j++)
            {
                var sourceLetter = sub[j];
                var targetLetter = s[i + j];

                if (sourceLetter == targetLetter)
                {
                    continue;
                }

                if (usedMappings.TryGetValue(sourceLetter, out var mappedLetter))
                {
                    if (mappedLetter == targetLetter)
                    {
                        continue;
                    }

                    isMatch = false;
                    break;
                }

                var possibleMappings = dict.GetValueOrDefault(sourceLetter, new HashSet<char>());

                if (possibleMappings.Contains(targetLetter))
                {
                    usedMappings[sourceLetter] = targetLetter;
                    continue;
                }

                isMatch = false;
                break;
            }

            if (isMatch)
            {
                return true;
            }
        }

        return false;
    }
}
