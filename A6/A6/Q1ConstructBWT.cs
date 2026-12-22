using System;
using System.Text;
using TestCommon;

namespace A6
{
    public class Q1ConstructBWT : Processor
    {
        public Q1ConstructBWT(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string>)Solve);

        public string Solve(string text)
        {
            int n = text.Length;
            int[] sa = Q4ConstructSuffixArray.BuildSuffixArray(text);
            var sb = new StringBuilder(n);
            for (int i = 0; i < n; i++)
                sb.Append(text[(sa[i] + n - 1) % n]);
            return sb.ToString();
        }
    }
}
