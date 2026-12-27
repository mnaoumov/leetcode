namespace LeetCode.Problems._2076_Process_Restricted_Friend_Requests;

/// <seealso href="https://leetcode.com/problems/process-restricted-friend-requests/submissions/2206097290/">Submission</seealso>
[UsedImplicitly]
public class Solution2 : ISolution
{
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests)
    {
        var uf = new UnionFind<int>();

        var forbiddenFriendsLists = Enumerable.Range(0, n).Select(_ => new HashSet<int>()).ToArray();

        foreach (var restriction in restrictions)
        {
            var x = restriction[0];
            var y = restriction[1];
            forbiddenFriendsLists[x].Add(y);
            forbiddenFriendsLists[y].Add(x);
        }


        return requests.Select(request => Answer(request[0], request[1])).ToArray();

        bool Answer(int u, int v)
        {
            if (uf.Connected(u, v))
            {
                return true;
            }

            var rootU = uf.Find(u);
            var rootV = uf.Find(v);

            var forbiddenFriendsU = ToRoots(forbiddenFriendsLists[rootU]);
            var forbiddenFriendsV = ToRoots(forbiddenFriendsLists[rootV]);

            if (forbiddenFriendsU.Contains(rootV) || forbiddenFriendsV.Contains(rootU))
            {
                return false;
            }

            uf.Union(rootU, rootV);
            var newRoot = uf.Find(rootU);

            if (newRoot == rootU)
            {
                forbiddenFriendsLists[newRoot].UnionWith(forbiddenFriendsV);
                forbiddenFriendsV.Clear();
            }
            else
            {
                forbiddenFriendsLists[newRoot].UnionWith(forbiddenFriendsU);
                forbiddenFriendsU.Clear();
            }

            return true;
        }

        HashSet<int> ToRoots(HashSet<int> forbiddenFriends) => forbiddenFriends.Select(uf.Find).ToHashSet();
    }
    
    private sealed class UnionFind<T> where T : IEquatable<T>
    {
        private readonly Dictionary<T, T> _roots = new();
        private readonly Dictionary<T, int> _ranks = new();

        /// <summary>The number of disjoint sets among the elements seen so far.</summary>
        private int Count
        {
            get;
            set;
        }

        public T Find(T x)
        {
            if (_roots.TryAdd(x, x))
            {
                Count++;
                return x;
            }

            var root = _roots[x];
            return root.Equals(x) ? x : _roots[x] = Find(root);
        }

        public void Union(T x, T y)
        {
            var rootX = Find(x);
            var rootY = Find(y);

            if (rootX.Equals(rootY))
            {
                return;
            }

            Count--;
            var rankX = GetRank(rootX);
            var rankY = GetRank(rootY);

            if (rankX < rankY)
            {
                _roots[rootX] = rootY;
            }
            else if (rankX > rankY)
            {
                _roots[rootY] = rootX;
            }
            else
            {
                _roots[rootX] = rootY;
                _ranks[rootY] = rankY + 1;
            }
        }

        private int GetRank(T x) => _ranks.GetValueOrDefault(x, 1);

        public bool Connected(T x, T y) => Find(x).Equals(Find(y));
    }
}
