using System.Numerics;

namespace LeetCode.Problems._2473_Minimum_Cost_to_Buy_Apples;

/// <seealso href="https://leetcode.com/problems/minimum-cost-to-buy-apples/submissions/2225507452/">Submission</seealso>
[UsedImplicitly]
public class Solution4 : ISolution
{
    public long[] MinCost(int n, int[][] roads, int[] appleCost, int k)
    {
        var graph = new EdgeWeightedGraph<Place, long>();

        foreach (var road in roads)
        {
            var a = road[0];
            var b = road[1];
            var cost = road[2];
            graph.AddUndirectedEdge(new City(a), new City(b), 1L * cost * (1 + k));
        }

        for (var city = 1; city <= n; city++)
        {
            graph.AddUndirectedEdge(Market.Instance, new City(city), appleCost[city - 1]);
        }

        var ans = new long[n];

        var path = new DijkstraShortestPath<Place, long>(graph, Market.Instance);

        for (var startCity = 1; startCity <= n; startCity++)
        {

            ans[startCity - 1] = path.DistanceTo(new City(startCity));
        }

        return ans;
    }

    private sealed class EdgeWeightedGraph<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        private static readonly List<Edge<TNode, TWeight>> NoEdges = [];
        private readonly Dictionary<TNode, List<Edge<TNode, TWeight>>> _adjacentEdges = new();

        private void AddEdge(Edge<TNode, TWeight> edge)
        {
            AddNode(edge.From);
            AddNode(edge.To);
            _adjacentEdges[edge.From].Add(edge);
        }

        public void AddUndirectedEdge(TNode node1, TNode node2, TWeight weight)
        {
            AddEdge(new Edge<TNode, TWeight>(node1, node2, weight));
            AddEdge(new Edge<TNode, TWeight>(node2, node1, weight));
        }

        private void AddNode(TNode node) => _adjacentEdges.TryAdd(node, []);

        public IReadOnlyList<Edge<TNode, TWeight>> AdjacentEdges(TNode node) => _adjacentEdges.GetValueOrDefault(node, NoEdges);
    }

    private sealed class DijkstraShortestPath<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        private readonly Dictionary<TNode, TWeight> _distances = new();

        public DijkstraShortestPath(EdgeWeightedGraph<TNode, TWeight> graph, TNode source)
        {
            _distances[source] = TWeight.Zero;
            var marked = new HashSet<TNode>();
            var unmarked = new PriorityQueue<TNode, TWeight>();
            unmarked.Enqueue(source, TWeight.Zero);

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

        public TWeight DistanceTo(TNode target) => _distances.GetValueOrDefault(target, TWeight.MaxValue);
    }

    private sealed record Edge<TNode, TWeight>(TNode From, TNode To, TWeight Weight);

    private abstract record Place;

    // ReSharper disable once NotAccessedPositionalProperty.Local
    private sealed record City(int Index) : Place;

    private sealed record Market : Place
    {
        public static readonly Market Instance = new();

        private Market()
        {
        }
    }
}
