using System;
using System.Collections.Generic;
using TestCommon;

namespace A3
{
    public class Q4FriendSuggestion : Processor
    {
        public Q4FriendSuggestion(string testDataName) : base(testDataName) { }

        public override string Process(string inStr) =>
            TestTools.Process(inStr, (Func<long, long, long[][], long, long[][], long[]>)Solve);

        public long[] Solve(long NodeCount, long EdgeCount, long[][] edges, long QueriesCount, long[][] Queries)
        {
            int n = (int)NodeCount;
            var fwd = new List<(int To, long W)>[n + 1];
            var rev = new List<(int To, long W)>[n + 1];
            for (int i = 1; i <= n; i++)
            {
                fwd[i] = new List<(int, long)>();
                rev[i] = new List<(int, long)>();
            }
            foreach (var e in edges)
            {
                fwd[e[0]].Add(((int)e[1], e[2]));
                rev[e[1]].Add(((int)e[0], e[2]));
            }

            long[] distF = new long[n + 1];
            long[] distR = new long[n + 1];
            int[] stampF = new int[n + 1];
            int[] stampR = new int[n + 1];
            int[] procF = new int[n + 1];
            int[] procR = new int[n + 1];

            long[] answers = new long[QueriesCount];
            int gen = 0;

            for (int qi = 0; qi < QueriesCount; qi++)
            {
                int s = (int)Queries[qi][0];
                int t = (int)Queries[qi][1];
                if (s == t)
                {
                    answers[qi] = 0;
                    continue;
                }

                gen++;
                var pqF = new PriorityQueue<int, long>();
                var pqR = new PriorityQueue<int, long>();

                stampF[s] = gen; distF[s] = 0; pqF.Enqueue(s, 0);
                stampR[t] = gen; distR[t] = 0; pqR.Enqueue(t, 0);

                long best = long.MaxValue;

                while (pqF.Count > 0 && pqR.Count > 0)
                {
                    pqF.TryPeek(out _, out long topF);
                    pqR.TryPeek(out _, out long topR);
                    if (topF + topR >= best) break;

                    if (topF <= topR)
                    {
                        pqF.TryDequeue(out int u, out long d);
                        if (procF[u] == gen) continue;
                        procF[u] = gen;
                        if (stampR[u] == gen && d + distR[u] < best)
                            best = d + distR[u];

                        foreach (var (v, w) in fwd[u])
                        {
                            long nd = d + w;
                            if (stampF[v] != gen || nd < distF[v])
                            {
                                stampF[v] = gen;
                                distF[v] = nd;
                                pqF.Enqueue(v, nd);
                                if (stampR[v] == gen && nd + distR[v] < best)
                                    best = nd + distR[v];
                            }
                        }
                    }
                    else
                    {
                        pqR.TryDequeue(out int u, out long d);
                        if (procR[u] == gen) continue;
                        procR[u] = gen;
                        if (stampF[u] == gen && d + distF[u] < best)
                            best = d + distF[u];

                        foreach (var (v, w) in rev[u])
                        {
                            long nd = d + w;
                            if (stampR[v] != gen || nd < distR[v])
                            {
                                stampR[v] = gen;
                                distR[v] = nd;
                                pqR.Enqueue(v, nd);
                                if (stampF[v] == gen && nd + distF[v] < best)
                                    best = nd + distF[v];
                            }
                        }
                    }
                }

                answers[qi] = best == long.MaxValue ? -1 : best;
            }
            return answers;
        }
    }
}
