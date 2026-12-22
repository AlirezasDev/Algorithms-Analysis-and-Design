using System;
using System.Collections.Generic;
using TestCommon;

namespace A1
{
    public class Q3Acyclic : Processor
    {
        public Q3Acyclic(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long>)Solve);

        public long Solve(long nodeCount, long[][] edges)
        {
            int n = (int)nodeCount;
            var adj = new List<int>[n + 1];
            int[] inDegree = new int[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                inDegree[e[1]]++;
            }

            var queue = new Queue<int>();
            for (int i = 1; i <= n; i++)
                if (inDegree[i] == 0) queue.Enqueue(i);

            int visited = 0;
            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                visited++;
                foreach (int v in adj[u])
                {
                    inDegree[v]--;
                    if (inDegree[v] == 0) queue.Enqueue(v);
                }
            }
            return visited == n ? 0 : 1;
        }
    }
}

