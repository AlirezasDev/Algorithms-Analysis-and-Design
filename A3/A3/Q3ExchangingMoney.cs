using System;
using System.Collections.Generic;
using TestCommon;

namespace A3
{
    public class Q3ExchangingMoney : Processor
    {
        public Q3ExchangingMoney(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long, string[]>)Solve);

        public string[] Solve(long nodeCount, long[][] edges, long startNode)
        {
            int n = (int)nodeCount;
            long[] dist = new long[n + 1];
            Array.Fill(dist, long.MaxValue);
            dist[startNode] = 0;

            var adj = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges) adj[e[0]].Add((int)e[1]);

            for (int iter = 0; iter < n - 1; iter++)
            {
                bool updated = false;
                foreach (var e in edges)
                {
                    int u = (int)e[0], v = (int)e[1];
                    long w = e[2];
                    if (dist[u] != long.MaxValue && dist[u] + w < dist[v])
                    {
                        dist[v] = dist[u] + w;
                        updated = true;
                    }
                }
                if (!updated) break;
            }

            bool[] negInf = new bool[n + 1];
            var queue = new Queue<int>();
            foreach (var e in edges)
            {
                int u = (int)e[0], v = (int)e[1];
                long w = e[2];
                if (dist[u] != long.MaxValue && dist[u] + w < dist[v] && !negInf[v])
                {
                    negInf[v] = true;
                    queue.Enqueue(v);
                }
            }

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                foreach (int v in adj[u])
                {
                    if (!negInf[v])
                    {
                        negInf[v] = true;
                        queue.Enqueue(v);
                    }
                }
            }

            string[] result = new string[n];
            for (int i = 1; i <= n; i++)
            {
                if (dist[i] == long.MaxValue) result[i - 1] = "*";
                else if (negInf[i]) result[i - 1] = "-";
                else result[i - 1] = dist[i].ToString();
            }
            return result;
        }
    }
}
