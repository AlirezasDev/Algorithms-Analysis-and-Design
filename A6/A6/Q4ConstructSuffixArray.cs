using System;
using TestCommon;

namespace A6
{
    public class Q4ConstructSuffixArray : Processor
    {
        public Q4ConstructSuffixArray(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long[]>)Solve);

        public long[] Solve(string text)
        {
            int[] sa = BuildSuffixArray(text);
            long[] res = new long[sa.Length];
            for (int i = 0; i < sa.Length; i++) res[i] = sa[i];
            return res;
        }

        public static int[] BuildSuffixArray(string s)
        {
            int n = s.Length;
            int[] order = new int[n];
            int[] count = new int[128];
            for (int i = 0; i < n; i++) count[s[i]]++;
            for (int j = 1; j < 128; j++) count[j] += count[j - 1];
            for (int i = n - 1; i >= 0; i--) order[--count[s[i]]] = i;

            int[] cls = new int[n];
            cls[order[0]] = 0;
            for (int i = 1; i < n; i++)
                cls[order[i]] = cls[order[i - 1]] + (s[order[i]] != s[order[i - 1]] ? 1 : 0);

            int[] cnt = new int[n];
            int[] newOrder = new int[n];
            int[] newCls = new int[n];
            int len = 1;
            while (len < n)
            {
                Array.Clear(cnt, 0, n);
                for (int i = 0; i < n; i++) cnt[cls[i]]++;
                for (int j = 1; j < n; j++) cnt[j] += cnt[j - 1];
                for (int i = n - 1; i >= 0; i--)
                {
                    int start = (order[i] - len + n) % n;
                    newOrder[--cnt[cls[start]]] = start;
                }
                newCls[newOrder[0]] = 0;
                for (int i = 1; i < n; i++)
                {
                    int cur = newOrder[i], prev = newOrder[i - 1];
                    int mid = (cur + len) % n, midPrev = (prev + len) % n;
                    newCls[cur] = newCls[prev] + (cls[cur] != cls[prev] || cls[mid] != cls[midPrev] ? 1 : 0);
                }
                (order, newOrder) = (newOrder, order);
                (cls, newCls) = (newCls, cls);
                len *= 2;
            }
            return order;
        }
    }
}
