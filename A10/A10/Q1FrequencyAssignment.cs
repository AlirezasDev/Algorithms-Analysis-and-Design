using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q1FrequencyAssignment : Processor
    {
        public Q1FrequencyAssignment(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<int, int, long[,], string[]>)Solve);

        public string[] Solve(int V, int E, long[,] matrix)
        {
            int numVars = 3 * V;
            var clauses = new List<string>();

            for (int v = 0; v < V; v++)
            {
                int c1 = 3 * v + 1;
                int c2 = 3 * v + 2;
                int c3 = 3 * v + 3;
                clauses.Add($"{c1} {c2} {c3} 0");
                clauses.Add($"{-c1} {-c2} 0");
                clauses.Add($"{-c1} {-c3} 0");
                clauses.Add($"{-c2} {-c3} 0");
            }

            for (int e = 0; e < E; e++)
            {
                int u = (int)matrix[e, 0] - 1;
                int v = (int)matrix[e, 1] - 1;
                for (int c = 1; c <= 3; c++)
                {
                    clauses.Add($"{-(3 * u + c)} {-(3 * v + c)} 0");
                }
            }

            var output = new List<string>(clauses.Count + 1) { $"{clauses.Count} {numVars}" };
            output.AddRange(clauses);
            return output.ToArray();
        }

        public override Action<string, string> Verifier { get; set; } = TestTools.SatVerifier;
    }
}
