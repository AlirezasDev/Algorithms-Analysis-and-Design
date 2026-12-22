using System;
using System.Collections.Generic;
using TestCommon;

namespace A7
{
    public class Q1FindAllOccur : Processor
    {
        public Q1FindAllOccur(string testDataName) : base(testDataName)
        {
            VerifyResultWithoutOrder = true;
        }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string, long[]>)Solve, "\n");

        protected virtual long[] Solve(string text, string pattern)
        {
            string combined = pattern + "$" + text;
            int n = combined.Length;
            int pLen = pattern.Length;
            int[] prefix = new int[n];
            int border = 0;

            for (int i = 1; i < n; i++)
            {
                while (border > 0 && combined[i] != combined[border])
                    border = prefix[border - 1];
                if (combined[i] == combined[border])
                    border++;
                else
                    border = 0;
                prefix[i] = border;
            }

            var matches = new List<long>();
            for (int i = pLen + 1; i < n; i++)
            {
                if (prefix[i] == pLen)
                    matches.Add(i - 2 * pLen);
            }
            return matches.Count == 0 ? new long[] { -1 } : matches.ToArray();
        }
    }
}
