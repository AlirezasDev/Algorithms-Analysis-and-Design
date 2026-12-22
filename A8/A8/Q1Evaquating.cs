using System;
using System.Collections.Generic;
using TestCommon;

namespace A8
{
    public class Q1Evaquating : Processor
    {
        public Q1Evaquating(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long[][], long>)Solve);

        public virtual long Solve(long nodeCount, long edgeCount, long[][] edges)
        {
            int n = (int)nodeCount;
            var flow = new Dinic(n);
            foreach (var e in edges)
            {
                int u = (int)e[0] - 1;
                int v = (int)e[1] - 1;
                long cap = e[2];
                if (u != v && cap > 0)
                    flow.AddEdge(u, v, cap);
            }
            return flow.MaxFlow(0, n - 1);
        }
    }

    internal sealed class Dinic
    {
        private struct Edge
        {
            public int To;
            public int Rev;
            public long Cap;
        }

        private readonly List<Edge>[] _adj;
        private readonly int[] _level;
        private readonly int[] _iter;

        public Dinic(int n)
        {
            _adj = new List<Edge>[n];
            for (int i = 0; i < n; i++) _adj[i] = new List<Edge>();
            _level = new int[n];
            _iter = new int[n];
        }

        public void AddEdge(int from, int to, long cap)
        {
            _adj[from].Add(new Edge { To = to, Rev = _adj[to].Count, Cap = cap });
            _adj[to].Add(new Edge { To = from, Rev = _adj[from].Count - 1, Cap = 0 });
        }

        public long MaxFlow(int s, int t)
        {
            long flow = 0;
            while (Bfs(s, t))
            {
                Array.Fill(_iter, 0);
                long pushed;
                while ((pushed = Dfs(s, t, long.MaxValue)) > 0)
                    flow += pushed;
            }
            return flow;
        }

        private bool Bfs(int s, int t)
        {
            Array.Fill(_level, -1);
            var q = new Queue<int>();
            _level[s] = 0;
            q.Enqueue(s);
            while (q.Count > 0)
            {
                int u = q.Dequeue();
                foreach (var e in _adj[u])
                {
                    if (e.Cap > 0 && _level[e.To] < 0)
                    {
                        _level[e.To] = _level[u] + 1;
                        q.Enqueue(e.To);
                    }
                }
            }
            return _level[t] >= 0;
        }

        private long Dfs(int u, int t, long pushed)
        {
            if (u == t || pushed == 0) return pushed;
            for (; _iter[u] < _adj[u].Count; _iter[u]++)
            {
                Edge e = _adj[u][_iter[u]];
                if (e.Cap > 0 && _level[u] + 1 == _level[e.To])
                {
                    long tr = Dfs(e.To, t, Math.Min(pushed, e.Cap));
                    if (tr > 0)
                    {
                        e.Cap -= tr;
                        _adj[u][_iter[u]] = e;
                        Edge rev = _adj[e.To][e.Rev];
                        rev.Cap += tr;
                        _adj[e.To][e.Rev] = rev;
                        return tr;
                    }
                }
            }
            return 0;
        }
    }
}
