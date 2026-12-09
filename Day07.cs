namespace AdventOfCode2025
{
    internal class Day07
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);
            Dictionary<string, List<Location>> locDict = [];

            foreach (string locationInstruction in RawInput)
            {
                if (locationInstruction.Contains("is at"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    List<int> coords = locationInstruction.Split(" is at ")[1].Split(",").Select(int.Parse).ToList();
                    if (!locDict.ContainsKey(key))
                    {
                        locDict.Add(key, []);
                    }
                    locDict[key].Add(new Location(locDict, key, coords[0], coords[1]));
                }
                else if (locationInstruction.Contains("from"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    string refLoc = locationInstruction.Split(" ").Last();
                    List<int> coords = locationInstruction.Split(" ")[2].Split(",").Select(int.Parse).ToList();
                    if (!locDict.ContainsKey(key))
                    {
                        locDict.Add(key, []);
                    }
                    locDict[key].Add(new Location(locDict, key, refLoc, coords[0], coords[1]));
                }
                else
                {
                    string key = locationInstruction.Split(" ")[0];
                    string refLoc1 = locationInstruction.Split(" ")[3];
                    string refLoc2 = locationInstruction.Split(" ").Last();
                    if (!locDict.ContainsKey(key))
                    {
                        locDict.Add(key, []);
                    }
                    locDict[key].Add(new Location(locDict, key, refLoc1, refLoc2));
                }
            }

            locDict["SHOVEL"][0].GetCoord1(out (int, int) shovelCoord);
            return shovelCoord.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);
            Dictionary<string, List<Location>> unsolvedEquations = [];
            Dictionary<string, HashSet<string>> referencedLocMap = [];
            Dictionary<string, (int x, int y)> locationMap = [];
            Queue<string> solvedQueue = [];
            HashSet<string> unsolvedSet = [];

            foreach (string locationInstruction in RawInput)
            {
                if (locationInstruction.Contains("is at"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    List<int> coords = locationInstruction.Split(" is at ")[1].Split(",").Select(int.Parse).ToList();
                    locationMap.Add(key, (coords[0], coords[1]));
                    unsolvedEquations.Remove(key);
                    unsolvedSet.Remove(key);
                    solvedQueue.Enqueue(key);
                }
                else if (locationInstruction.Contains("from"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    string fromLoc = locationInstruction.Split(" ").Last();
                    List<int> offset = locationInstruction.Split(" ")[2].Split(",").Select(int.Parse).ToList();

                    referencedLocMap.TryAdd(key, []);
                    referencedLocMap[key].Add(fromLoc);
                    referencedLocMap.TryAdd(fromLoc, []);
                    referencedLocMap[fromLoc].Add(key);

                    if (!locationMap.ContainsKey(key))
                    {
                        unsolvedEquations.TryAdd(key, []);
                        unsolvedEquations[key].Add(new Location(key, fromLoc, offset[0], offset[1]));
                        unsolvedSet.Add(key);
                    }
                    if (!locationMap.ContainsKey(fromLoc))
                    {
                        unsolvedEquations.TryAdd(fromLoc, []);
                        unsolvedEquations[fromLoc].Add(new Location(fromLoc, key, -offset[0], -offset[1]));
                        unsolvedSet.Add(fromLoc);
                    }
                }
                else
                {
                    string key = locationInstruction.Split(" ")[0];
                    string refLoc1 = locationInstruction.Split(" ")[3];
                    string refLoc2 = locationInstruction.Split(" ").Last();

                    referencedLocMap.TryAdd(key, []);
                    referencedLocMap[key].Add(refLoc1);
                    referencedLocMap[key].Add(refLoc2);
                    referencedLocMap.TryAdd(refLoc1, []);
                    referencedLocMap[refLoc1].Add(key);
                    referencedLocMap[refLoc1].Add(refLoc2);
                    referencedLocMap.TryAdd(refLoc2, []);
                    referencedLocMap[refLoc2].Add(key);
                    referencedLocMap[refLoc2].Add(refLoc1);

                    if (!locationMap.ContainsKey(key))
                    {
                        unsolvedEquations.TryAdd(key, []);
                        unsolvedEquations[key].Add(new Location(key, refLoc1, refLoc2));
                        unsolvedSet.Add(key);
                    }
                    if (!locationMap.ContainsKey(refLoc1))
                    {
                        unsolvedEquations.TryAdd(refLoc1, []);
                        unsolvedEquations[refLoc1].Add(new Location(refLoc1, key, refLoc2, true));
                        unsolvedSet.Add(refLoc1);
                    }
                    if (!locationMap.ContainsKey(refLoc2))
                    {
                        unsolvedEquations.TryAdd(refLoc2, []);
                        unsolvedEquations[refLoc2].Add(new Location(refLoc2, key, refLoc1, true));
                        unsolvedSet.Add(refLoc2);
                    }
                }
            }

            while (solvedQueue.Count > 0)
            {
                string curSolvedLoc = solvedQueue.Dequeue();
                (int x, int y) solvedCoords = locationMap[curSolvedLoc];
                foreach (string referenceToSolved in referencedLocMap[curSolvedLoc])
                {
                    if (locationMap.ContainsKey(referenceToSolved)) continue;
                    bool solved = false;
                    List<string> unsolvedParts = [];
                    
                    foreach (Location equation in unsolvedEquations[referenceToSolved])
                    {
                        if (equation.type == LocType.Offset)
                        {
                            //If ready to solve, solve even if it doesn't involve this solvedLoc, though it probably does
                            if (locationMap.TryGetValue(equation.anchorLoc1, out (int x, int y) anchorCoords))
                            {
                                (int x, int y) newSolvedCoords = (anchorCoords.x + equation.offsetX, anchorCoords.y + equation.offsetY);
                                locationMap.Add(referenceToSolved, newSolvedCoords);
                                unsolvedEquations.Remove(referenceToSolved);
                                unsolvedSet.Remove(referenceToSolved);
                                solvedQueue.Enqueue(referenceToSolved);
                                solved = true;
                                break;
                            }
                            unsolvedParts.Add(equation.anchorLoc1);
                        }
                        else if (equation.type == LocType.Between)
                        {
                            //If ready to solve, solve even if it doesn't involve this solvedLoc, though it probably does
                            bool anchor1Solved = false;
                            if (locationMap.TryGetValue(equation.anchorLoc1, out (int x, int y) aACoords))
                            {
                                anchor1Solved = true;
                            }
                            else
                            {
                                unsolvedParts.Add(equation.anchorLoc1);
                            }

                            if (locationMap.TryGetValue(equation.anchorLoc2, out (int x, int y) aBCoords))
                            {
                                if (anchor1Solved)
                                {
                                    (int x, int y) newSolvedCoords = ((aACoords.x + aBCoords.x) / 2, (aACoords.y + aBCoords.y) / 2);
                                    locationMap.Add(referenceToSolved, newSolvedCoords);
                                    unsolvedEquations.Remove(referenceToSolved);
                                    unsolvedSet.Remove(referenceToSolved);
                                    solvedQueue.Enqueue(referenceToSolved);
                                    solved = true;
                                    break;
                                }
                            }
                            else
                            {
                                unsolvedParts.Add(equation.anchorLoc2);
                            }
                        }
                        else if (equation.type == LocType.InverseBetween)
                        {
                            //If ready to solve, solve even if it doesn't involve this solvedLoc, though it probably does
                            bool anchor1Solved = false;
                            if (locationMap.TryGetValue(equation.anchorLoc1, out (int x, int y) aCCoords))
                            {
                                anchor1Solved = true;
                            }
                            else
                            {
                                unsolvedParts.Add(equation.anchorLoc1);
                            }

                            if (locationMap.TryGetValue(equation.anchorLoc2, out (int x, int y) aBCoords))
                            {
                                if (anchor1Solved)
                                {
                                    (int x, int y) newSolvedCoords = (2 * aCCoords.x - aBCoords.x, 2 * aCCoords.y - aBCoords.y);
                                    locationMap.Add(referenceToSolved, newSolvedCoords);
                                    unsolvedEquations.Remove(referenceToSolved);
                                    unsolvedSet.Remove(referenceToSolved);
                                    solvedQueue.Enqueue(referenceToSolved);
                                    solved = true;
                                    break;
                                }
                            }
                            else
                            {
                                unsolvedParts.Add(equation.anchorLoc2);
                            }
                        }
                    }

                    if (solved) continue;
                    if (unsolvedEquations[referenceToSolved].Count > 1 && unsolvedParts.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => new { Item = g.Key, Count = g.Count()}).ToList().Count() >= 1)
                    {
                        Console.WriteLine("Here are your unsolved equations:");
                        foreach (string equation in FormatEquations(referenceToSolved, unsolvedEquations, locationMap).Distinct())
                        {
                            Console.WriteLine($"\t{equation}");
                        }
                        Console.WriteLine();
                        Console.Write("Can you solve this? (y/n): ");
                        string? response = Console.ReadLine()?.Trim().ToLower();
                        if (response == "y")
                        {
                            Console.Write($"Enter coordinates for {referenceToSolved} 'x,y': ");
                            string[] input = Console.ReadLine().Split(',');
                            (int x, int y) userSolvedCoords = (int.Parse(input[0]), int.Parse(input[1]));
                            locationMap.Add(referenceToSolved, userSolvedCoords);
                            unsolvedEquations.Remove(referenceToSolved);
                            unsolvedSet.Remove(referenceToSolved);
                            solvedQueue.Enqueue(referenceToSolved);
                        }
                        else
                        {
                            List<string> subLocations = unsolvedEquations[referenceToSolved].SelectMany(e => e.type == LocType.Offset ? [e.anchorLoc1] : new[] { e.anchorLoc1, e.anchorLoc2 }).Where(loc => !locationMap.ContainsKey(loc)).Distinct().ToList();

                            foreach (string subLocation in subLocations)
                            {
                                Console.Write($"Can you solve {subLocation}? (y/n): ");

                                response = Console.ReadLine()?.Trim().ToLower();

                                if (response != "y")
                                {
                                    continue;
                                }

                                Console.Write($"Enter coordinates for {subLocation} (x,y): ");
                                string[] input = Console.ReadLine()!.Split(',');

                                if (input.Length != 2 ||
                                    !int.TryParse(input[0].Trim(), out int x) ||
                                    !int.TryParse(input[1].Trim(), out int y))
                                {
                                    Console.WriteLine("Invalid coordinates. Your services are no longer required.");
                                    continue;
                                }

                                locationMap.Add(subLocation, (x, y));
                                unsolvedEquations.Remove(subLocation);
                                unsolvedSet.Remove(subLocation);
                                solvedQueue.Enqueue(subLocation);
                            }
                        }
                    }
                }
            }
            //Console.WriteLine(locDict["X"][0].GetCoord2(out (int, int) xCoord));
            //return xCoord.ToString();
            return locationMap["x"].ToString();
        }

        private List<string> FormatEquations(string referenceToSolved, Dictionary<string, List<Location>> unsolvedEquations, Dictionary<string, (int x, int y)> locationMap)
        {
            List<string> formattedEquations = new();

            foreach (Location equation in unsolvedEquations[referenceToSolved])
            {
                string a1 = locationMap.TryGetValue(equation.anchorLoc1, out var anchor1)
                    ? anchor1.ToString()
                    : equation.anchorLoc1;

                string a2 = locationMap.TryGetValue(equation.anchorLoc2, out var anchor2)
                    ? anchor2.ToString()
                    : equation.anchorLoc2;

                string formattedEquation = equation.type switch
                {
                    LocType.Offset =>
                        $"{equation.name} = {a1} + ({equation.offsetX},{equation.offsetY})",

                    LocType.Between =>
                        $"{equation.name} = ({a1} + {a2}) / 2",

                    LocType.InverseBetween =>
                        $"{equation.name} = 2 * {a1} - {a2}",

                    _ => "Unknown equation"
                };

                if (!formattedEquations.Contains(formattedEquation))
                {
                    formattedEquations.Add(formattedEquation);
                }
            }

            return formattedEquations;
        }
    }

    internal class Location
    {
        Dictionary<string, List<Location>> locDict;
        Dictionary<string, List<string>> refLocDict = [];
        HashSet<string> triedGetValue = [];
        public LocType type;
        private (int x, int y) coord = (int.MaxValue, int.MaxValue);
        public int offsetX;
        public int offsetY;
        public string anchorLoc1;
        public string anchorLoc2;
        public string name;

        public Location(Dictionary<string, List<Location>> lDict, string name, int x, int y)
        {
            this.name = name;
            locDict = lDict;
            type = LocType.Positional;
            coord = (x, y);
        }

        public Location(Dictionary<string, List<Location>> lDict, string name, string anchorLoc, int oX, int oY)
        {
            this.name = name;
            locDict = lDict;
            type = LocType.Offset;
            anchorLoc1 = anchorLoc;
            offsetX = oX;
            offsetY = oY;
        }

        public Location(Dictionary<string, List<Location>> lDict, string name, string anchorLocA, string anchorLocB)
        {
            this.name = name;
            locDict = lDict;
            type = LocType.Between;
            anchorLoc1 = anchorLocA;
            anchorLoc2 = anchorLocB;
        }

        public Location(Dictionary<string, List<Location>> lDict, Dictionary<string, List<string>> refLocDict, string name, int x, int y, HashSet<string> triedGetValue)
        {
            this.name = name;
            this.refLocDict = refLocDict;
            this.triedGetValue = triedGetValue;
            locDict = lDict;
            type = LocType.Positional;
            coord = (x, y);
        }

        public Location(Dictionary<string, List<Location>> lDict, Dictionary<string, List<string>> refLocDict, string name, string anchorLoc, int oX, int oY, HashSet<string> triedGetValue)
        {
            this.name = name;
            this.refLocDict = refLocDict;
            this.triedGetValue = triedGetValue;
            locDict = lDict;
            type = LocType.Offset;
            anchorLoc1 = anchorLoc;
            offsetX = oX;
            offsetY = oY;
        }

        public Location(Dictionary<string, List<Location>> lDict, Dictionary<string, List<string>> refLocDict, string name, string anchorLocA, string anchorLocB, HashSet<string> triedGetValue, bool inverseBetween = false)
        {
            this.name = name;
            this.refLocDict = refLocDict;
            this.triedGetValue = triedGetValue;
            locDict = lDict;
            type = inverseBetween ? LocType.InverseBetween : LocType.Between;
            anchorLoc1 = anchorLocA;
            anchorLoc2 = anchorLocB;
        }

        public Location(string name, string anchorLoc, int oX, int oY)
        {
            this.name = name;
            anchorLoc1 = anchorLoc;
            offsetX = oX;
            offsetY = oY;
            type = LocType.Offset;
        }

        public Location(string name, string anchorLocA, string anchorLocB, bool inverseBetween = false)
        {
            this.name = name;
            anchorLoc1 = anchorLocA;
            anchorLoc2 = anchorLocB;
            type = inverseBetween ? LocType.InverseBetween : LocType.Between;
        }

        public bool GetCoord1(out (int x, int y) rCoord)
        {
            rCoord = (int.MaxValue, int.MaxValue);
            try
            {
                if (coord.x != int.MaxValue)
                {
                    rCoord = coord;
                    return true;
                }
                switch (type)
                {
                    case LocType.Offset:
                        (int x, int y) locCoord;
                        if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLoc))
                        {
                            return false;
                        }
                        foreach (Location l in refLoc)
                        {
                            if (l.GetCoord1(out locCoord))
                            {
                                coord = (locCoord.x + offsetX, locCoord.y + offsetY);
                                rCoord = coord;
                                return true;
                            }
                        }
                        return false;
                    case LocType.Between:
                        (int x, int y) lCA;
                        (int x, int y) lCB;
                        if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLocA))
                        {
                            return false;
                        }
                        foreach (Location lA in refLocA)
                        {
                            if (lA.GetCoord1(out lCA))
                            {
                                if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLocB))
                                {
                                    return false;
                                }
                                foreach (Location lB in refLocB)
                                {
                                    if (lB.GetCoord1(out lCB))
                                    {
                                        coord = ((lCA.x+lCB.x)/2, (lCA.y+lCB.y)/2);
                                        rCoord = coord;
                                        return true;
                                    }
                                }
                                return false;
                            }
                        }
                        return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public bool GetCoord2(out (int x, int y) rCoord)
        {
            rCoord = (int.MaxValue, int.MaxValue);
            if (triedGetValue.Contains(name)) return false;
            triedGetValue.Add(name);
            try
            {
                if (coord.x != int.MaxValue)
                {
                    rCoord = coord;
                    return true;
                }
                switch (type)
                {
                    case LocType.Offset:
                        (int x, int y) locCoord;
                        if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLoc))
                        {
                            GenerateReverseLoc(locDict, refLocDict, triedGetValue, anchorLoc1);
                            if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLoc2)) return false;
                            refLoc = refLoc2;
                        }
                        foreach (Location l in refLoc)
                        {
                            if (l.GetCoord2(out locCoord))
                            {
                                coord = (locCoord.x + offsetX, locCoord.y + offsetY);
                                rCoord = coord;
                                return true;
                            }
                        }
                        return false;
                    case LocType.Between:
                        (int x, int y) lCA;
                        (int x, int y) lCB;
                        if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLocA))
                        {
                            GenerateReverseLoc(locDict, refLocDict, triedGetValue, anchorLoc1);
                            if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLoc2)) return false;
                            refLocA = refLoc2;
                        }
                        foreach (Location lA in refLocA)
                        {
                            if (lA.GetCoord2(out lCA))
                            {
                                if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLocB))
                                {
                                    GenerateReverseLoc(locDict, refLocDict, triedGetValue, anchorLoc2);
                                    if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLoc2)) return false;
                                    refLocB = refLoc2;
                                }
                                foreach (Location lB in refLocB)
                                {
                                    if (lB.GetCoord2(out lCB))
                                    {
                                        coord = ((lCA.x+lCB.x)/2, (lCA.y+lCB.y)/2);
                                        rCoord = coord;
                                        return true;
                                    }
                                }
                                return false;
                            }
                        }
                        return false;
                    case LocType.InverseBetween:
                        (int x, int y) lCC;
                        (int x, int y) lCB2;
                        if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLocC))
                        {
                            GenerateReverseLoc(locDict, refLocDict, triedGetValue, anchorLoc1);
                            if (!locDict.TryGetValue(anchorLoc1, out List<Location>? refLoc22)) return false;
                            refLocC = refLoc22;
                        }
                        foreach (Location lA in refLocC)
                        {
                            if (lA.GetCoord2(out lCC))
                            {
                                if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLocB))
                                {
                                    GenerateReverseLoc(locDict, refLocDict, triedGetValue, anchorLoc2);
                                    if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLoc2)) return false;
                                    refLocB = refLoc2;
                                }
                                foreach (Location lB in refLocB)
                                {
                                    if (lB.GetCoord2(out lCB2))
                                    {
                                        coord = (2 * lCC.x - lCB2.x, 2 * lCC.y - lCB2.y);
                                        rCoord = coord;
                                        return true;
                                    }
                                }
                                return false;
                            }
                        }
                        return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public static void GenerateReverseLoc(Dictionary<string, List<Location>> lDict, Dictionary<string, List<string>> refLocDict, HashSet<string> triedGetValue, string name)
        {
            lDict.Add(name, []);
            foreach (string reference in refLocDict[name])
            {
                if (!lDict.TryGetValue(reference, out List<Location>? refLoc))
                {
                    GenerateReverseLoc(lDict, refLocDict, triedGetValue, reference);
                    if (!lDict.TryGetValue(reference, out List<Location>? refLoc2)) continue;
                    refLoc = refLoc2;
                }
                foreach (Location l in refLoc)
                {
                    switch (l.type)
                    {
                        case LocType.Positional:
                            //obv doesn't invoke this, skip
                            break;
                        case LocType.Offset:
                            //If it doesn't reference this, skip
                            if (!l.anchorLoc1.Equals(name)) continue;
                            //reverse numbers, but largely do same thing
                            Location newL = new Location(lDict, refLocDict, name, reference, -l.offsetX, -l.offsetY, triedGetValue);
                            lDict[name].Add(newL);
                            if (!refLocDict.ContainsKey(reference))
                            {
                                refLocDict.Add(reference, []);
                            }
                            refLocDict[reference].Add(name);
                            break;
                        case LocType.Between:
                            //If it doesn't reference this, skip
                            if (!l.anchorLoc1.Equals(name) && !l.anchorLoc2.Equals(name)) continue;
                            if (l.anchorLoc1.Equals(name))
                            {
                                Location newL2 = new Location(lDict, refLocDict, name, reference, l.anchorLoc2, triedGetValue, true);
                                lDict[name].Add(newL2);
                                if (!refLocDict.ContainsKey(reference))
                                {
                                    refLocDict.Add(reference, []);
                                }
                                if (!refLocDict.ContainsKey(l.anchorLoc2))
                                {
                                    refLocDict.Add(l.anchorLoc2, []);
                                }
                                refLocDict[reference].Add(name);
                                refLocDict[l.anchorLoc2].Add(name);
                            }
                            else if (l.anchorLoc2.Equals(name))
                            {
                                Location newL2 = new Location(lDict, refLocDict, name, reference, l.anchorLoc1, triedGetValue, true);
                                lDict[name].Add(newL2);
                                if (!refLocDict.ContainsKey(reference))
                                {
                                    refLocDict.Add(reference, []);
                                }
                                if (!refLocDict.ContainsKey(l.anchorLoc1))
                                {
                                    refLocDict.Add(l.anchorLoc1, []);
                                }
                                refLocDict[reference].Add(name);
                                refLocDict[l.anchorLoc1].Add(name);
                            }
                            break;
                        case LocType.InverseBetween:
                            Console.WriteLine("please tell me i dont need this");
                            break;
                    }
                }
            }
        }
    }

    public enum LocType
    {
        Positional,
        Offset,
        Between,
        InverseBetween
    }
}