namespace AdventOfCode2025
{
    internal class Day09
    {
        (int dy, int dx)[] neighbors =
        [
            (-1,0),
            (1,0),
            (0,-1),
            (0,1)
        ];

        Dictionary<char, (Direction d1, Direction d2)> pipeDirs = new()
        {
            ['|'] = (Direction.up, Direction.down),
            ['-'] = (Direction.left, Direction.right),
            ['F'] = (Direction.down, Direction.right),
            ['7'] = (Direction.down, Direction.left),
            ['L'] = (Direction.up, Direction.right),
            ['J'] = (Direction.up, Direction.left)
        };

        Dictionary<Direction, (int dy, int dx, Direction opposite)> moveMap = new()
        {
            [Direction.up]    = (-1, 0, Direction.down),
            [Direction.down]  = (1, 0, Direction.up),
            [Direction.left]  = (0, -1, Direction.right),
            [Direction.right] = (0, 1, Direction.left)
        };

        private static readonly (char Tile, int Mask)[] PipeTypes =
        [
            ('|', 1 | 4), // Up, Down
            ('-', 2 | 8), // Right, Left
            ('F', 4 | 2), // Down, Right
            ('7', 4 | 8), // Down, Left
            ('L', 1 | 2), // Up, Right
            ('J', 1 | 8)  // Up, Left
        ];

        private static int GetTileMask(char c) => c switch
        {
            '|' => 1 | 4,
            '-' => 2 | 8,
            'F' => 4 | 2,
            '7' => 4 | 8,
            'L' => 1 | 2,
            'J' => 1 | 8,
            _ => 0
        };


        private record struct Move(int Y, int X, int EA0, int EB0, int PA0, int PB0, int EA1, int EB1, int PA1, int PB1);


        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);
            char[][] traceMap = [.. RawInput.Select(s => s.ToCharArray())];

            FixTraceMap(traceMap);

            return CalcTraceScore(traceMap).ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);
            char[][] traceMap = [.. RawInput.Select(s => s.ToCharArray())];

            FixTraceMap(traceMap);

            if (!SolveSingleLoop(traceMap))
            {
                throw new Exception("No valid single loop found.");
            }

            PrintTraceMap(traceMap);

            return CalcTraceScore(traceMap).ToString();
        }

        public bool SolveSingleLoop(char[][] traceMap)
        {
            int rows = traceMap.Length;
            int cols = traceMap[0].Length;
            int[] otherEnd = [.. Enumerable.Range(0, rows * cols)];

            int totalPipeCells = 0;
            int remainingEmpty = 0;

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    char c = traceMap[y][x];
                    if (c == '#') continue;

                    totalPipeCells++;
                    if (c == '.')
                    {
                        remainingEmpty++;
                        continue;
                    }

                    int id = y * cols + x;
                    int mask = GetTileMask(c);

                    if ((mask & 1) != 0 && y > 0 && (GetTileMask(traceMap[y - 1][x]) & 4) != 0)
                    {
                        int endA = otherEnd[id], endB = otherEnd[(y - 1) * cols + x];
                        if (endA == (y - 1) * cols + x) return false;
                        otherEnd[endA] = endB;
                        otherEnd[endB] = endA;
                    }

                    if ((mask & 8) != 0 && x > 0 && (GetTileMask(traceMap[y][x - 1]) & 2) != 0)
                    {
                        int endA = otherEnd[id], endB = otherEnd[y * cols + (x - 1)];
                        if (endA == y * cols + (x - 1)) return false;
                        otherEnd[endA] = endB;
                        otherEnd[endB] = endA;
                    }
                }
            }

            Stack<Move> history = new();

            bool PlaceTile(int y, int x, char tile, int mask)
            {
                int id = y * cols + x;
                bool isFinalCell = remainingEmpty == 1;
                int conns = 0;
                int eA0 = -1, eB0 = -1, pA0 = -1, pB0 = -1;
                int eA1 = -1, eB1 = -1, pA1 = -1, pB1 = -1;

                (int dy, int dx, int bit)[] dirs = [(-1, 0, 1), (0, 1, 2), (1, 0, 4), (0, -1, 8)];

                foreach ((int dy, int dx, int bit) in dirs)
                {
                    if ((mask & bit) == 0) continue;

                    int ny = y + dy, nx = x + dx;
                    if (ny < 0 || ny >= rows || nx < 0 || nx >= cols || traceMap[ny][nx] == '.') continue;

                    int neighborId = ny * cols + nx;
                    int endA = otherEnd[id];
                    int endB = otherEnd[neighborId];

                    if (endA == neighborId)
                    {
                        if (!isFinalCell || conns != 1)
                        {
                            if (conns == 1) { otherEnd[eA0] = pA0; otherEnd[eB0] = pB0; }
                            return false;
                        }
                        continue;
                    }

                    if (conns == 0) { eA0 = endA; eB0 = endB; pA0 = endA; pB0 = endB; }
                    else { eA1 = endA; eB1 = endB; pA1 = endA; pB1 = endB; }

                    otherEnd[endA] = endB;
                    otherEnd[endB] = endA;
                    conns++;
                }

                traceMap[y][x] = tile;
                remainingEmpty--;
                history.Push(new Move(y, x, eA0, eB0, pA0, pB0, eA1, eB1, pA1, pB1));
                return true;
            }

            void UndoTo(int targetCount)
            {
                while (history.Count > targetCount)
                {
                    Move m = history.Pop();
                    if (m.EA1 != -1) { otherEnd[m.EA1] = m.PA1; otherEnd[m.EB1] = m.PB1; }
                    if (m.EA0 != -1) { otherEnd[m.EA0] = m.PA0; otherEnd[m.EB0] = m.PB0; }
                    traceMap[m.Y][m.X] = '.';
                    remainingEmpty++;
                }
            }

            bool Search()
            {
                int savedCount = history.Count;

                while (remainingEmpty > 0)
                {
                    bool placedAny = false;
                    int bestY = -1, bestX = -1, bestCount = 7;

                    for (int y = 0; y < rows; y++)
                    {
                        for (int x = 0; x < cols; x++)
                        {
                            if (traceMap[y][x] != '.') continue;

                            var validOptions = PipeTypes.Where(p => IsLocallyValid(traceMap, rows, cols, y, x, p.Mask)).ToList();

                            if (validOptions.Count == 0)
                            {
                                UndoTo(savedCount);
                                return false;
                            }

                            if (validOptions.Count == 1)
                            {
                                if (!PlaceTile(y, x, validOptions[0].Tile, validOptions[0].Mask))
                                {
                                    UndoTo(savedCount);
                                    return false;
                                }
                                placedAny = true;
                                if (remainingEmpty == 0) break;
                            }
                            else if (validOptions.Count < bestCount)
                            {
                                bestCount = validOptions.Count;
                                bestY = y;
                                bestX = x;
                            }
                        }
                        if (remainingEmpty == 0) break;
                    }

                    if (!placedAny && remainingEmpty > 0)
                    {
                        foreach ((char tile, int mask) in PipeTypes)
                        {
                            if (!IsLocallyValid(traceMap, rows, cols, bestY, bestX, mask)) continue;

                            int branchCount = history.Count;
                            if (PlaceTile(bestY, bestX, tile, mask))
                            {
                                if (Search()) return true;
                                UndoTo(branchCount);
                            }
                        }

                        UndoTo(savedCount);
                        return false;
                    }
                }

                for (int y = 0; y < rows; y++)
                {
                    for (int x = 0; x < cols; x++)
                    {
                        if (traceMap[y][x] != '#')
                        {
                            if (FindPath(traceMap, (y, x)).Count == totalPipeCells)
                                return true;

                            UndoTo(savedCount);
                            return false;
                        }
                    }
                }

                return false;
            }

            return Search();
        }

        private static bool IsLocallyValid(char[][] traceMap, int rows, int cols, int y, int x, int mask)
        {
            char upChar = y > 0 ? traceMap[y - 1][x] : '#';
            char downChar = y + 1 < rows ? traceMap[y + 1][x] : '#';
            char leftChar = x > 0 ? traceMap[y][x - 1] : '#';
            char rightChar = x + 1 < cols ? traceMap[y][x + 1] : '#';

            if (upChar != '.'    && ((mask & 1) != 0) != ((GetTileMask(upChar) & 4) != 0)) return false;
            if (downChar != '.'  && ((mask & 4) != 0) != ((GetTileMask(downChar) & 1) != 0)) return false;
            if (leftChar != '.'  && ((mask & 8) != 0) != ((GetTileMask(leftChar) & 2) != 0)) return false;
            if (rightChar != '.' && ((mask & 2) != 0) != ((GetTileMask(rightChar) & 8) != 0)) return false;

            return true;
        }

        public List<(int y, int x)> FindPath(char[][] traceMap, (int y, int x) startPos)
        {
            List<(int y, int x)> Walk(Direction initialDir)
            {
                List<(int y, int x)> branch = [];
                (int y, int x) currPos = startPos;
                Direction nextDir = initialDir;

                while (true)
                {
                    (int dy, int dx, Direction cameFrom) = moveMap[nextDir];
                    currPos = (currPos.y + dy, currPos.x + dx);

                    // Stop if out of bounds, hit a '.', or wrapped all the way around a closed loop
                    if (currPos.y < 0 || currPos.y >= traceMap.Length ||
                        currPos.x < 0 || currPos.x >= traceMap[currPos.y].Length ||
                        traceMap[currPos.y][currPos.x] == '.' ||
                        currPos == startPos)
                    {
                        break;
                    }

                    branch.Add(currPos);

                    (Direction d1, Direction d2) = pipeDirs[traceMap[currPos.y][currPos.x]];
                    nextDir = (d1 == cameFrom) ? d2 : d1;
                }

                return branch;
            }

            (Direction startD1, Direction startD2) = pipeDirs[traceMap[startPos.y][startPos.x]];

            // Walk backward along dir1, then reverse so it flows from the end toward startPos
            List<(int y, int x)> firstHalf = Walk(startD1);
            firstHalf.Reverse();

            // If it wasn't a closed loop that already visited startD2's path, walk forward along dir2
            List<(int y, int x)> secondHalf = (firstHalf.Count > 0 && firstHalf[0] == (startPos.y + moveMap[startD2].dy, startPos.x + moveMap[startD2].dx))
                ? []
                : Walk(startD2);

            return [.. firstHalf, startPos, .. secondHalf];
        }

        public void FixTraceMap(char[][] traceMap)
        {
            Queue<(int y, int x)> frontier = [];

            for (int i = 0; i < traceMap.Length; i++)
            {
                for (int j = 0; j < traceMap[i].Length; j++)
                {
                    if (traceMap[i][j] != '.') continue;
                    frontier.Enqueue((i, j));
                }
            }

            List<Direction> traceDir = [];
            List<Direction> brokenDir = [];
            HashSet<(int y, int x)> nextQueueSet = [];
            char adjTrace = 'h';
            while (true)
            {
                nextQueueSet.Clear();
                foreach ((int y, int x) in frontier)
                {
                    traceDir.Clear();
                    brokenDir.Clear();

                    if (traceMap[y][x] != '.') continue;

                    if (y - 1 >= 0)
                    {
                        adjTrace = traceMap[y - 1][x];
                        if (adjTrace == '|' || adjTrace == 'F' || adjTrace == '7')
                        {
                            traceDir.Add(Direction.up);
                        }
                        else if (adjTrace == '.')
                        {
                            brokenDir.Add(Direction.up);
                        }
                    }
                    if (y + 1 < traceMap.Length)
                    {
                        adjTrace = traceMap[y + 1][x];
                        if (adjTrace == '|' || adjTrace == 'L' || adjTrace == 'J')
                        {
                            traceDir.Add(Direction.down);
                        }
                        else if (adjTrace == '.')
                        {
                            brokenDir.Add(Direction.down);
                        }
                    }
                    if (x - 1 >= 0)
                    {
                        adjTrace = traceMap[y][x - 1];
                        if (adjTrace == '-' || adjTrace == 'F' || adjTrace == 'L')
                        {
                            traceDir.Add(Direction.left);
                        }
                        else if (adjTrace == '.')
                        {
                            brokenDir.Add(Direction.left);
                        }
                    }
                    if (x + 1 < traceMap[0].Length)
                    {
                        adjTrace = traceMap[y][x + 1];
                        if (adjTrace == '-' || adjTrace == '7' || adjTrace == 'J')
                        {
                            traceDir.Add(Direction.right);
                        }
                        else if (adjTrace == '.')
                        {
                            brokenDir.Add(Direction.right);
                        }
                    }

                    Direction requiredDirection1;
                    Direction requiredDirection2;
                    if (traceDir.Count == 2)
                    {
                        requiredDirection1 = traceDir[0];
                        requiredDirection2 = traceDir[1];
                    }
                    else if (traceDir.Count == 1 && brokenDir.Count == 1)
                    {
                        requiredDirection1 = traceDir[0] < brokenDir[0] ? traceDir[0] : brokenDir[0];
                        requiredDirection2 = requiredDirection1 == traceDir[0] ? brokenDir[0] : traceDir[0];
                    }
                    else if (traceDir.Count == 0 && brokenDir.Count == 2)
                    {
                        requiredDirection1 = brokenDir[0];
                        requiredDirection2 = brokenDir[1];
                    }
                    else
                    {
                        continue;
                    }

                    if (requiredDirection1 == Direction.up)
                    {
                        if (requiredDirection2 == Direction.down)
                        {
                            traceMap[y][x] = '|';
                        }
                        else if (requiredDirection2 == Direction.left)
                        {
                            traceMap[y][x] = 'J';
                        }
                        else
                        {
                            traceMap[y][x] = 'L';
                        }
                    }
                    else if (requiredDirection1 == Direction.down)
                    {
                        if (requiredDirection2 == Direction.left)
                        {
                            traceMap[y][x] = '7';
                        }
                        else
                        {
                            traceMap[y][x] = 'F';
                        }
                    }
                    else
                    {
                        traceMap[y][x] = '-';
                    }

                    foreach ((int dy, int dx) in neighbors)
                    {
                        (int adjX, int adjY) = (dx + x, dy + y);
                        if (adjX >= 0 && adjX < traceMap[0].Length && adjY >= 0 && adjY < traceMap.Length)
                        {
                            nextQueueSet.Add((adjY, adjX));
                        }
                    }
                }

                frontier = new(nextQueueSet);

                if (frontier.Count == 0) break;
            }
        }

        public static long CalcTraceScore(char[][] traceMap)
        {
            long microSeconds = 0;
            for (int i = 0; i < traceMap.Length; i++)
            {
                for (int j = 0; j < traceMap[i].Length; j++)
                {
                    int tracebase = traceMap[i][j] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };
                    microSeconds += tracebase * (1 + i + j * 1000);
                }
            }
            return microSeconds;
        }

        public static void PrintTraceMap(char[][] traceMap)
        {
            Console.WriteLine('\n');
            for (int i = 0; i < traceMap.Length; i++)
            {
                for (int j = 0; j < traceMap[i].Length; j++)
                {
                    Console.Write(traceMap[i][j]);
                }
                Console.WriteLine();
            }
        }

        public enum Direction
        {
            up,
            down,
            left,
            right
        }
    }
}