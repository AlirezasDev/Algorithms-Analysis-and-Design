using System;
using System.Collections.Generic;
using TestCommon;

namespace A2
{
    public class Q1ShortestPath : Processor
    {
        public Q1ShortestPath(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long, long, long>)Solve);

        public long Solve(long NodeCount, long[][] edges, long StartNode, long EndNode)
        {
            int n = (int)NodeCount;
            var adj = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                adj[e[1]].Add((int)e[0]);
            }

            int[] dist = new int[n + 1];
            Array.Fill(dist, -1);
            var queue = new Queue<int>();
            dist[StartNode] = 0;
            queue.Enqueue((int)StartNode);

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                if (u == EndNode) return dist[u];
                foreach (int v in adj[u])
                {
                    if (dist[v] == -1)
                    {
                        dist[v] = dist[u] + 1;
                        queue.Enqueue(v);
                    }
                }
            }
            return -1;
        }
    }
}
