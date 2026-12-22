using System;
using TestCommon;

namespace A9
{
    public class Q3OnlineAdAllocation : Processor
    {
        public Q3OnlineAdAllocation(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<int, int, double[,], string>)Solve);

        public string Solve(int c, int v, double[,] matrix1)
        {
            return SimplexSolver.SolveLP(c, v, matrix1);
        }
    }
}
