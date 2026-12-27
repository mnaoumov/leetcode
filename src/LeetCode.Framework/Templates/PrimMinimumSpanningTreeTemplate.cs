// ReSharper disable ClassNeverInstantiated.Local
// ReSharper disable MemberCanBePrivate.Local
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedType.Local
// ReSharper disable UnusedMember.Global
// ReSharper disable NotAccessedPositionalProperty.Global

using System.Numerics;

namespace LeetCode.Templates;

public static class PrimMinimumSpanningTreeTemplate
{
    // Undirected; add every node with AddNode, so a node with no edge still counts when checking IsConnected.
    public sealed class EdgeWeightedGraph<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        private static readonly List<Edge<TNode, TWeight>> NoEdges = [];
        private readonly Dictionary<TNode, List<Edge<TNode, TWeight>>> _adjacentEdges = new();

        public void AddEdge(TNode node1, TNode node2, TWeight weight)
        {
            AddNode(node1);
            AddNode(node2);
            _adjacentEdges[node1].Add(new Edge<TNode, TWeight>(node1, node2, weight));
            _adjacentEdges[node2].Add(new Edge<TNode, TWeight>(node2, node1, weight));
        }

        public void AddNode(TNode node) => _adjacentEdges.TryAdd(node, []);

        public IEnumerable<TNode> Nodes => _adjacentEdges.Keys;

        public int NodeCount => _adjacentEdges.Count;

        public IReadOnlyList<Edge<TNode, TWeight>> AdjacentEdges(TNode node) => _adjacentEdges.GetValueOrDefault(node, NoEdges);
    }

    // Lazy Prim, O(E log E). Spans the component of the first node; IsConnected says whether that is every node.
    // For a dense graph given as points (every pair is an edge), the O(V^2) array version without a queue is faster.
    public sealed class PrimMinimumSpanningTree<TNode, TWeight> where TNode : notnull where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        private readonly HashSet<TNode> _marked = new();
        private readonly List<Edge<TNode, TWeight>> _edges = [];

        public PrimMinimumSpanningTree(EdgeWeightedGraph<TNode, TWeight> graph)
        {
            NodeCount = graph.NodeCount;

            if (NodeCount == 0)
            {
                return;
            }

            var queue = new PriorityQueue<Edge<TNode, TWeight>, TWeight>();
            Visit(graph.Nodes.First());

            while (queue.Count > 0 && _marked.Count < NodeCount)
            {
                var edge = queue.Dequeue();

                if (_marked.Contains(edge.To))
                {
                    continue;
                }

                _edges.Add(edge);
                Weight += edge.Weight;
                Visit(edge.To);
            }

            return;

            void Visit(TNode node)
            {
                _marked.Add(node);

                foreach (var edge in graph.AdjacentEdges(node))
                {
                    if (!_marked.Contains(edge.To))
                    {
                        queue.Enqueue(edge, edge.Weight);
                    }
                }
            }
        }

        private int NodeCount { get; }

        public TWeight Weight { get; } = TWeight.Zero;

        public IReadOnlyList<Edge<TNode, TWeight>> Edges => _edges;

        public bool IsConnected => _marked.Count == NodeCount;
    }

    public sealed record Edge<TNode, TWeight>(TNode From, TNode To, TWeight Weight);
}
