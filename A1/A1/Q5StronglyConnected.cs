using System;
using System.Collections.Generic;
using TestCommon;

namespace A1
{
    public class Q5StronglyConnected : Processor
    {
        public Q5StronglyConnected(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long[][], long>)Solve);

        public long Solve(long nodeCount, long[][] edges)
        {
            int n = (int)nodeCount;
            var adj = new List<int>[n + 1];
            var rev = new List<int>[n + 1];
            for (int i = 1; i <= n; i++)
            {
                adj[i] = new List<int>();
                rev[i] = new List<int>();
            }
            foreach (var e in edges)
            {
                adj[e[0]].Add((int)e[1]);
                rev[e[1]].Add((int)e[0]);
            }

            // Iterative Kosaraju's algorithm to avoid stack overflow on large graphs
            bool[] visited = new bool[n + 1];
            var order = new List<int>(n);
            var stack = new Stack<(int Node, int NextIdx)>();

            for (int start = 1; start <= n; start++)
            {
                if (visited[start]) continue;
                visited[start] = true;
                stack.Push((start, 0));
                while (stack.Count > 0)
                {
                    var (u, idx) = stack.Pop();
                    if (idx < rev[u].Count)
                    {
                        stack.Push((u, idx + 1));
                        int v = rev[u][idx];
                        if (!visited[v])
                        {
                            visited[v] = true;
                            stack.Push((v, 0));
                        }
                    }
                    else
                    {
                        order.Add(u);
                    }
                }
            }

            Array.Fill(visited, false);
            long sccCount = 0;
            var dfsStack = new Stack<int>();

            for (int i = order.Count - 1; i >= 0; i--)
            {
                int root = order[i];
                if (visited[root]) continue;
                sccCount++;
                visited[root] = true;
                dfsStack.Push(root);
                while (dfsStack.Count > 0)
                {
                    int u = dfsStack.Pop();
                    foreach (int v in adj[u])
                    {
                        if (!visited[v])
                        {
                            visited[v] = true;
                            dfsStack.Push(v);
                        }
                    }
                }
            }
            return sccCount;
        }
    }
}

