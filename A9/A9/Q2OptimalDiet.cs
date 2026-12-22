using System;
using System.Globalization;
using System.Linq;
using TestCommon;

namespace A9
{
    public class Q2OptimalDiet : Processor
    {
        public Q2OptimalDiet(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<int, int, double[,], string>)Solve);

        public string Solve(int N, int M, double[,] matrix1)
        {
            return SimplexSolver.SolveLP(N, M, matrix1);
        }
    }

    internal static class SimplexSolver
    {
        private const double Eps = 1e-9;

        public static string SolveLP(int m, int n, double[,] input)
        {
            // Maximize c^T x subject to A x <= b, x >= 0
            // input has m constraint rows [A | b] and row m has [c | 0]
            int[] basis = new int[m];
            int[] nonBasis = new int[n + 1];
            double[,] d = new double[m + 2, n + 2];

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    d[i, j] = input[i, j];
                basis[i] = n + i;
                d[i, n] = -1.0;
                d[i, n + 1] = input[i, n];
            }

            for (int j = 0; j < n; j++)
            {
                nonBasis[j] = j;
                d[m, j] = -input[m, j];
            }
            nonBasis[n] = -1;
            d[m + 1, n] = 1.0;

            int r = 0;
            for (int i = 1; i < m; i++)
                if (d[i, n + 1] < d[r, n + 1]) r = i;

            if (d[r, n + 1] < -Eps)
            {
                Pivot(d, basis, nonBasis, m, n, r, n);
                if (!SimplexPhase(d, basis, nonBasis, m, n, 1) || d[m + 1, n + 1] < -Eps)
                    return "No Solution";

                for (int i = 0; i < m; i++)
                {
                    if (basis[i] == -1)
                    {
                        int s = -1;
                        for (int j = 0; j <= n; j++)
                        {
                            if (s == -1 || d[i, j] < d[i, s] || (Math.Abs(d[i, j] - d[i, s]) < Eps && nonBasis[j] < nonBasis[s]))
                                s = j;
                        }
                        Pivot(d, basis, nonBasis, m, n, i, s);
                    }
                }
            }

            if (!SimplexPhase(d, basis, nonBasis, m, n, 2))
                return "Infinity";

            double[] x = new double[n];
            for (int i = 0; i < m; i++)
                if (basis[i] >= 0 && basis[i] < n)
                    x[basis[i]] = d[i, n + 1];

            var formatted = x.Select(v =>
            {
                double rounded = Math.Round(v * 2.0, MidpointRounding.AwayFromZero) / 2.0;
                if (Math.Abs(rounded) < Eps) rounded = 0.0;
                return rounded.ToString(CultureInfo.InvariantCulture);
            });
            return "Bounded Solution\n" + string.Join(" ", formatted);
        }

        private static void Pivot(double[,] d, int[] basis, int[] nonBasis, int m, int n, int r, int s)
        {
            double inv = 1.0 / d[r, s];
            for (int i = 0; i < m + 2; i++)
            {
                if (i == r) continue;
                double factor = d[i, s] * inv;
                if (Math.Abs(factor) < 1e-15) continue;
                for (int j = 0; j < n + 2; j++)
                {
                    if (j != s) d[i, j] -= d[r, j] * factor;
                }
            }
            for (int j = 0; j < n + 2; j++)
                if (j != s) d[r, j] *= inv;
            for (int i = 0; i < m + 2; i++)
                if (i != r) d[i, s] *= -inv;
            d[r, s] = inv;
            (basis[r], nonBasis[s]) = (nonBasis[s], basis[r]);
        }

        private static bool SimplexPhase(double[,] d, int[] basis, int[] nonBasis, int m, int n, int phase)
        {
            int xRow = phase == 1 ? m + 1 : m;
            while (true)
            {
                int s = -1;
                for (int j = 0; j <= n; j++)
                {
                    if (phase == 2 && nonBasis[j] == -1) continue;
                    if (s == -1 || d[xRow, j] < d[xRow, s] - Eps ||
                        (Math.Abs(d[xRow, j] - d[xRow, s]) <= Eps && nonBasis[j] < nonBasis[s]))
                    {
                        s = j;
                    }
                }
                if (d[xRow, s] > -Eps) return true;

                int r = -1;
                for (int i = 0; i < m; i++)
                {
                    if (d[i, s] < Eps) continue;
                    if (r == -1 ||
                        d[i, n + 1] / d[i, s] < d[r, n + 1] / d[r, s] - Eps ||
                        (Math.Abs(d[i, n + 1] / d[i, s] - d[r, n + 1] / d[r, s]) <= Eps && basis[i] < basis[r]))
                    {
                        r = i;
                    }
                }
                if (r == -1) return false;
                Pivot(d, basis, nonBasis, m, n, r, s);
            }
        }
    }
}
