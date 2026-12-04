namespace AdventOfCode2025
{
    internal class Day04
    {
        public string Part1(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            int totalInstructions = 0;

            foreach (string barcode in RawInput)
            {
                for (int i = 1; i < barcode.Length + 1; i++)
                {
                    bool succ = true;
                    for (int offset = 0; offset < i; offset++)
                    {
                        char? target = null;
                        for (int index = offset; index < barcode.Length; index += i)
                        {
                            char c = barcode[index];
                            if (c == '?') continue;

                            if (target == null)
                            {
                                target = c;
                            }
                            else if (c != target)
                            {
                                succ = false;
                                break;
                            }
                        }
                    }
                    if (succ)
                    {
                        totalInstructions += i;
                        break;
                    }
                }

            }

            return totalInstructions.ToString();
        }

        public string Part2(string inputName)
        {
            string[] RawInput = File.ReadAllLines(inputName);

            string barcode = string.Concat(RawInput);

            int totalInstructions = 0;

            for (int i = 1; i < barcode.Length + 1; i++)
            {
                bool succ = true;
                for (int offset = 0; offset < i; offset++)
                {
                    char? target = null;
                    for (int index = offset; index < barcode.Length; index += i)
                    {
                        char c = barcode[index];
                        if (c == '?') continue;

                        if (target == null)
                        {
                            target = c;
                        }
                        else if (c != target)
                        {
                            succ = false;
                            break;
                        }
                    }
                }
                if (succ)
                {
                    return i.ToString();
                }
            }

            return "failure";
        }
    }
}