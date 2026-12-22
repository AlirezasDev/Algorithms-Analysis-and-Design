using System;
using System.Collections.Generic;
using TestCommon;

namespace A7
{
    public class Q3PatternMatchingSuffixArray : Processor
    {
        public Q3PatternMatchingSuffixArray(string testDataName) : base(testDataName)
        {
            VerifyResultWithoutOrder = true;
        }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long, string[], long[]>)Solve, "\n");

        protected virtual long[] Solve(string text, long n, string[] patterns)
        {
            string s = text + "$";
            int[] sa = Q2CunstructSuffixArray.BuildSuffixArray(s);
            int len = s.Length;
            var found = new HashSet<long>();

            foreach (string pat in patterns)
            {
                int lo = 0, hi = len;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    if (CompareSuffix(s, sa[mid], pat) < 0) lo = mid + 1;
                    else hi = mid;
                }
                int start = lo;

                hi = len;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    if (CompareSuffix(s, sa[mid], pat) <= 0) lo = mid + 1;
                    else hi = mid;
                }
                int end = lo;

                for (int i = start; i < end; i++)
                    found.Add(sa[i]);
            }

            if (found.Count == 0) return new long[] { -1 };
            var res = new long[found.Count];
            found.CopyTo(res);
            return res;
        }

        private static int CompareSuffix(string s, int suffixStart, string pattern)
        {
            int i = 0;
            while (i < pattern.Length && suffixStart + i < s.Length)
            {
                if (s[suffixStart + i] != pattern[i])
                    return s[suffixStart + i].CompareTo(pattern[i]);
                i++;
            }
            return i == pattern.Length ? 0 : -1;
        }
    }
}
