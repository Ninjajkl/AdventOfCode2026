using Microsoft.Z3;
using System.ComponentModel;

namespace AdventOfCode2025
{
    internal class Day10
    {
        (int dy, int dx)[] neighbors =
        [
            (-1,0),
            (1,0),
            (0,-1),
            (0,1)
        ];

        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            Dictionary<int, List<string>> regionMaps = [];
            Dictionary<int, List<(int y, int x)>> robotPosMap = [];

            int regionIndex = 0;
            foreach (string row in RawInput)
            {
                if (row.Length == 0)
                {
                    regionIndex++;
                    continue;
                }

                if (row.IndexOf('@') != -1)
                {
                    List<(int y, int x)> robotPos = [];
                    for (int i = 0; i < row.Length; i++)
                    {
                        if (row[i] == '@')
                        {
                            robotPos.Add((1, i));
                        }
                    }
                    robotPosMap.Add(regionIndex, robotPos);
                }

                regionMaps.TryAdd(regionIndex, []);
                regionMaps[regionIndex].Add(row);
            }

            long regionProduct = 1;
            
            for (int r = 0; r < regionMaps.Count; r++)
            {
                int regionSum = 0;
                List<string> region = regionMaps[r];

                foreach ((int y, int x) startPos in robotPosMap[r])
                {
                    PriorityQueue<(int y, int x), int> frontier = new();
                    frontier.Enqueue(startPos, 0);
                    HashSet<(int y, int x)> visited = [];

                    while (frontier.Count > 0)
                    {
                        frontier.TryDequeue(out (int y, int x) curPos, out int curDepth);
                        if (region[curPos.y][curPos.x] == 'S')
                        {
                            regionSum += curDepth;
                            break;
                        }
                        foreach ((int dy, int dx) in neighbors)
                        {
                            if (region[curPos.y + dy][curPos.x + dx] != '#' && !visited.Contains((curPos.y + dy, curPos.x + dx)))
                            {
                                frontier.Enqueue((curPos.y + dy, curPos.x + dx), curDepth + 1);
                                visited.Add((curPos.y + dy, curPos.x + dx));
                            }
                        }
                    }
                }

                regionProduct *= regionSum;
            }

            return regionProduct.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            Dictionary<int, List<string>> regionMaps = [];
            Dictionary<int, List<(int y, int x)>> robotPosMap = [];
            Dictionary<int, List<(int y, int x)>> shelterPosMap = [];

            int regionIndex = 0;
            foreach (string row in RawInput)
            {
                if (row.Length == 0)
                {
                    regionIndex++;
                    continue;
                }

                if (row.IndexOf('@') != -1)
                {
                    List<(int y, int x)> robotPos = [];
                    for (int i = 0; i < row.Length; i++)
                    {
                        if (row[i] == '@')
                        {
                            robotPos.Add((1, i));
                        }
                    }
                    robotPosMap.Add(regionIndex, robotPos);
                }
                else if (row.IndexOf('S') != -1)
                {
                    List<(int y, int x)> shelterPos = [];
                    for (int i = 0; i < row.Length; i++)
                    {
                        if (row[i] == '@')
                        {
                            shelterPos.Add((1, i));
                        }
                    }
                    shelterPosMap.Add(regionIndex, shelterPos);
                }

                regionMaps.TryAdd(regionIndex, []);
                regionMaps[regionIndex].Add(row);
            }

            long regionProduct = 1;

            for (int r = 0; r < regionMaps.Count; r++)
            {
                int regionSum = 0;
                List<string> region = regionMaps[r];
                List<(int y, int x)> robotPos = robotPosMap[r];
                List<(int y, int x)> shelterPos = shelterPosMap[r];

                int height = region.Count;
                int[][] distToGoal = new int[height][];
                Queue<(int y, int x)> bfsQueue = new();

                for (int y = 0; y < height; y++)
                {
                    int width = region[y].Length;
                    distToGoal[y] = new int[width];
                    Array.Fill(distToGoal[y], int.MaxValue);

                    for (int x = 0; x < width; x++)
                    {
                        if (region[y][x] == 'S')
                        {
                            distToGoal[y][x] = 0;
                            bfsQueue.Enqueue((y, x));
                        }
                    }
                }

                while (bfsQueue.Count > 0)
                {
                    (int cy, int cx) = bfsQueue.Dequeue();
                    int nextDist = distToGoal[cy][cx] + 1;

                    foreach ((int dy, int dx) in neighbors)
                    {
                        int ny = cy - dy;
                        int nx = cx - dx;

                        if (region[ny][nx] == '#' || nextDist >= distToGoal[ny][nx])
                        {
                            continue;
                        }

                        distToGoal[ny][nx] = nextDist;
                        bfsQueue.Enqueue((ny, nx));
                    }
                }

                PriorityQueue<(HashSet<(int y, int x)> positions, int depth), int> sharedFrontier = new();
                Dictionary<HashSet<(int y, int x)>, int> bestDepth = new(HashSet<(int y, int x)>.CreateSetComparer());

                HashSet<(int y, int x)> startSet = robotPos.ToHashSet();
                int startH = startSet.Select(p => distToGoal[p.y][p.x]).Max();
                if (startH < int.MaxValue)
                {
                    bestDepth[startSet] = 0;
                    sharedFrontier.Enqueue((startSet, 0), startH);
                }

                while (sharedFrontier.Count > 0)
                {
                    sharedFrontier.TryDequeue(out (HashSet<(int y, int x)> positions, int depth) state, out int _);
                    HashSet<(int y, int x)> curPositions = state.positions;
                    int curDepth = state.depth;

                    if (curDepth > bestDepth[curPositions])
                    {
                        continue;
                    }

                    if (curPositions.Select(p => distToGoal[p.y][p.x]).Max() == 0)
                    {
                        regionSum += curDepth;
                        break;
                    }

                    foreach ((int dy, int dx) in neighbors)
                    {
                        HashSet<(int y, int x)> nextSet = [];
                        int dirsBlocked = 0;

                        foreach ((int y, int x) in curPositions)
                        {
                            int ny = y + dy;
                            int nx = x + dx;

                            if (region[ny][nx] == '#')
                            {
                                dirsBlocked++;
                                nextSet.Add((y, x));
                            }
                            else
                            {
                                nextSet.Add((ny, nx));
                            }
                        }

                        if (dirsBlocked == curPositions.Count)
                        {
                            continue;
                        }

                        int h = nextSet.Select(p => distToGoal[p.y][p.x]).Max();
                        if (h == int.MaxValue)
                        {
                            continue;
                        }

                        int nextDepth = curDepth + 1;
                        if (bestDepth.TryGetValue(nextSet, out int prevDepth) && nextDepth >= prevDepth)
                        {
                            continue;
                        }

                        bestDepth[nextSet] = nextDepth;
                        sharedFrontier.Enqueue((nextSet, nextDepth), nextDepth + h);
                    }
                }
                regionProduct *= regionSum;
            }

            return regionProduct.ToString();
        }
    }
}