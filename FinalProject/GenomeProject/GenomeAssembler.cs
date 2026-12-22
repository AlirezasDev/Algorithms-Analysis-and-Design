using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenomeProject
{
    public static class GenomeAssembler
    {
        public static string AssembleErrorFree(string[] reads)
        {
            var unique = reads.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct().ToArray();
            int n = unique.Length;
            if (n == 0) return string.Empty;
            if (n == 1) return unique[0];

            bool[] visited = new bool[n];
            var order = new List<int>(n) { 0 };
            var overlaps = new List<int>(n);
            visited[0] = true;

            int current = 0;
            for (int step = 1; step < n; step++)
            {
                int bestNext = -1;
                int bestOv = -1;
                for (int cand = 0; cand < n; cand++)
                {
                    if (visited[cand]) continue;
                    int ov = MaxOverlap(unique[current], unique[cand], 0);
                    if (ov > bestOv)
                    {
                        bestOv = ov;
                        bestNext = cand;
                    }
                }
                visited[bestNext] = true;
                order.Add(bestNext);
                overlaps.Add(bestOv);
                current = bestNext;
            }

            int closingOverlap = MaxOverlap(unique[current], unique[0], 0);
            var sb = new StringBuilder();
            sb.Append(unique[order[0]]);
            for (int i = 1; i < n; i++)
            {
                string r = unique[order[i]];
                int ov = overlaps[i - 1];
                if (ov < r.Length)
                    sb.Append(r.AsSpan(ov));
            }
            if (closingOverlap > 0 && closingOverlap < sb.Length)
                sb.Length -= closingOverlap;

            return sb.ToString();
        }

        public static string AssembleErrorProne(string[] reads, double maxErrorRate = 0.10)
        {
            var list = reads.Where(r => !string.IsNullOrWhiteSpace(r)).ToArray();
            int n = list.Length;
            if (n == 0) return string.Empty;
            if (n == 1) return list[0];

            bool[] visited = new bool[n];
            var order = new List<int>(n) { 0 };
            var overlaps = new List<int>(n);
            visited[0] = true;

            int current = 0;
            for (int step = 1; step < n; step++)
            {
                int bestNext = -1;
                int bestOv = -1;
                for (int cand = 0; cand < n; cand++)
                {
                    if (visited[cand]) continue;
                    int ov = MaxOverlap(list[current], list[cand], maxErrorRate);
                    if (ov > bestOv)
                    {
                        bestOv = ov;
                        bestNext = cand;
                    }
                }
                if (bestNext == -1) break;
                visited[bestNext] = true;
                order.Add(bestNext);
                overlaps.Add(bestOv);
                current = bestNext;
            }

            // Build consensus circular genome from aligned read offsets
            int[] offsets = new int[order.Count];
            int totalLen = 0;
            for (int i = 1; i < order.Count; i++)
            {
                offsets[i] = offsets[i - 1] + (list[order[i - 1]].Length - overlaps[i - 1]);
            }
            int closingOv = MaxOverlap(list[order[^1]], list[order[0]], maxErrorRate);
            totalLen = offsets[^1] + list[order[^1]].Length - closingOv;
            if (totalLen <= 0) return list[0];

            var votes = new int[totalLen, 4];
            for (int i = 0; i < order.Count; i++)
            {
                string r = list[order[i]];
                for (int j = 0; j < r.Length; j++)
                {
                    int pos = (offsets[i] + j) % totalLen;
                    int b = BaseIdx(r[j]);
                    if (b >= 0) votes[pos, b]++;
                }
            }

            char[] bases = { 'A', 'C', 'G', 'T' };
            char[] consensus = new char[totalLen];
            for (int pos = 0; pos < totalLen; pos++)
            {
                int bestB = 0;
                for (int b = 1; b < 4; b++)
                    if (votes[pos, b] > votes[pos, bestB]) bestB = b;
                consensus[pos] = bases[bestB];
            }
            return new string(consensus);
        }

        private static int BaseIdx(char c) => c switch
        {
            'A' => 0,
            'C' => 1,
            'G' => 2,
            'T' => 3,
            _ => -1
        };

        private static int MaxOverlap(string a, string b, double maxErrorRate)
        {
            int maxLen = Math.Min(a.Length, b.Length);
            for (int len = maxLen; len >= 1; len--)
            {
                int allowedMismatches = (int)Math.Floor(len * maxErrorRate);
                int mismatches = 0;
                int startA = a.Length - len;
                bool ok = true;
                for (int i = 0; i < len; i++)
                {
                    if (a[startA + i] != b[i])
                    {
                        mismatches++;
                        if (mismatches > allowedMismatches)
                        {
                            ok = false;
                            break;
                        }
                    }
                }
                if (ok) return len;
            }
            return 0;
        }
    }
}
