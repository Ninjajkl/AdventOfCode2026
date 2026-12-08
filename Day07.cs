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
            Dictionary<string, List<Location>> locDict = [];
            Dictionary<string, List<string>> refLocDict = [];
            HashSet<string> triedGetValue = [];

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
                    locDict[key].Add(new Location(locDict, refLocDict, key, coords[0], coords[1], triedGetValue));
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
                    if (!refLocDict.ContainsKey(refLoc))
                    {
                        refLocDict.Add(refLoc, []);
                    }
                    locDict[key].Add(new Location(locDict, refLocDict, key, refLoc, coords[0], coords[1], triedGetValue));
                    refLocDict[refLoc].Add(key);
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
                    if (!refLocDict.ContainsKey(refLoc1))
                    {
                        refLocDict.Add(refLoc1, []);
                    }
                    if (!refLocDict.ContainsKey(refLoc2))
                    {
                        refLocDict.Add(refLoc2, []);
                    }
                    locDict[key].Add(new Location(locDict, refLocDict, key, refLoc1, refLoc2, triedGetValue));
                    refLocDict[refLoc1].Add(key);
                    refLocDict[refLoc2].Add(key);
                }
            }

            foreach (string key in locDict.Keys)
            {
                //Console.WriteLine(key + " " + locDict[key].GetCoord());
            }

            Console.WriteLine(locDict["X"][0].GetCoord2(out (int, int) xCoord));
            return xCoord.ToString();
        }
    }

    internal class Location
    {
        Dictionary<string, List<Location>> locDict;
        Dictionary<string, List<string>> refLocDict = [];
        HashSet<string> triedGetValue = [];
        private LocType type;
        private (int x, int y) coord = (int.MaxValue, int.MaxValue);
        private int offsetX;
        private int offsetY;
        private string anchorLoc1;
        private string anchorLoc2;
        private string name;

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

        enum LocType
        {
            Positional,
            Offset,
            Between,
            InverseBetween
        }
    }
}