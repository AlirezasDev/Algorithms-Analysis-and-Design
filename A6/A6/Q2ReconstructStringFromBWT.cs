using System;
using TestCommon;

namespace A6
{
    public class Q2ReconstructStringFromBWT : Processor
    {
        public Q2ReconstructStringFromBWT(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string>)Solve);

        public string Solve(string bwt)
        {
            int n = bwt.Length;
            int[] counts = new int[128];
            int[] rank = new int[n];
            int dollarIdx = 0;

            for (int i = 0; i < n; i++)
            {
                char ch = bwt[i];
                if (ch == '$') dollarIdx = i;
                rank[i] = counts[ch]++;
            }

            int[] firstOcc = new int[128];
            int sum = 0;
            for (int c = 0; c < 128; c++)
            {
                firstOcc[c] = sum;
                sum += counts[c];
            }

            char[] result = new char[n];
            int pos = dollarIdx;
            for (int i = n - 1; i >= 0; i--)
            {
                char ch = bwt[pos];
                result[i] = ch;
                pos = firstOcc[ch] + rank[pos];
            }
            return new string(result);
        }
    }
}
