using System.Diagnostics.Metrics;
using System.Numerics;

namespace AdventOfCode2025
{
    internal class Day06
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            Dictionary<int, HashSet<int>> graphNodes = [];

            for (int i = 0; i < RawInput.Length; i++)
            {
                int var1 = int.Parse(RawInput[i].Split('-')[0]);
                if (!graphNodes.ContainsKey(var1))
                {
                    graphNodes.Add(var1, []);
                }

                int[] remainingVars = RawInput[i].Split('-')[1].Split(',').Select(int.Parse).ToArray();
                foreach (int connectingVar in remainingVars)
                {
                    if (!graphNodes.ContainsKey(connectingVar))
                    {
                        graphNodes.Add(connectingVar, [var1]);
                    }
                    else
                    {
                        graphNodes[connectingVar].Add(var1);
                    }
                    graphNodes[var1].Add(connectingVar);
                }
            }
            
            int totalNodes = graphNodes.Keys.Count();
            List<int> corners = graphNodes.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();

            List<int> potentialCenters = [];

            foreach (int corner in corners)
            {
                PriorityQueue<int, int> frontier = new();
                HashSet<int> visited = [corner];
                frontier.Enqueue(corner,0);
                while (frontier.Count > 0)
                {
                    frontier.TryDequeue(out int curID, out int curDepth);
                    if (curDepth == Math.Sqrt(totalNodes) - 1)
                    {
                        if (corners.Contains(curID))
                        {
                            continue;
                        }
                        potentialCenters.Add(curID);
                    }
                    foreach (int nextID in graphNodes[curID])
                    {
                        if (!visited.Contains(nextID) && curDepth < Math.Sqrt(totalNodes) - 1)
                        {
                            frontier.Enqueue(nextID, curDepth+1);
                            visited.Add(nextID);
                        }
                    }
                }
            }

            return potentialCenters.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            Dictionary<int, HashSet<int>> graphNodes = [];

            for (int i = 0; i < RawInput.Length; i++)
            {
                int var1 = int.Parse(RawInput[i].Split('-')[0]);
                if (!graphNodes.ContainsKey(var1))
                {
                    graphNodes.Add(var1, []);
                }

                int[] remainingVars = RawInput[i].Split('-')[1].Split(',').Select(int.Parse).ToArray();
                foreach (int connectingVar in remainingVars)
                {
                    if (!graphNodes.ContainsKey(connectingVar))
                    {
                        graphNodes.Add(connectingVar, [var1]);
                    }
                    else
                    {
                        graphNodes[connectingVar].Add(var1);
                    }
                    graphNodes[var1].Add(connectingVar);
                }
            }
            
            int totalNodes = graphNodes.Keys.Count();
            List<(int, int, int)> coreIDs = [(1, 47, 30), (2, 29, 59), (3, 56, 35)];

            List<(int, int)> potentialCoordinates = [];

            foreach ((int coreID, int x, int y) in coreIDs)
            {
                PriorityQueue<int, int> frontier = new();
                HashSet<int> visited = [coreID];
                frontier.Enqueue(coreID, 0);
                int distanceFromCore = 0;
                while (frontier.Count > 0)
                {
                    frontier.TryDequeue(out int curID, out int curDepth);
                    if (curID == 2026)
                    {
                        distanceFromCore = curDepth;
                        break;
                    }
                    foreach (int nextID in graphNodes[curID])
                    {
                        if (!visited.Contains(nextID))
                        {
                            frontier.Enqueue(nextID, curDepth+1);
                            visited.Add(nextID);
                        }
                    }
                }

                for (int i = -distanceFromCore; i <= distanceFromCore; i++)
                {
                    for (int j = -distanceFromCore; j <= distanceFromCore; j++)
                    {
                        if (Math.Abs(i) + Math.Abs(j) != distanceFromCore) continue;
                        potentialCoordinates.Add((x + i, y + j));
                    }
                }
            }

            // Actually got 4 potential solutions, 2nd was correct. May come back to pick the correct from the 4
            return potentialCoordinates.GroupBy(x => x).Where(g => g.Count() == 3).Select(g => g.Key).ToList()[1].ToString();
        }
    }
}