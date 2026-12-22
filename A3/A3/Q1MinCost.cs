using System;
using System.Collections.Generic;
using TestCommon;

namespace A3
{
    public class Q1MinCost : Processor
    {
        public Q1MinCost(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long, long, long>)Solve);

        public long Solve(long nodeCount, long[][] edges, long startNode, long endNode)
        {
            int n = (int)nodeCount;
            var adj = new List<(int To, long Weight)>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<(int, long)>();
            foreach (var e in edges)
            {
                adj[e[0]].Add(((int)e[1], e[2]));
            }

            long[] dist = new long[n + 1];
            Array.Fill(dist, long.MaxValue);
            dist[startNode] = 0;

            var pq = new PriorityQueue<int, long>();
            pq.Enqueue((int)startNode, 0);

            while (pq.TryDequeue(out int u, out long d))
            {
                if (d > dist[u]) continue;
                if (u == endNode) return d;
                foreach (var (v, w) in adj[u])
                {
                    long nd = d + w;
                    if (nd < dist[v])
                    {
                        dist[v] = nd;
                        pq.Enqueue(v, nd);
                    }
                }
            }
            return -1;
        }
    }
}
