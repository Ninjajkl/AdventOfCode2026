namespace AdventOfCode2025
{
    internal class Day03
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            int squareCounter = 0;
            for (int r = 0; r < RawInput.Length - 1; r++)
            {
                for (int c = 0; c < RawInput[r].Length - 1; c++)
                {
                    if (RawInput[r][c] != '#') continue;
                    for (int ic = c+1; ic < RawInput[r].Length; ic++)
                    {
                        if (RawInput[r][ic] != '#') continue;
                        int ir = r + ic - c;
                        if (ir < RawInput.Length && RawInput[ir][c] == '#' && RawInput[ir][ic] == '#') squareCounter++;
                    }
                }
            }

            return squareCounter.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            int squareCounter = 0;
            for (int r = 0; r < RawInput.Length - 1; r++)
            {
                for (int c = 0; c < RawInput[r].Length - 1; c++)
                {
                    if (RawInput[r][c] != '#') continue;
                    for (int l = r; l < RawInput.Length; l++)
                    {
                        for (int w = c + 1; w < RawInput[l].Length; w++)
                        {
                            if (RawInput[l][w] != '#') continue;
                            int rDist = l - r;
                            int cDist = w - c;

                            if (r + cDist < RawInput.Length && c - rDist >= 0 && RawInput[r + cDist][c - rDist] == '#' &&
                                l + cDist < RawInput.Length && w - rDist >= 0 && RawInput[l + cDist][w - rDist] == '#')
                            {
                                squareCounter++;
                            }

                        }
                    }
                }
            }

            return squareCounter.ToString();
        }
    }
}