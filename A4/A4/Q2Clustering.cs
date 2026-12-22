using System;
using System.Collections.Generic;
using TestCommon;

namespace A4
{
    public class Q2Clustering : Processor
    {
        public Q2Clustering(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long, double>)Solve);

        public double Solve(long pointCount, long[][] points, long clusterCount)
        {
            int n = (int)pointCount;
            var edges = new List<(int U, int V, double Dist)>(n * (n - 1) / 2);
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    double dx = points[i][0] - points[j][0];
                    double dy = points[i][1] - points[j][1];
                    edges.Add((i, j, Math.Sqrt(dx * dx + dy * dy)));
                }
            }
            edges.Sort((a, b) => a.Dist.CompareTo(b.Dist));

            int[] parent = new int[n];
            int[] rank = new int[n];
            for (int i = 0; i < n; i++) parent[i] = i;

            int components = n;
            foreach (var (u, v, dist) in edges)
            {
                int ru = Find(parent, u);
                int rv = Find(parent, v);
                if (ru != rv)
                {
                    if (components == clusterCount)
                        return Math.Round(dist, 6);

                    if (rank[ru] < rank[rv]) (ru, rv) = (rv, ru);
                    parent[rv] = ru;
                    if (rank[ru] == rank[rv]) rank[ru]++;
                    components--;
                }
            }
            return 0.0;
        }

        private static int Find(int[] parent, int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }
    }
}
