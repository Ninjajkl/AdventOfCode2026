using System.Text;

namespace AdventOfCode2025
{
    internal class Day08
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            int passwordStart = int.Parse(RawInput[1].Split(' ')[2]);
            int passwordLength = int.Parse(RawInput[2].Split(' ')[2]);
            StringBuilder expandedSeed = new(passwordStart + passwordLength);
            expandedSeed.Append(RawInput[0].Split(' ')[1]);

            int n = -1;
            while (expandedSeed.Length < passwordLength + passwordStart)
            {
                n++;
                char[] chars = expandedSeed.ToString(n, n+1).ToCharArray();
                Array.Reverse(chars);
                expandedSeed.Append(chars);
            }

            return expandedSeed.ToString(passwordStart - 1, passwordLength);
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            long passwordStart = int.Parse(RawInput[1].Split(' ')[2]) + 100000000000000;
            long passwordLength = int.Parse(RawInput[2].Split(' ')[2]);
            string seed = RawInput[0].Split(' ')[1];

            StringBuilder returnedString = new();
            long end = passwordStart - 1 + passwordLength;
            for (long i = passwordStart - 1; i < end; i++)
            {
                long charPos = i;
                while (true)
                {
                    (long n, long position) = GetTriangularPosition(charPos + 1 - seed.Length);
                    charPos = n + (n - position) - 1;
                    if (charPos < seed.Length)
                    {
                        returnedString.Append(seed[(int)charPos]);
                        break;
                    }
                }
            }

            return returnedString.ToString();
        }

        public static (long N, long Position) GetTriangularPosition(long x)
        {
            long n = (long)Math.Ceiling((-1.0 + Math.Sqrt(1.0 + 8.0 * x)) / 2.0);
            long prevTri = (n - 1) * n / 2;
            return (n, x - prevTri); // Position is 1-based (from 1 to n)
        }

    }
}