using System;
using System.Collections.Generic;
using System.Linq;
using TestCommon;

namespace A1
{
    public class Q4OrderOfCourse : Processor
    {
        public Q4OrderOfCourse(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long[]>)Solve);

        public long[] Solve(long nodeCount, long[][] edges)
        {
            int n = (int)nodeCount;
            var adj = new List<int>[n + 1];
            int[] inDegree = new int[n + 1];
            for (int i = 1; i <= n; i++) adj[i] = new List<int>();
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                inDegree[e[1]]++;
            }

            var queue = new Queue<int>();
            for (int i = 1; i <= n; i++)
                if (inDegree[i] == 0) queue.Enqueue(i);

            var order = new List<long>(n);
            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                order.Add(u);
                foreach (int v in adj[u])
                {
                    inDegree[v]--;
                    if (inDegree[v] == 0) queue.Enqueue(v);
                }
            }
            return order.ToArray();
        }

        public override Action<string, string> Verifier { get; set; } = TopSortVerifier;

        public static void TopSortVerifier(string inFileName, string strResult)
        {
            long[] topOrder = strResult.Split(TestTools.IgnoreChars, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => long.Parse(x)).ToArray();

            long count;
            long[][] edges;
            TestTools.ParseGraph(System.IO.File.ReadAllText(inFileName), out count, out edges);

            if (topOrder.Length != count)
                throw new Exception($"Invalid topological sort length: {topOrder.Length} != {count}");

            long[] pos = new long[count + 1];
            for (int i = 0; i < count; i++)
                pos[topOrder[i]] = i + 1;

            foreach (var edge in edges)
            {
                if (pos[edge[0]] >= pos[edge[1]])
                    throw new Exception($"Invalid order for edge {edge[0]} -> {edge[1]}");
            }
        }
    }
}

