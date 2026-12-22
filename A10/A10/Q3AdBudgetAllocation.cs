using System;
using System.Collections.Generic;
using TestCommon;

namespace A10
{
    public class Q3AdBudgetAllocation : Processor
    {
        public Q3AdBudgetAllocation(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long[][], long[], string[]>)Solve);

        public string[] Solve(long eqCount, long varCount, long[][] A, long[] b)
        {
            var clauses = new List<string>();
            for (int i = 0; i < eqCount; i++)
            {
                var nonZero = new List<int>(3);
                for (int j = 0; j < varCount; j++)
                {
                    if (A[i][j] != 0) nonZero.Add(j);
                }

                int k = nonZero.Count;
                int masks = 1 << k;
                for (int mask = 0; mask < masks; mask++)
                {
                    long sum = 0;
                    for (int bit = 0; bit < k; bit++)
                    {
                        if (((mask >> bit) & 1) == 1)
                            sum += A[i][nonZero[bit]];
                    }
                    if (sum > b[i])
                    {
                        if (k == 0)
                        {
                            clauses.Add("1 0");
                            clauses.Add("-1 0");
                        }
                        else
                        {
                            var lits = new List<int>(k);
                            for (int bit = 0; bit < k; bit++)
                            {
                                int varId = nonZero[bit] + 1;
                                lits.Add(((mask >> bit) & 1) == 1 ? -varId : varId);
                            }
                            clauses.Add(string.Join(" ", lits) + " 0");
                        }
                    }
                }
            }

            if (clauses.Count == 0)
            {
                clauses.Add("1 -1 0");
            }

            var output = new List<string>(clauses.Count + 1) { $"{clauses.Count} {varCount}" };
            output.AddRange(clauses);
            return output.ToArray();
        }

        public override Action<string, string> Verifier { get; set; } = TestTools.SatVerifier;
    }
}
