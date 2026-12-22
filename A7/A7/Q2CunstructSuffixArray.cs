using System;
using TestCommon;

namespace A7
{
    public class Q2CunstructSuffixArray : Processor
    {
        public Q2CunstructSuffixArray(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long[]>)Solve);

        protected virtual long[] Solve(string text)
        {
            int[] order = BuildSuffixArray(text);
            long[] res = new long[order.Length];
            for (int i = 0; i < order.Length; i++) res[i] = order[i];
            return res;
        }

        public static int[] BuildSuffixArray(string s)
        {
            int n = s.Length;
            int[] order = SortCharacters(s);
            int[] cls = ComputeCharClasses(s, order);
            int len = 1;
            while (len < n)
            {
                order = SortDoubled(s, len, order, cls);
                cls = UpdateClasses(order, cls, len);
                len *= 2;
            }
            return order;
        }

        private static int[] SortCharacters(string s)
        {
            int n = s.Length;
            int[] order = new int[n];
            int[] count = new int[128];
            for (int i = 0; i < n; i++) count[s[i]]++;
            for (int j = 1; j < 128; j++) count[j] += count[j - 1];
            for (int i = n - 1; i >= 0; i--)
            {
                int c = s[i];
                count[c]--;
                order[count[c]] = i;
            }
            return order;
        }

        private static int[] ComputeCharClasses(string s, int[] order)
        {
            int n = s.Length;
            int[] cls = new int[n];
            cls[order[0]] = 0;
            for (int i = 1; i < n; i++)
            {
                cls[order[i]] = cls[order[i - 1]] + (s[order[i]] != s[order[i - 1]] ? 1 : 0);
            }
            return cls;
        }

        private static int[] SortDoubled(string s, int len, int[] order, int[] cls)
        {
            int n = s.Length;
            int[] count = new int[n];
            int[] newOrder = new int[n];
            for (int i = 0; i < n; i++) count[cls[i]]++;
            for (int j = 1; j < n; j++) count[j] += count[j - 1];
            for (int i = n - 1; i >= 0; i--)
            {
                int start = (order[i] - len + n) % n;
                int cl = cls[start];
                count[cl]--;
                newOrder[count[cl]] = start;
            }
            return newOrder;
        }

        private static int[] UpdateClasses(int[] newOrder, int[] cls, int len)
        {
            int n = newOrder.Length;
            int[] newCls = new int[n];
            newCls[newOrder[0]] = 0;
            for (int i = 1; i < n; i++)
            {
                int cur = newOrder[i], prev = newOrder[i - 1];
                int mid = (cur + len) % n, midPrev = (prev + len) % n;
                if (cls[cur] != cls[prev] || cls[mid] != cls[midPrev])
                    newCls[cur] = newCls[prev] + 1;
                else
                    newCls[cur] = newCls[prev];
            }
            return newCls;
        }
    }
}
