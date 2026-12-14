using Microsoft.Z3;
using System.Drawing;

namespace AdventOfCode2025
{
    internal class Day12
    {
        public enum Side { Top, Bottom, Left, Right }
        public readonly record struct Port(Side Side, long Index);

        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            Dictionary<char, string[]> recursiveTemplates = [];
            Dictionary<char, string[]> mundaneGrids = [];
            int K = 0;

            for (int i = 0; i < RawInput.Length; i++)
            {
                if (RawInput[i].StartsWith("Room \""))
                {
                    char roomId = RawInput[i][6];
                    int idx = i + 1;
                    while (idx < RawInput.Length && string.IsNullOrWhiteSpace(RawInput[idx])) idx++;
                    K = RawInput[idx].Trim().Length;

                    string[] rec = new string[K];
                    for (int r = 0; r < K; r++) rec[r] = RawInput[idx + r].Trim();
                    recursiveTemplates[roomId] = rec;

                    idx += K;
                    while (idx < RawInput.Length && string.IsNullOrWhiteSpace(RawInput[idx])) idx++;

                    string[] mundane = new string[K];
                    for (int r = 0; r < K; r++) mundane[r] = RawInput[idx + r].Trim();
                    mundaneGrids[roomId] = mundane;

                    i = idx + K - 1;
                }
            }

            // Store ONLY live ports: room -> FromPort -> List<(ToPort, Cost)>
            List<Dictionary<char, Dictionary<Port, List<(Port To, long Cost)>>>> adjByLevel = [];

            // Level 0: Mundane rooms (only store ports that actually connect to another side)
            Dictionary<char, Dictionary<Port, List<(Port To, long Cost)>>> level0 = [];
            foreach (KeyValuePair<char, string[]> kvp in mundaneGrids)
            {
                char room = kvp.Key;
                string[] grid = kvp.Value;

                Dictionary<Side, (int r, int c)> entrances = new();
                for (int j = 0; j < K; j++)
                {
                    if (grid[0][j] == '.') entrances[Side.Top] = (0, j);
                    if (grid[K - 1][j] == '.') entrances[Side.Bottom] = (K - 1, j);
                    if (grid[j][0] == '.') entrances[Side.Left] = (j, 0);
                    if (grid[j][K - 1] == '.') entrances[Side.Right] = (j, K - 1);
                }

                Dictionary<Port, List<(Port To, long Cost)>> adj = [];
                foreach (KeyValuePair<Side, (int r, int c)> start in entrances)
                {
                    Dictionary<(int r, int c), int> dist = Dijkstra(grid, start.Value);
                    List<(Port To, long Cost)> list = [];

                    foreach (KeyValuePair<Side, (int r, int c)> end in entrances)
                    {
                        if (start.Key != end.Key && dist.TryGetValue(end.Value, out int steps))
                        {
                            list.Add((new Port(end.Key, 0), steps));
                        }
                    }

                    if (list.Count > 0)
                    {
                        adj[new Port(start.Key, 0)] = list;
                    }
                }
                level0[room] = adj;
            }
            adjByLevel.Add(level0);

            // Contract ALL 9 levels bottom-up, propagating ONLY live outer ports!
            const int TotalLevels = 9;
            long subPortsPerSide = 1;

            for (int level = 1; level <= TotalLevels; level++)
            {
                var prevAdj = adjByLevel[level - 1];
                var currAdj = new Dictionary<char, Dictionary<Port, List<(Port To, long Cost)>>>();

                foreach (KeyValuePair<char, string[]> kvp in recursiveTemplates)
                {
                    currAdj[kvp.Key] = ComputeLiveMacroPorts(kvp.Value, prevAdj, K, subPortsPerSide);
                }

                adjByLevel.Add(currAdj);
                subPortsPerSide *= K;
            }

            // Read the exact answer directly from Room 'T' at level 9
            long best = long.MaxValue;
            foreach (KeyValuePair<Port, List<(Port To, long Cost)>> kvp in adjByLevel[TotalLevels]['T'])
            {
                if (kvp.Key.Side != Side.Left) continue;
                foreach ((Port toPort, long cost) in kvp.Value)
                {
                    if (toPort.Side == Side.Right && cost < best)
                    {
                        best = cost;
                    }
                }
            }

            return best == long.MaxValue ? "No path found" : best.ToString();
        }

        private Dictionary<Port, List<(Port To, long Cost)>> ComputeLiveMacroPorts(string[] template, Dictionary<char, Dictionary<Port, List<(Port To, long Cost)>>> subAdj, int K, long subPortsPerSide)
        {
            var result = new Dictionary<Port, List<(Port To, long Cost)>>();

            // Collect ONLY live outer ports from sub-rooms along the 4 outer walls of the template
            List<(int sr, int sc, Port innerPort, Port outerPort)> liveStarts = new();

            void CollectWall(Side wallSide)
            {
                for (int cellIdx = 0; cellIdx < K; cellIdx++)
                {
                    (int r, int c) = wallSide switch
                    {
                        Side.Top => (0, cellIdx),
                        Side.Bottom => (K - 1, cellIdx),
                        Side.Left => (cellIdx, 0),
                        Side.Right => (cellIdx, K - 1),
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    char subRoom = template[r][c];
                    foreach (Port p in subAdj[subRoom].Keys)
                    {
                        if (p.Side == wallSide)
                        {
                            Port outer = new(wallSide, cellIdx * subPortsPerSide + p.Index);
                            liveStarts.Add((r, c, p, outer));
                        }
                    }
                }
            }

            CollectWall(Side.Top);
            CollectWall(Side.Bottom);
            CollectWall(Side.Left);
            CollectWall(Side.Right);

            // Run Dijkstra ONLY from live outer ports
            foreach (var (sr, sc, startInner, startOuter) in liveStarts)
            {
                var dist = new Dictionary<(int r, int c, Port port), long>();
                var pq = new PriorityQueue<(int r, int c, Port port), long>();
                var bestOuter = new Dictionary<Port, long>();

                var startNode = (sr, sc, startInner);
                dist[startNode] = 0;
                pq.Enqueue(startNode, 0);

                while (pq.Count > 0)
                {
                    pq.TryDequeue(out var curr, out long d);
                    if (d > dist[curr]) continue;

                    char subRoomType = template[curr.r][curr.c];
                    if (!subAdj[subRoomType].TryGetValue(curr.port, out var edges)) continue;

                    foreach ((Port exitPort, long edgeCost) in edges)
                    {
                        long costAtExit = d + edgeCost;

                        bool isOuter =
                            (exitPort.Side == Side.Top && curr.r == 0) ||
                            (exitPort.Side == Side.Bottom && curr.r == K - 1) ||
                            (exitPort.Side == Side.Left && curr.c == 0) ||
                            (exitPort.Side == Side.Right && curr.c == K - 1);

                        if (isOuter)
                        {
                            int outerCell = (exitPort.Side == Side.Top || exitPort.Side == Side.Bottom) ? curr.c : curr.r;
                            Port endOuter = new(exitPort.Side, outerCell * subPortsPerSide + exitPort.Index);

                            if (endOuter != startOuter)
                            {
                                if (!bestOuter.TryGetValue(endOuter, out long prev) || costAtExit < prev)
                                {
                                    bestOuter[endOuter] = costAtExit;
                                }
                            }
                            continue;
                        }

                        int nr = curr.r + (exitPort.Side == Side.Top ? -1 : exitPort.Side == Side.Bottom ? 1 : 0);
                        int nc = curr.c + (exitPort.Side == Side.Left ? -1 : exitPort.Side == Side.Right ? 1 : 0);

                        Side nextSide = exitPort.Side switch
                        {
                            Side.Top => Side.Bottom,
                            Side.Bottom => Side.Top,
                            Side.Left => Side.Right,
                            Side.Right => Side.Left,
                            _ => throw new ArgumentOutOfRangeException()
                        };

                        var nextNode = (nr, nc, new Port(nextSide, exitPort.Index));
                        long nextCost = costAtExit + 1;

                        if (!dist.TryGetValue(nextNode, out long oldDist) || nextCost < oldDist)
                        {
                            dist[nextNode] = nextCost;
                            pq.Enqueue(nextNode, nextCost);
                        }
                    }
                }

                // Only store this port if it actually reaches at least one other outer wall!
                if (bestOuter.Count > 0)
                {
                    List<(Port To, long Cost)> list = new(bestOuter.Count);
                    foreach (KeyValuePair<Port, long> kvp in bestOuter)
                    {
                        list.Add((kvp.Key, kvp.Value));
                    }
                    result[startOuter] = list;
                }
            }

            return result;
        }

        private Dictionary<(int r, int c), int> Dijkstra(string[] grid, (int r, int c) start)
        {
            int n = grid.Length;
            Dictionary<(int r, int c), int> dist = new() { [start] = 0 };
            PriorityQueue<(int r, int c), int> pq = new();
            pq.Enqueue(start, 0);

            (int dr, int dc)[] dirs = { (-1, 0), (1, 0), (0, -1), (0, 1) };

            while (pq.Count > 0)
            {
                (int r, int c) curr = pq.Dequeue();
                int d = dist[curr];

                foreach ((int dr, int dc) in dirs)
                {
                    int nr = curr.r + dr;
                    int nc = curr.c + dc;

                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == '.')
                    {
                        int newDist = d + 1;
                        if (!dist.TryGetValue((nr, nc), out int oldDist) || newDist < oldDist)
                        {
                            dist[(nr, nc)] = newDist;
                            pq.Enqueue((nr, nc), newDist);
                        }
                    }
                }
            }

            return dist;
        }
    }
}