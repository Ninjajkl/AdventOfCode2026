using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;
using System.Text;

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

            //optimal order rvbgyo

            Dictionary<char, int> counts = new();
            foreach (char c in RawInput)
            {
                if (!counts.ContainsKey(c))
                {
                    counts.Add(c,0);
                }
                counts[c]++;
            }

            StringBuilder optOrder = new();

            List<char> stepOrder = new List<char>()
            {
                'r', 'v', 'b', 'g', 'y', 'o'
            };

            foreach (char c in stepOrder)
            {
                if (!counts.Keys.Contains(c))
                {
                    continue;
                }
                optOrder.Append(new string(c, counts[c]));
            }
            

            return CalcDistance(optOrder.ToString()).ToString();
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