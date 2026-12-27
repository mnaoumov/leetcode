namespace LeetCode.Problems._1882_Process_Tasks_Using_Servers;

/// <seealso href="https://leetcode.com/problems/process-tasks-using-servers/submissions/2191617772/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.RuntimeError)]
public class Solution1 : ISolution
{
    public int[] AssignTasks(int[] servers, int[] tasks)
    {
        var n = servers.Length;
        var availabilityTimes = new int[n];

        var availableServers = new PriorityQueue<int, (int weight, int index)>();
        var busyServers = new PriorityQueue<int, int>();

        for (var availableServerIndex = 0; availableServerIndex < servers.Length; availableServerIndex++)
        {
            availableServers.Enqueue(availableServerIndex, (servers[availableServerIndex], availableServerIndex));
        }

        var m = tasks.Length;
        var ans = new int[m];

        for (var j = 0; j < m; j++)
        {
            while (busyServers.Count > 0)
            {
                var busyServerIndex = busyServers.Peek();

                if (availabilityTimes[busyServerIndex] <= j)
                {
                    availableServers.Enqueue(busyServerIndex, (servers[busyServerIndex], busyServerIndex));
                    busyServers.Dequeue();
                }
                else
                {
                    break;
                }
            }

            var availableServerIndex = availableServers.Dequeue();
            ans[j] = availableServerIndex;
            availabilityTimes[availableServerIndex] = Math.Max(j, availabilityTimes[availableServerIndex]) + tasks[j];
            busyServers.Enqueue(availableServerIndex, availabilityTimes[availableServerIndex]);
        }

        return ans;
    }
}
