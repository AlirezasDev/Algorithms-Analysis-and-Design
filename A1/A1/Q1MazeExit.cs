using System;
using System.Collections.Generic;
using TestCommon;

namespace A1
{
    public class Q1MazeExit : Processor
    {
        public Q1MazeExit(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long, long, long>)Solve);

        public long Solve(long nodeCount, long[][] edges, long StartNode, long EndNode)
        {
            int n = (int)nodeCount;
            var adj = new List<int>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                adj[e[1]].Add((int)e[0]);
            }

            bool[] visited = new bool[n + 1];
            var queue = new Queue<int>();
            queue.Enqueue((int)StartNode);
            visited[StartNode] = true;

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                if (u == EndNode) return 1;
                foreach (int v in adj[u])
                {
                    if (!visited[v])
                    {
                        visited[v] = true;
                        queue.Enqueue(v);
                    }
                }
            }
            return 0;
        }
    }
}

