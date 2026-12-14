namespace AdventOfCode2025
{
    internal class Day11
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);
            long acc = 2026;

            foreach (string instruction in RawInput)
            {
                string[] seperatedInstruction = instruction.Split(' ');

                if (seperatedInstruction.Length == 9)
                {
                    if (seperatedInstruction[7].Equals(">") && acc <= long.Parse(seperatedInstruction[8])) continue;
                    else if (seperatedInstruction[7].Equals("<") && acc >= long.Parse(seperatedInstruction[8])) continue;
                }
                acc = seperatedInstruction[2].Equals("acc") ? acc + long.Parse(seperatedInstruction[4]) : long.Parse(seperatedInstruction[2]) - acc;
            }

            return acc.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            List<(long Min, long Max)> nextPossibleRanges = [(2026, 2026)];
            foreach (string instruction in RawInput.Reverse())
            {
                List<(long Min, long Max)> curRanges = [.. nextPossibleRanges];
                nextPossibleRanges.Clear();
                string[] seperatedInstruction = instruction.Split(' ');

                bool condition = false;
                bool greaterThan = false;
                long conditionLong = 0;

                if (seperatedInstruction.Length == 9)
                {
                    condition = true;
                    greaterThan = seperatedInstruction[7].Equals(">") ? true : false;
                    conditionLong = long.Parse(seperatedInstruction[8]);
                }

                long addend = 0;
                bool accFirst = false;
                if (seperatedInstruction[2].Equals("acc"))
                {
                    accFirst = true;
                    addend = long.Parse(seperatedInstruction[4]);
                }
                else
                {
                    addend = long.Parse(seperatedInstruction[2]);
                }

                foreach (var (min, max) in curRanges)
                {
                    (long Min, long Max) nextRange = accFirst ? (min - addend, max - addend) : (addend - max, addend - min);

                    if (condition)
                    {
                        (long, long) falseBound = greaterThan ? (long.MinValue, conditionLong) : (conditionLong, long.MaxValue);
                        if (TryIntersect((min, max), falseBound, out (long Min, long Max) validFalse)) nextPossibleRanges.Add(validFalse);

                        (long, long) trueBound = greaterThan ? (conditionLong + 1, long.MaxValue) : (long.MinValue, conditionLong - 1);
                        if (TryIntersect(nextRange, trueBound, out (long Min, long Max) validTrue)) nextPossibleRanges.Add(validTrue);
                    }
                    else
                    {
                        nextPossibleRanges.Add(nextRange);
                    }
                }

                nextPossibleRanges = MergeRanges(nextPossibleRanges);
            }

            long totalCount = 0;
            foreach (var (min, max) in nextPossibleRanges)
            {
                totalCount += max - min + 1;
            }

            return totalCount.ToString();
        }

        private static bool TryIntersect((long Min, long Max) a, (long Min, long Max) b, out (long Min, long Max) result)
        {
            long min = Math.Max(a.Min, b.Min);
            long max = Math.Min(a.Max, b.Max);
            result = (min, max);
            return min <= max;
        }

        private static List<(long Min, long Max)> MergeRanges(List<(long Min, long Max)> ranges)
        {
            if (ranges.Count <= 1) return ranges;

            ranges.Sort((a, b) => a.Min.CompareTo(b.Min));
            List<(long Min, long Max)> merged = [ranges[0]];

            for (int i = 1; i < ranges.Count; i++)
            {
                (long Min, long Max) last = merged[^1];
                (long Min, long Max) current = ranges[i];

                if (current.Min <= last.Max || (last.Max < long.MaxValue && current.Min == last.Max + 1))
                {
                    merged[^1] = (last.Min, Math.Max(last.Max, current.Max));
                }
                else
                {
                    merged.Add(current);
                }
            }

            return merged;
        }
    }
}