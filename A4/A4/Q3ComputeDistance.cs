using System;
using System.Collections.Generic;
using System.Linq;
using TestCommon;

namespace A4
{
    public class Q3ComputeDistance : Processor
    {
        public Q3ComputeDistance(string testDataName) : base(testDataName) { }

        public static readonly char[] IgnoreChars = new char[] { '\n', '\r', ' ' };
        public static readonly char[] NewLineChars = new char[] { '\n', '\r' };

        private static double[][] ReadTree(IEnumerable<string> lines)
        {
            return lines.Select(line =>
                line.Split(IgnoreChars, StringSplitOptions.RemoveEmptyEntries)
                    .Select(n => double.Parse(n)).ToArray()).ToArray();
        }

        public override string Process(string inStr) =>
            Process(inStr, (Func<long, long, double[][], double[][], long, long[][], double[]>)Solve);

        public static string Process(string inStr, Func<long, long, double[][], double[][], long, long[][], double[]> processor)
        {
            var lines = inStr.Split(NewLineChars, StringSplitOptions.RemoveEmptyEntries);
            long[] count = lines.First().Split(IgnoreChars, StringSplitOptions.RemoveEmptyEntries)
                .Select(n => long.Parse(n)).ToArray();
            double[][] points = ReadTree(lines.Skip(1).Take((int)count[0]));
            double[][] edges = ReadTree(lines.Skip(1 + (int)count[0]).Take((int)count[1]));
            long queryCount = long.Parse(lines.Skip(1 + (int)count[0] + (int)count[1]).Take(1).FirstOrDefault());
            long[][] queries = ReadTree(lines.Skip(2 + (int)count[0] + (int)count[1]))
                .Select(x => x.Select(z => (long)z).ToArray()).ToArray();

            return string.Join("\n", processor(count[0], count[1], points, edges, queryCount, queries));
        }

        public double[] Solve(
            long nodeCount,
            long edgeCount,
            double[][] points,
            double[][] edges,
            long queriesCount,
            long[][] queries)
        {
            int n = (int)nodeCount;
            var adj = new List<(int To, double W)>[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<(int, double)>();
            foreach (var e in edges)
            {
                adj[(int)e[0]].Add(((int)e[1], e[2]));
            }

            double[] dist = new double[n + 1];
            int[] stamp = new int[n + 1];
            int[] closed = new int[n + 1];
            double[] results = new double[queriesCount];
            int gen = 0;

            for (int qi = 0; qi < queriesCount; qi++)
            {
                int s = (int)queries[qi][0];
                int t = (int)queries[qi][1];
                if (s == t)
                {
                    results[qi] = 0;
                    continue;
                }

                gen++;
                double tx = points[t - 1][0], ty = points[t - 1][1];
                var pq = new PriorityQueue<int, double>();
                stamp[s] = gen;
                dist[s] = 0.0;
                double hs = Heuristic(points[s - 1][0], points[s - 1][1], tx, ty);
                pq.Enqueue(s, hs);

                double answer = -1;
                while (pq.TryDequeue(out int u, out _))
                {
                    if (closed[u] == gen) continue;
                    closed[u] = gen;
                    if (u == t)
                    {
                        answer = dist[u];
                        break;
                    }

                    double du = dist[u];
                    foreach (var (v, w) in adj[u])
                    {
                        if (closed[v] == gen) continue;
                        double nd = du + w;
                        if (stamp[v] != gen || nd < dist[v])
                        {
                            stamp[v] = gen;
                            dist[v] = nd;
                            double hv = Heuristic(points[v - 1][0], points[v - 1][1], tx, ty);
                            pq.Enqueue(v, nd + hv);
                        }
                    }
                }
                results[qi] = answer;
            }
            return results;
        }

        private static double Heuristic(double x1, double y1, double x2, double y2)
        {
            double dx = x1 - x2;
            double dy = y1 - y2;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
