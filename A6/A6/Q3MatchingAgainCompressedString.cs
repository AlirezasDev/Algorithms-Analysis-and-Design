using System;
using TestCommon;

namespace A6
{
    public class Q3MatchingAgainCompressedString : Processor
    {
        public Q3MatchingAgainCompressedString(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long, string[], long[]>)Solve);

        private static int CharIndex(char c) => c switch
        {
            '$' => 0,
            'A' => 1,
            'C' => 2,
            'G' => 3,
            'T' => 4,
            _ => -1
        };

        public long[] Solve(string text, long n, string[] patterns)
        {
            int len = text.Length;
            int[,] occ = new int[5, len + 1];
            int[] totals = new int[5];

            for (int i = 0; i < len; i++)
            {
                for (int c = 0; c < 5; c++) occ[c, i + 1] = occ[c, i];
                int ci = CharIndex(text[i]);
                if (ci >= 0)
                {
                    occ[ci, i + 1]++;
                    totals[ci]++;
                }
            }

            int[] firstOcc = new int[5];
            int sum = 0;
            for (int c = 0; c < 5; c++)
            {
                firstOcc[c] = sum;
                sum += totals[c];
            }

            long[] answers = new long[n];
            for (int pi = 0; pi < n; pi++)
            {
                string pat = patterns[pi];
                int top = 0;
                int bottom = len - 1;
                for (int i = pat.Length - 1; i >= 0 && top <= bottom; i--)
                {
                    int ci = CharIndex(pat[i]);
                    if (ci < 0)
                    {
                        top = bottom + 1;
                        break;
                    }
                    int cTop = occ[ci, top];
                    int cBottom = occ[ci, bottom + 1];
                    if (cBottom > cTop)
                    {
                        top = firstOcc[ci] + cTop;
                        bottom = firstOcc[ci] + cBottom - 1;
                    }
                    else
                    {
                        top = bottom + 1;
                        break;
                    }
                }
                answers[pi] = top <= bottom ? (bottom - top + 1) : 0;
            }
            return answers;
        }
    }
}
