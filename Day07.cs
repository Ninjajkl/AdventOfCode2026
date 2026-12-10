using Microsoft.Z3;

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

            locDict["SHOVEL"][0].GetCoord(out (int, int) shovelCoord);
            return shovelCoord.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            HashSet<string> uniqueVars = [];
            List<Equation> equationsX = [];
            List<Equation> equationsY = [];

            foreach (string locationInstruction in RawInput)
            {
                if (locationInstruction.Contains("is at"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    List<int> coords = locationInstruction.Split(" is at ")[1].Split(",").Select(int.Parse).ToList();

                    uniqueVars.Add(key);

                    Equation eqX = new();
                    eqX.Terms.Add(key, 1);
                    eqX.Constant = coords[0];
                    equationsX.Add(eqX);

                    Equation eqY = new();
                    eqY.Terms.Add(key, 1);
                    eqY.Constant = coords[1];
                    equationsY.Add(eqY);

                }
                else if (locationInstruction.Contains("from"))
                {
                    string key = locationInstruction.Split(" ")[0];
                    string fromLoc = locationInstruction.Split(" ").Last();
                    List<int> offset = locationInstruction.Split(" ")[2].Split(",").Select(int.Parse).ToList();

                    uniqueVars.Add(key);
                    uniqueVars.Add(fromLoc);

                    Equation eqX = new();
                    eqX.Terms.Add(key, 1);
                    eqX.Terms.Add(fromLoc, -1);
                    eqX.Constant = offset[0];
                    equationsX.Add(eqX);

                    Equation eqY = new();
                    eqY.Terms.Add(key, 1);
                    eqY.Terms.Add(fromLoc, -1);
                    eqY.Constant = offset[1];
                    equationsY.Add(eqY);
                }
                else
                {
                    string key = locationInstruction.Split(" ")[0];
                    string refLoc1 = locationInstruction.Split(" ")[3];
                    string refLoc2 = locationInstruction.Split(" ").Last();

                    uniqueVars.Add(key);
                    uniqueVars.Add(refLoc1);
                    uniqueVars.Add(refLoc2);

                    Equation eqX = new();
                    eqX.Terms.Add(key, 2);
                    eqX.Terms.Add(refLoc1, -1);
                    eqX.Terms.Add(refLoc2, -1);
                    eqX.Constant = 0;
                    equationsX.Add(eqX);

                    Equation eqY = new();
                    eqY.Terms.Add(key, 2);
                    eqY.Terms.Add(refLoc1, -1);
                    eqY.Terms.Add(refLoc2, -1);
                    eqY.Constant = 0;
                    equationsY.Add(eqY);
                }
            }

            int x = SolveForTarget(uniqueVars, equationsX, "X");
            int y = SolveForTarget(uniqueVars, equationsY, "X");

            return $"{x},{y}";
        }

        public int SolveForTarget(IEnumerable<string> variableNames, List<Equation> equations, string targetVar = "X")
        {
            using Context ctx = new();
            Solver solver = ctx.MkSolver();

            Dictionary<string, RealExpr> z3Vars = [];
            foreach (string name in variableNames)
            {
                z3Vars[name] = ctx.MkRealConst(name);
            }

            foreach (Equation eq in equations)
            {
                List<ArithExpr> termExprs = [];
                foreach ((string varName, int coeff) in eq.Terms)
                {
                    termExprs.Add(ctx.MkMul(ctx.MkReal(coeff), z3Vars[varName]));
                }

                ArithExpr lhs = termExprs.Count == 1 ? termExprs[0] : ctx.MkAdd(termExprs);
                solver.Add(ctx.MkEq(lhs, ctx.MkReal(eq.Constant)));
            }

            if (solver.Check() != Status.SATISFIABLE)
            {
                throw new InvalidOperationException("No valid solution exists for this axis.");
            }

            Model model = solver.Model;
            RealExpr targetExpr = z3Vars[targetVar];
            Expr valExpr = model.Evaluate(targetExpr, true);

            if (!int.TryParse(valExpr.ToString(), out int targetVal))
            {
                throw new InvalidOperationException($"Target {targetVar} is not an integer: {valExpr}");
            }

            // Single uniqueness check for targetVar only
            solver.Push();
            solver.Add(ctx.MkNot(ctx.MkEq(targetExpr, valExpr)));
            bool isUnique = solver.Check() == Status.UNSATISFIABLE;
            solver.Pop();

            if (!isUnique)
            {
                throw new InvalidOperationException($"Target {targetVar} does not have a unique solution.");
            }

            return targetVal;
        }

    }

    internal class Location
    {
        Dictionary<string, List<Location>> locDict;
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

        public bool GetCoord(out (int x, int y) rCoord)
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
                            if (l.GetCoord(out locCoord))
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
                            if (lA.GetCoord(out lCA))
                            {
                                if (!locDict.TryGetValue(anchorLoc2, out List<Location>? refLocB))
                                {
                                    return false;
                                }
                                foreach (Location lB in refLocB)
                                {
                                    if (lB.GetCoord(out lCB))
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

    }

    internal class Equation
    {
        public Dictionary<string, int> Terms { get; set; } = new();
        public int Constant { get; set; }
    }

    public enum LocType
    {
        Positional,
        Offset,
        Between,
        InverseBetween
    }
}