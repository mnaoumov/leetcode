namespace LeetCode.Problems._0672_Bulb_Switcher_II;

/// <seealso href="https://leetcode.com/problems/bulb-switcher-ii/submissions/2225490148/">Submission</seealso>
[UsedImplicitly]
public class Solution1 : ISolution
{
    public int FlipLights(int n, int presses)
    {
        const int maxUniqueBulbs = 6;

        var buttonStateXors = new[]
        {
            0b111111,
            0b010101,
            0b101010,
            0b001001
        };

        var buttonsCount = buttonStateXors.Length;

        if (n < maxUniqueBulbs)
        {
            for (var buttonIndex = 0; buttonIndex < buttonsCount; buttonIndex++)
            {
                var maxStateXor = (1 << n) - 1;
                buttonStateXors[buttonIndex] &= maxStateXor;
            }
        }

        const int initialState = 0b111111;
        var finalStates = new HashSet<int>();

        var maxMask = 1 << buttonsCount;

        for (var mask = 0; mask < maxMask; mask++)
        {
            var buttonPressCountParities = new bool[buttonsCount];

            for (var buttonIndex = 0; buttonIndex < buttonsCount; buttonIndex++)
            {
                buttonPressCountParities[buttonIndex] = ((mask >> buttonIndex) & 1) == 0;
            }

            var minTotalButtonPressCount = buttonPressCountParities.Count(p => !p);

            if (minTotalButtonPressCount > presses)
            {
                continue;
            }

            if (((presses - minTotalButtonPressCount) & 1) != 0)
            {
                continue;
            }

            var finalState = initialState;

            for (var buttonIndex = 0; buttonIndex < buttonsCount; buttonIndex++)
            {
                if (!buttonPressCountParities[buttonIndex])
                {
                    finalState ^= buttonStateXors[buttonIndex];
                }
            }

            finalStates.Add(finalState);
        }

        return finalStates.Count;
    }
}
