using System;
using TestCommon;

namespace A8
{
    public class Q3Stocks : Processor
    {
        public Q3Stocks(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long[][], long>)Solve);

        public virtual long Solve(long stockCount, long pointCount, long[][] matrix)
        {
            int n = (int)stockCount;
            int k = (int)pointCount;
            bool[,] less = new bool[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue;
                    bool ok = true;
                    for (int p = 0; p < k; p++)
                    {
                        if (matrix[i][p] >= matrix[j][p])
                        {
                            ok = false;
                            break;
                        }
                    }
                    less[i, j] = ok;
                }
            }

            int[] matchRight = new int[n];
            Array.Fill(matchRight, -1);
            int maxMatching = 0;

            for (int u = 0; u < n; u++)
            {
                bool[] visited = new bool[n];
                if (Dfs(u, n, less, visited, matchRight))
                    maxMatching++;
            }

            return n - maxMatching;
        }

        private static bool Dfs(int u, int n, bool[,] less, bool[] visited, int[] matchRight)
        {
            for (int v = 0; v < n; v++)
            {
                if (less[u, v] && !visited[v])
                {
                    visited[v] = true;
                    if (matchRight[v] == -1 || Dfs(matchRight[v], n, less, visited, matchRight))
                    {
                        matchRight[v] = u;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
