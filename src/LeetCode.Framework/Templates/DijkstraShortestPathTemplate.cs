// ReSharper disable ClassNeverInstantiated.Local
// ReSharper disable MemberCanBePrivate.Local
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedType.Local
// ReSharper disable UnusedMember.Global

using System.Numerics;

namespace LeetCode.Templates;

public static class DijkstraShortestPathTemplate
{
    public sealed class EdgeWeightedGraph<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        private static readonly List<Edge<TNode, TWeight>> NoEdges = [];
        private readonly Dictionary<TNode, List<Edge<TNode, TWeight>>> _adjacentEdges = new();

        public void AddEdge(Edge<TNode, TWeight> edge)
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

        public void AddNode(TNode node) => _adjacentEdges.TryAdd(node, []);

        public IReadOnlyList<Edge<TNode, TWeight>> AdjacentEdges(TNode node) => _adjacentEdges.GetValueOrDefault(node, NoEdges);
    }

    public sealed class DijkstraShortestPath<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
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

    public sealed record Edge<TNode, TWeight>(TNode From, TNode To, TWeight Weight);
}
