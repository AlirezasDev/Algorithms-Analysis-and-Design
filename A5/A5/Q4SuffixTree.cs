using System;
using System.Collections.Generic;
using TestCommon;

namespace A5
{
    public class Q4SuffixTree : Processor
    {
        private sealed class Node
        {
            public int Start;
            public int Length;
            public Dictionary<char, Node> Children = new Dictionary<char, Node>();

            public Node(int start, int length)
            {
                Start = start;
                Length = length;
            }
        }

        public Q4SuffixTree(string testDataName) : base(testDataName)
        {
            VerifyResultWithoutOrder = true;
        }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<string, string[]>)Solve);

        public string[] Solve(string text)
        {
            int n = text.Length;
            Node root = new Node(0, 0);

            for (int i = 0; i < n; i++)
            {
                Node cur = root;
                int pos = i;
                while (pos < n)
                {
                    char first = text[pos];
                    if (!cur.Children.TryGetValue(first, out Node child))
                    {
                        cur.Children[first] = new Node(pos, n - pos);
                        break;
                    }

                    int k = 0;
                    while (k < child.Length && pos + k < n && text[child.Start + k] == text[pos + k])
                        k++;

                    if (k == child.Length)
                    {
                        cur = child;
                        pos += k;
                    }
                    else
                    {
                        Node split = new Node(child.Start, k);
                        child.Start += k;
                        child.Length -= k;
                        split.Children[text[child.Start]] = child;
                        split.Children[text[pos + k]] = new Node(pos + k, n - (pos + k));
                        cur.Children[first] = split;
                        break;
                    }
                }
            }

            var labels = new List<string>();
            var stack = new Stack<Node>();
            foreach (var child in root.Children.Values)
                stack.Push(child);

            while (stack.Count > 0)
            {
                Node node = stack.Pop();
                labels.Add(text.Substring(node.Start, node.Length));
                foreach (var child in node.Children.Values)
                    stack.Push(child);
            }
            return labels.ToArray();
        }
    }
}
