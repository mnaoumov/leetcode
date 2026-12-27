namespace LeetCode.Problems._2473_Minimum_Cost_to_Buy_Apples;

/// <seealso href="https://leetcode.com/problems/minimum-cost-to-buy-apples/submissions/2225496104/">Submission</seealso>
[UsedImplicitly]
[SkipSolution(SkipSolutionReason.TimeLimitExceeded)]
public class Solution3 : ISolution
{
    public long[] MinCost(int n, int[][] roads, int[] appleCost, int k)
    {
        var graph = new EdgeWeightedGraph<int>();

        foreach (var road in roads)
        {
            var a = road[0];
            var b = road[1];
            var cost = road[2];
            graph.AddUndirectedEdge(a, b, cost);
        }

        var ans = new long[n];
        Array.Fill(ans, long.MaxValue);

        for (var startCity = 1; startCity <= n; startCity++)
        {
            var path = new DijkstraShortestPath<int>(graph, startCity);

            for (var buyCity = 1; buyCity <= n; buyCity++)
            {
                var doubleCost = path.DistanceTo(buyCity);

                if (double.IsInfinity(doubleCost))
                {
                    continue;
                }

                ans[startCity - 1] = Math.Min(ans[startCity - 1], (long) doubleCost * (1 + k) + appleCost[buyCity - 1]);
            }
        }

        return ans;
    }

    private sealed class EdgeWeightedGraph<T> where T : notnull
    {
        private static readonly List<Edge<T>> NoEdges = [];
        private readonly Dictionary<T, List<Edge<T>>> _adjacentEdges = new();

        private void AddEdge(Edge<T> edge)
        {
            AddNode(edge.From);
            AddNode(edge.To);
            _adjacentEdges[edge.From].Add(edge);
        }

        public void AddUndirectedEdge(T node1, T node2, double weight)
        {
            AddEdge(new Edge<T>(node1, node2, weight));
            AddEdge(new Edge<T>(node2, node1, weight));
        }

        private void AddNode(T node) => _adjacentEdges.TryAdd(node, []);

        public IReadOnlyList<Edge<T>> AdjacentEdges(T node) => _adjacentEdges.GetValueOrDefault(node, NoEdges);
    }

    private sealed class DijkstraShortestPath<T> where T : notnull
    {
        private readonly Dictionary<T, double> _distances = new();

        public DijkstraShortestPath(EdgeWeightedGraph<T> graph, T source)
        {
            _distances[source] = 0;
            var marked = new HashSet<T>();
            var unmarked = new PriorityQueue<T, double>();
            unmarked.Enqueue(source, 0);

            while (unmarked.Count > 0)
            {
                var v = unmarked.Dequeue();

                if (!marked.Add(v))
                {
                    continue;
                }

                var dv = DistanceTo(v);

                foreach (var (_, w, weight) in graph.AdjacentEdges(v))
                {
                    if (marked.Contains(w))
                    {
                        continue;
                    }

                    var dw2 = dv + weight;

                    if (dw2 >= DistanceTo(w))
                    {
                        continue;
                    }

                    _distances[w] = dw2;
                    unmarked.Enqueue(w, dw2);
                }
            }
        }

        public double DistanceTo(T target) => _distances.GetValueOrDefault(target, double.PositiveInfinity);
    }

    private sealed record Edge<T>(T From, T To, double Weight);
}
