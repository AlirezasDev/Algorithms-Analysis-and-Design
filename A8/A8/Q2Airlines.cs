using System;
using System.Collections.Generic;
using TestCommon;

namespace A8
{
    public class Q2Airlines : Processor
    {
        public Q2Airlines(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long[][], long[]>)Solve);

        public virtual long[] Solve(long flightCount, long crewCount, long[][] info)
        {
            int n = (int)flightCount;
            int m = (int)crewCount;
            int total = n + m + 2;
            int source = 0;
            int sink = total - 1;

            int[,] cap = new int[total, total];
            var adj = new List<int>[total];
            for (int i = 0; i < total; i++) adj[i] = new List<int>();

            void AddEdge(int u, int v)
            {
                cap[u, v] = 1;
                adj[u].Add(v);
                adj[v].Add(u);
            }

            for (int f = 0; f < n; f++) AddEdge(source, 1 + f);
            for (int c = 0; c < m; c++) AddEdge(1 + n + c, sink);
            for (int f = 0; f < n; f++)
            {
                for (int c = 0; c < m; c++)
                {
                    if (info[f][c] == 1) AddEdge(1 + f, 1 + n + c);
                }
            }

            int[] parent = new int[total];
            var queue = new Queue<int>();
            while (true)
            {
                Array.Fill(parent, -1);
                parent[source] = source;
                queue.Clear();
                queue.Enqueue(source);

                while (queue.Count > 0 && parent[sink] == -1)
                {
                    int u = queue.Dequeue();
                    foreach (int v in adj[u])
                    {
                        if (parent[v] == -1 && cap[u, v] > 0)
                        {
                            parent[v] = u;
                            queue.Enqueue(v);
                        }
                    }
                }

                if (parent[sink] == -1) break;

                int cur = sink;
                while (cur != source)
                {
                    int prev = parent[cur];
                    cap[prev, cur] -= 1;
                    cap[cur, prev] += 1;
                    cur = prev;
                }
            }

            long[] result = new long[n];
            for (int f = 0; f < n; f++)
            {
                result[f] = -1;
                for (int c = 0; c < m; c++)
                {
                    if (info[f][c] == 1 && cap[1 + f, 1 + n + c] == 0)
                    {
                        result[f] = c + 1;
                        break;
                    }
                }
            }
            return result;
        }
    }
}
