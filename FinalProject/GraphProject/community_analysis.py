"""
Twitter IUST Community Discovery and Connected Circle Analysis (AD Final Project).

Implements:
1. Depth-limited DFS/BFS (hop distance <= n) over follower graphs.
2. Seed-based community discovery (S1 -> S2 ranking by in-community connections
   and celebrity filtering using follower-ratio / reciprocal-follow heuristics).
3. Strongly Connected Component (Kosaraju) detection over mention/interaction graphs.
"""

from collections import Counter, defaultdict, deque
import json
import os


def depth_limited_dfs(graph, start, max_depth):
    """Return all nodes reachable from `start` within at most `max_depth` edges."""
    visited = {start: 0}
    stack = [(start, 0)]
    while stack:
        node, depth = stack.pop()
        if depth >= max_depth:
            continue
        for neighbor in graph.get(node, ()):
            next_depth = depth + 1
            if neighbor not in visited or next_depth < visited[neighbor]:
                visited[neighbor] = next_depth
                stack.append((neighbor, next_depth))
    return visited


def discover_community(seed_followers, follower_map, min_seed_links=3, max_global_followers=5000):
    """
    Rank candidate accounts S2 (followers of S1) by how many S1 accounts follow them,
    filtering out global celebrity accounts using a follower-count threshold.
    """
    s1 = set(seed_followers)
    link_counts = Counter()
    for user in s1:
        for followed in follower_map.get(user, ()):
            if followed not in s1:
                link_counts[followed] += 1

    candidates = []
    for account, count in link_counts.most_common():
        if count < min_seed_links:
            continue
        total_followers = len(follower_map.get(account, ()))
        if total_followers <= max_global_followers:
            candidates.append((account, count))
    return candidates


def kosaraju_scc(nodes, edges):
    """Compute Strongly Connected Components of a directed interaction graph."""
    adj = defaultdict(list)
    rev = defaultdict(list)
    node_set = set(nodes)
    for u, v in edges:
        node_set.add(u)
        node_set.add(v)
        adj[u].append(v)
        rev[v].append(u)

    visited = set()
    order = []

    for start in node_set:
        if start in visited:
            continue
        visited.add(start)
        stack = [(start, 0)]
        while stack:
            u, idx = stack.pop()
            if idx < len(adj[u]):
                stack.append((u, idx + 1))
                v = adj[u][idx]
                if v not in visited:
                    visited.add(v)
                    stack.append((v, 0))
            else:
                order.append(u)

    visited.clear()
    components = []
    for root in reversed(order):
        if root in visited:
            continue
        comp = []
        visited.add(root)
        q = deque([root])
        while q:
            u = q.popleft()
            comp.append(u)
            for v in rev[u]:
                if v not in visited:
                    visited.add(v)
                    q.append(v)
        components.append(comp)

    components.sort(key=len, reverse=True)
    return components


def load_twitter_followers(data_dir):
    """Load follower lists from JSON/text files exported by the starter collector."""
    follower_map = {}
    if not os.path.isdir(data_dir):
        return follower_map
    for fname in os.listdir(data_dir):
        path = os.path.join(data_dir, fname)
        if fname.endswith(".json"):
            with open(path, "r", encoding="utf-8") as f:
                data = json.load(f)
            if isinstance(data, dict):
                follower_map.update(data)
    return follower_map


if __name__ == "__main__":
    sample_graph = {
        "DevCampIUST": ["ali", "sara", "reza", "mina"],
        "ali": ["sara", "reza", "omid", "celebrity"],
        "sara": ["ali", "omid", "celebrity"],
        "reza": ["ali", "omid", "mina"],
        "mina": ["reza", "sara"],
        "omid": ["ali", "sara"],
    }
    print("Depth <= 2 from DevCampIUST:", depth_limited_dfs(sample_graph, "DevCampIUST", 2))
    print("Community candidates:", discover_community(sample_graph["DevCampIUST"], sample_graph, min_seed_links=2))
    edges = [(u, v) for u, nbrs in sample_graph.items() for v in nbrs]
    print("SCCs:", kosaraju_scc(sample_graph.keys(), edges))
