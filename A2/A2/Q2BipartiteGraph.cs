using System;
using System.Collections.Generic;
using TestCommon;

namespace A2
{
    public class Q2BipartiteGraph : Processor
    {
        public Q2BipartiteGraph(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long>)Solve);

        public long Solve(long NodeCount, long[][] edges)
        {
            int n = (int)NodeCount;
            var adj = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                adj[e[1]].Add((int)e[0]);
            }

            int[] color = new int[n + 1];
            var queue = new Queue<int>();

            for (int start = 1; start <= n; start++)
            {
                if (color[start] != 0) continue;
                color[start] = 1;
                queue.Enqueue(start);
                while (queue.Count > 0)
                {
                    int u = queue.Dequeue();
                    foreach (int v in adj[u])
                    {
                        if (color[v] == 0)
                        {
                            color[v] = -color[u];
                            queue.Enqueue(v);
                        }
                        else if (color[v] == color[u])
                        {
                            return 0;
                        }
                    }
                }
            }
            return 1;
        }
    }
}
