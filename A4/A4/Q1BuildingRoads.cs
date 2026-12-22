using System;
using TestCommon;

namespace A4
{
    public class Q1BuildingRoads : Processor
    {
        public Q1BuildingRoads(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], double>)Solve);

        public double Solve(long pointCount, long[][] points)
        {
            int n = (int)pointCount;
            if (n <= 1) return 0.0;

            bool[] inMst = new bool[n];
            double[] minDist = new double[n];
            Array.Fill(minDist, double.PositiveInfinity);
            minDist[0] = 0.0;

            double total = 0.0;
            for (int iter = 0; iter < n; iter++)
            {
                int u = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!inMst[i] && (u == -1 || minDist[i] < minDist[u]))
                        u = i;
                }

                inMst[u] = true;
                total += minDist[u];

                long ux = points[u][0], uy = points[u][1];
                for (int v = 0; v < n; v++)
                {
                    if (inMst[v]) continue;
                    double dx = ux - points[v][0];
                    double dy = uy - points[v][1];
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    if (d < minDist[v]) minDist[v] = d;
                }
            }
            return Math.Round(total, 6);
        }
    }
}
