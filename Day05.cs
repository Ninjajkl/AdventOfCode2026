using static AdventOfCode2025.Instruction;

namespace AdventOfCode2025
{
    internal class Day05
    {
        public string Part1(string inputName)
        {
            List<Instruction> instructions = File.ReadAllLines(inputName)[0].Replace("[","").Replace("]","").Split(' ').Select(x => new Instruction(x)).ToList();

            HashSet<int> reachedNumbers = [];
            Queue<(string val, Instruction inst, int depth)> nextSearch = [];

            foreach (Instruction inst in instructions)
            {
                if (inst.instructionType == InstructionType.Append || inst.instructionType == InstructionType.ReplaceInstances)
                {
                    nextSearch.Enqueue(("", inst, 0));
                }
            }

            while (nextSearch.Count > 0)
            {
                (string val, Instruction inst, int depth) = nextSearch.Dequeue();
                inst.ApplyInstruction(ref val);
                if (val.Length > 0)
                {
                    reachedNumbers.Add(int.Parse(val));
                }
                if (depth == 2) continue;

                foreach (Instruction nextInst in instructions)
                {
                    nextSearch.Enqueue((val, nextInst, depth + 1));
                }
            }

            return reachedNumbers.Sum().ToString();
        }

        public string Part2(string inputName)
        {
            List<Instruction> instructions = File.ReadAllLines(inputName)[0].Replace("[", "").Replace("]", "").Split(' ').Select(x => new Instruction(x)).ToList();

            HashSet<int> reachedNumbers = [0];
            Queue<(string val, Instruction inst)> nextSearch = [];

            foreach (Instruction inst in instructions)
            {
                if (inst.instructionType == InstructionType.Append || inst.instructionType == InstructionType.ReplaceInstances)
                {
                    nextSearch.Enqueue(("", inst));
                }
            }

            while (nextSearch.Count > 0)
            {
                (string val, Instruction inst) = nextSearch.Dequeue();
                inst.ApplyInstruction(ref val, 5);
                int intVal = val.Length > 0 ? int.Parse(val) : 0;
                if (reachedNumbers.Contains(intVal))
                {
                    continue;
                }
                reachedNumbers.Add(int.Parse(val));

                foreach (Instruction nextInst in instructions)
                {
                    nextSearch.Enqueue((val, nextInst));
                }
            }

            return reachedNumbers.Sum().ToString();
        }
    }

    class Instruction
    {
        readonly InstructionType type;
        public InstructionType instructionType { get { return type; } }
        readonly int val;
        readonly char char1;
        readonly char char2;

        public Instruction(string rawInstruction)
        {
            if (rawInstruction.Length == 1)
            {
                type = InstructionType.Append;
                val = rawInstruction[0] - '0';
            }
            else if (rawInstruction.Contains('*'))
            {
                type = InstructionType.Multiply;
                val = rawInstruction[1] - '0';
            }
            else if (rawInstruction.Contains('/'))
            {
                type = InstructionType.Divide;
                val = rawInstruction[1] - '0';
            }
            else if (rawInstruction.Contains("->"))
            {
                type = InstructionType.ReplaceInstances;
                char1 = rawInstruction[0];
                char2 = rawInstruction[3];
            }
            else if (rawInstruction.Contains("oct"))
            {
                type = InstructionType.Oct;
            }
            else if (rawInstruction.Contains("bksp"))
            {
                type = InstructionType.Bksp;
            }
        }

        public void ApplyInstruction(ref string input, int maxDigits = int.MaxValue)
        {
            bool isNull = true;
            int inputInt = 0;
            string newInput = "";
            if (input.Length != 0)
            {
                inputInt = int.Parse(input);
                isNull = false;
            }
            switch (type)
            {
                case InstructionType.Append:
                    newInput = input + val;
                    if (newInput.Length < maxDigits)
                    {
                        input = newInput;
                    }
                    break;
                case InstructionType.Multiply:
                    if (!isNull)
                    {
                        newInput = (inputInt * val).ToString();
                        if (newInput.Length < maxDigits)
                        {
                            input = newInput;
                        }
                    }
                    break;
                case InstructionType.Divide:
                    if (!isNull)
                    {
                        input = (inputInt / val).ToString();
                    }
                    break;
                case InstructionType.ReplaceInstances:
                    if (!isNull)
                    {
                        input = input.Replace(char1, char2);
                    }
                    else if (char1.Equals('0'))
                    {
                        input += char2;
                    }
                    break;
                case InstructionType.Oct:
                    if (!isNull)
                    {
                        string base8Builder = string.Empty;

                        while (inputInt != 0)
                        {
                            base8Builder = (inputInt % 8) + base8Builder;
                            inputInt = inputInt / 8;
                        }
                        if (base8Builder.Length < maxDigits)
                        {
                            input = base8Builder;
                        }
                    }
                    break;
                case InstructionType.Bksp:
                    if (!isNull)
                    {
                        input = input[..^1];
                    }
                    break;
            }
        }

        public enum InstructionType
        {
            Append,
            Multiply,
            Divide,
            ReplaceInstances,
            Oct,
            Bksp
        }
    }
}