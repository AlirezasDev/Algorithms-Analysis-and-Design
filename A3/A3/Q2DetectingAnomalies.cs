using System;
using TestCommon;

namespace A3
{
    public class Q2DetectingAnomalies : Processor
    {
        public Q2DetectingAnomalies(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long>)Solve);

        public long Solve(long nodeCount, long[][] edges)
        {
            int n = (int)nodeCount;
            long[] dist = new long[n + 1];

            for (int iter = 0; iter < n; iter++)
            {
                bool updated = false;
                foreach (var e in edges)
                {
                    long u = e[0], v = e[1], w = e[2];
                    if (dist[u] + w < dist[v])
                    {
                        dist[v] = dist[u] + w;
                        updated = true;
                        if (iter == n - 1) return 1;
                    }
                }
                if (!updated) break;
            }
            return 0;
        }
    }
}
