using System;
using System.Collections.Generic;
using TestCommon;

namespace A5
{
    public class Q1ConstructTrie : Processor
    {
        public Q1ConstructTrie(string testDataName) : base(testDataName)
        {
            VerifyResultWithoutOrder = true;
        }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, string[], string[]>)Solve);

        public string[] Solve(long n, string[] patterns)
        {
            var trie = new List<Dictionary<char, int>> { new Dictionary<char, int>() };
            var edges = new List<string>();

            foreach (string pattern in patterns)
            {
                int current = 0;
                foreach (char ch in pattern)
                {
                    if (!trie[current].TryGetValue(ch, out int next))
                    {
                        next = trie.Count;
                        trie[current][ch] = next;
                        trie.Add(new Dictionary<char, int>());
                        edges.Add($"{current}->{next}:{ch}");
                    }
                    current = next;
                }
            }
            return edges.ToArray();
        }
    }
}
