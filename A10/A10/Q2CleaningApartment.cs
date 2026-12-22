using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q2CleaningApartment : Processor
    {
        public Q2CleaningApartment(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<int, int, long[,], string[]>)Solve);

        public string[] Solve(int V, int E, long[,] matrix)
        {
            int numVars = V * V;
            bool[,] adj = new bool[V, V];
            for (int e = 0; e < E; e++)
            {
                int u = (int)matrix[e, 0] - 1;
                int v = (int)matrix[e, 1] - 1;
                adj[u, v] = adj[v, u] = true;
            }

            int Var(int vertex, int pos) => vertex * V + pos + 1;
            var clauses = new List<string>();

            // Each vertex appears at least once and at most once
            for (int v = 0; v < V; v++)
            {
                var lits = new int[V];
                for (int p = 0; p < V; p++) lits[p] = Var(v, p);
                clauses.Add(string.Join(" ", lits) + " 0");
                for (int p1 = 0; p1 < V; p1++)
                    for (int p2 = p1 + 1; p2 < V; p2++)
                        clauses.Add($"{-Var(v, p1)} {-Var(v, p2)} 0");
            }

            // Each position has at least one vertex and at most one vertex
            for (int p = 0; p < V; p++)
            {
                var lits = new int[V];
                for (int v = 0; v < V; v++) lits[v] = Var(v, p);
                clauses.Add(string.Join(" ", lits) + " 0");
                for (int v1 = 0; v1 < V; v1++)
                    for (int v2 = v1 + 1; v2 < V; v2++)
                        clauses.Add($"{-Var(v1, p)} {-Var(v2, p)} 0");
            }

            // Non-adjacent vertices cannot be in consecutive positions
            for (int u = 0; u < V; u++)
            {
                for (int v = 0; v < V; v++)
                {
                    if (u == v || adj[u, v]) continue;
                    for (int p = 0; p < V - 1; p++)
                    {
                        clauses.Add($"{-Var(u, p)} {-Var(v, p + 1)} 0");
                    }
                }
            }

            var output = new List<string>(clauses.Count + 1) { $"{clauses.Count} {numVars}" };
            output.AddRange(clauses);
            return output.ToArray();
        }

        public override Action<string, string> Verifier { get; set; } = TestTools.SatVerifier;
    }
}
