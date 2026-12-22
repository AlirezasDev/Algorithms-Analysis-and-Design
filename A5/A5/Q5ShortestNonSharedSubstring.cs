using System;
using TestCommon;

namespace A5
{
    public class Q5ShortestNonSharedSubstring : Processor
    {
        public Q5ShortestNonSharedSubstring(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string, string>)Solve);

        private string Solve(string text1, string text2)
        {
            int n1 = text1.Length;
            string combined = text1 + "#" + text2 + "$";
            int n = combined.Length;

            int[] sa = BuildSuffixArray(combined);
            int[] rank = new int[n];
            for (int i = 0; i < n; i++) rank[sa[i]] = i;

            int[] lcp = new int[n];
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                int r = rank[i];
                if (r == n - 1) { k = 0; continue; }
                int j = sa[r + 1];
                while (i + k < n && j + k < n && combined[i + k] == combined[j + k]) k++;
                lcp[r] = k;
                if (k > 0) k--;
            }

            // For each suffix in text1 (sa[i] < n1), find max LCP with any suffix in text2 (sa[j] > n1)
            int[] maxLcp2 = new int[n];
            int runningMin = 0;
            bool seen2 = false;
            for (int i = 0; i < n; i++)
            {
                if (sa[i] > n1)
                {
                    seen2 = true;
                    runningMin = int.MaxValue;
                }
                else if (sa[i] < n1 && seen2)
                {
                    maxLcp2[i] = Math.Max(maxLcp2[i], runningMin);
                }
                if (i < n - 1) runningMin = Math.Min(runningMin, lcp[i]);
            }

            runningMin = 0;
            seen2 = false;
            for (int i = n - 1; i >= 0; i--)
            {
                if (sa[i] > n1)
                {
                    seen2 = true;
                    runningMin = int.MaxValue;
                }
                else if (sa[i] < n1 && seen2)
                {
                    maxLcp2[i] = Math.Max(maxLcp2[i], runningMin);
                }
                if (i > 0) runningMin = Math.Min(runningMin, lcp[i - 1]);
            }

            int bestLen = int.MaxValue;
            int bestStart = 0;
            for (int i = 0; i < n; i++)
            {
                if (sa[i] < n1)
                {
                    int needed = maxLcp2[i] + 1;
                    if (sa[i] + needed <= n1 && (needed < bestLen || (needed == bestLen && sa[i] < bestStart)))
                    {
                        bestLen = needed;
                        bestStart = sa[i];
                    }
                }
            }
            return text1.Substring(bestStart, bestLen);
        }

        private static int[] BuildSuffixArray(string s)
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
