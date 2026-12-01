using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode2024
{
    internal class Day01
    {
        public string Part1(string inputName)
        {
            return File.ReadAllLines(inputName).Select(int.Parse).GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3).Aggregate(1,(acc, group) => acc * group.Key).ToString();
        }

        public string Part2(string inputName)
        {
            return File.ReadAllLines(inputName).Select(int.Parse).GroupBy(x => x).OrderBy(g => g.Count()).Take(3).Aggregate(1,(acc, group) => acc * group.Key).ToString();
        }
    }
}