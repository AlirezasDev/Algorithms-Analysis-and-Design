using System;
using System.Collections.Generic;
using System.Linq;
using TestCommon;

namespace E1
{
    public class Q2RoadReconstruction : Processor
    {
        public Q2RoadReconstruction(string testDataName) : base(testDataName) { }

        public override Action<string, string> Verifier => RoadReconstructionVerifier.Verify;

        public override string Process(string inStr)
        {
            TestTools.ParseGraph(inStr, out long count, out long[][] data);
            return string.Join("\n", Solve(count, data).Select(edge => string.Join(" ", edge)));
        }

        public long[][] Solve(long n, long[][] distance)
        {
            int count = (int)n;
            // O(n^2) Prim's MST
            bool[] inMst = new bool[count];
            long[] key = new long[count];
            int[] parent = new int[count];
            Array.Fill(key, long.MaxValue);
            Array.Fill(parent, -1);
            key[0] = 0;

            var result = new List<long[]>(count);
            var adj = new List<(int To, long W)>[count];
            for (int i = 0; i < count; i++) adj[i] = new List<(int, long)>();
            var used = new bool[count, count];

            for (int iter = 0; iter < count; iter++)
            {
                int u = -1;
                for (int i = 0; i < count; i++)
                {
                    if (!inMst[i] && (u == -1 || key[i] < key[u])) u = i;
                }
                inMst[u] = true;
                if (parent[u] != -1)
                {
                    int p = parent[u];
                    long w = distance[p][u];
                    result.Add(new long[] { p + 1, u + 1, w });
                    adj[p].Add((u, w));
                    adj[u].Add((p, w));
                    used[p, u] = used[u, p] = true;
                }
                for (int v = 0; v < count; v++)
                {
                    if (!inMst[v] && distance[u][v] < key[v])
                    {
                        key[v] = distance[u][v];
                        parent[v] = u;
                    }
                }
            }

            // Find the single extra edge whose tree distance differs from distance[u][v]
            long bestW = long.MaxValue;
            int bestU = -1, bestV = -1;
            var stack = new Stack<(int Node, int Prev, long Dist)>();
            for (int s = 0; s < count; s++)
            {
                stack.Push((s, -1, 0));
                while (stack.Count > 0)
                {
                    var (u, p, d) = stack.Pop();
                    if (u > s && !used[s, u] && d != distance[s][u] && distance[s][u] < bestW)
                    {
                        bestW = distance[s][u];
                        bestU = s;
                        bestV = u;
                    }
                    foreach (var (v, w) in adj[u])
                    {
                        if (v != p) stack.Push((v, u, d + w));
                    }
                }
            }

            if (bestU == -1)
            {
                for (int i = 0; i < count && bestU == -1; i++)
                {
                    for (int j = i + 1; j < count; j++)
                    {
                        if (!used[i, j]) { bestU = i; bestV = j; bestW = distance[i][j]; break; }
                    }
                }
            }

            if (bestU != -1) result.Add(new long[] { bestU + 1, bestV + 1, bestW });
            return result.ToArray();
        }
    }
}
