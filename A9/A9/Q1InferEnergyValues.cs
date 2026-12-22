using System;
using TestCommon;

namespace A9
{
    public class Q1InferEnergyValues : Processor
    {
        public Q1InferEnergyValues(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, double[,], double[]>)Solve);

        public double[] Solve(long MATRIX_SIZE, double[,] matrix)
        {
            int n = (int)MATRIX_SIZE;
            double[,] a = (double[,])matrix.Clone();

            for (int col = 0; col < n; col++)
            {
                int pivot = col;
                for (int row = col + 1; row < n; row++)
                {
                    if (Math.Abs(a[row, col]) > Math.Abs(a[pivot, col]))
                        pivot = row;
                }

                if (pivot != col)
                {
                    for (int j = col; j <= n; j++)
                        (a[col, j], a[pivot, j]) = (a[pivot, j], a[col, j]);
                }

                double diag = a[col, col];
                for (int j = col; j <= n; j++)
                    a[col, j] /= diag;

                for (int row = 0; row < n; row++)
                {
                    if (row == col) continue;
                    double factor = a[row, col];
                    if (Math.Abs(factor) < 1e-12) continue;
                    for (int j = col; j <= n; j++)
                        a[row, j] -= factor * a[col, j];
                }
            }

            double[] result = new double[n];
            for (int i = 0; i < n; i++)
            {
                double val = Math.Round(a[i, n] * 2.0, MidpointRounding.AwayFromZero) / 2.0;
                result[i] = val == 0.0 ? 0.0 : val;
            }
            return result;
        }
    }
}
