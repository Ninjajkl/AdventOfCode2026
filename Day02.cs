using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;

namespace AdventOfCode2025
{
    internal class Day02
    {
        Dictionary<char, int> pattern = new()
            {
                {'r', 0},
                {'o', 1},
                {'y', 2},
                {'g', 3},
                {'b', 4},
                {'v', 5}
            };

        public string Part1(string inputName)
        {
            return CalcDistance(File.ReadAllLines(inputName)[0]).ToString();
        }

        public string Part2(string inputName)
        {
            string RawInput = File.ReadAllLines(inputName)[0];

            Dictionary<char, int> counts = new();
            foreach (char c in RawInput)
            {
                if (!counts.ContainsKey(c))
                {
                    counts.Add(c,0);
                }
                counts[c]++;
            }
            

            return "";
        }

        public long CalcDistance(string RawInput)
        {
            long dist = 0;
            int curPos = 0;
            for (int i = 0; i < RawInput.Length; i++)
            {
                int nextPos = pattern[RawInput[i]];
                if (nextPos > curPos)
                {
                    dist += nextPos - curPos;
                }
                else 
                {
                    dist += 6 - Math.Abs(nextPos - curPos);
                }
                curPos = nextPos;
            }

            return dist;
        }
    }
}