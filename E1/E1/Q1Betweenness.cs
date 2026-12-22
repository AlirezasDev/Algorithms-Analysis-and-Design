using System;
using System.Collections.Generic;
using TestCommon;

namespace E1
{
    public class Q1Betweenness : Processor
    {
        public Q1Betweenness(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long[]>)Solve);

        public long[] Solve(long NodeCount, long[][] edges)
        {
            int n = (int)NodeCount;
            var adj = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
            }
            for (int i = 1; i <= n; i++) adj[i].Sort((a, b) => b.CompareTo(a));

            long[] betweenness = new long[n];
            int[] dist = new int[n + 1];
            int[] parent = new int[n + 1];
            var queue = new Queue<int>();

            for (int s = 1; s <= n; s++)
            {
                Array.Fill(dist, -1);
                Array.Fill(parent, 0);
                dist[s] = 0;
                queue.Enqueue(s);

                var order = new List<int>();
                while (queue.Count > 0)
                {
                    int u = queue.Dequeue();
                    order.Add(u);
                    foreach (int v in adj[u])
                    {
                        if (dist[v] == -1)
                        {
                            dist[v] = dist[u] + 1;
                            parent[v] = u;
                            queue.Enqueue(v);
                        }
                    }
                }

                long[] subtree = new long[n + 1];
                for (int i = order.Count - 1; i >= 1; i--)
                {
                    int v = order[i];
                    int p = parent[v];
                    if (p != s)
                    {
                        betweenness[p - 1] += subtree[v] + 1;
                    }
                    subtree[p] += subtree[v] + 1;
                }
            }
            return betweenness;
        }
    }
}
