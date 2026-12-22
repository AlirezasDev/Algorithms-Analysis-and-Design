using System;
using System.Collections.Generic;
using TestCommon;

namespace A5
{
    public class Q2MultiplePatternMatching : Processor
    {
        public Q2MultiplePatternMatching(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, long, string[], long[]>)Solve);

        public long[] Solve(string text, long n, string[] patterns)
        {
            var trie = new List<Dictionary<char, int>> { new Dictionary<char, int>() };
            var isEnd = new List<bool> { false };

            foreach (string pattern in patterns)
            {
                int cur = 0;
                foreach (char ch in pattern)
                {
                    if (!trie[cur].TryGetValue(ch, out int next))
                    {
                        next = trie.Count;
                        trie[cur][ch] = next;
                        trie.Add(new Dictionary<char, int>());
                        isEnd.Add(false);
                    }
                    cur = next;
                }
                isEnd[cur] = true;
            }

            var matches = new List<long>();
            for (int start = 0; start < text.Length; start++)
            {
                int cur = 0;
                for (int j = start; j < text.Length; j++)
                {
                    if (!trie[cur].TryGetValue(text[j], out int next))
                        break;
                    cur = next;
                    if (isEnd[cur])
                    {
                        matches.Add(start);
                        break;
                    }
                }
            }
            return matches.Count == 0 ? new long[] { -1 } : matches.ToArray();
        }
    }
}
