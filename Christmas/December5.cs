namespace Christmas
{
    public  class December5
    {
        public static string[] ReadInputDec5(string input)
        {
            // read the file, split by " ", and remove [ and ] characters
            string[] lines = File.ReadAllText(input)
                .Replace("[", "")
                .Replace("]", "")
                .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            return lines;
        }

        public static string[] GetPotentialFirstInstructions(string[] input)
        {
            // first instructions are only instructions that use a number and no other operation
            List<string> firstInstructions = new List<string>();
            foreach (string line in input)
            {
                if (line.Length == 1)
                {
                    firstInstructions.Add(line);
                }
            }
            //return firstInstructions.ToArray();
            return input;
        }

        public static string[] CreateAllCombinations(string[] firstInstructions, string[] allInstructions, int numberOfInstructions)
        {
            // A combination starts with one first instruction and is followed by a permutation
            // containing numberOfInstructions - 1 instructions.
            List<string> combinations = new List<string>();
            int remainingInstructionCount = Math.Max(0, numberOfInstructions - 1);

            foreach (string firstInstruction in firstInstructions)
            {
                string[] permutation = new string[remainingInstructionCount];

                void GeneratePermutations(int position)
                {
                    if (position == remainingInstructionCount)
                    {
                        string combination = firstInstruction;
                        if (permutation.Length > 0)
                        {
                            combination += " " + string.Join(" ", permutation);
                        }

                        combinations.Add(combination);
                        Console.WriteLine("Added permutation: " + combination);
                        return;
                    }

                    for (int i = 0; i < allInstructions.Length; i++)
                    {
                        permutation[position] = allInstructions[i];
                        GeneratePermutations(position + 1);
                    }
                }

                GeneratePermutations(0);
            }

            //Console.WriteLine("December 5: " + string.Join(" ", combinations));
            return combinations.ToArray();
        }

        public static int Solve(string[] input)
        {
            int result = 0;
            HashSet<int> uniqueResults = new HashSet<int>();
            foreach (string permutation in input)
            {
                int permutationResult = SolvePermutation(permutation.Split(' '));
                uniqueResults.Add(permutationResult);
            }

            // sort the unique results
            List<int> sortedUniqueResults = uniqueResults.ToList();
            sortedUniqueResults.Sort();
            // Sum all unique results
            foreach (int uniqueResult in sortedUniqueResults)
            {
                Console.WriteLine("Unique Result: " + uniqueResult);
                result += uniqueResult;
            }
            Console.WriteLine("December 5: " + result);
            return result;
        }

        public static int SolvePermutation(string[] permutation)
        {
            int result = 0;
            foreach (string instruction in permutation)
            {
                switch (instruction)
                {
                    case var i when i.StartsWith("/"):
                        int divisor = int.Parse(instruction.Substring(1));
                        if (divisor != 0)
                        {
                            result /= divisor;
                        }
                        break;
                    case var i when i.StartsWith("*"):
                        int multiplier = int.Parse(instruction.Substring(1));
                        result *= multiplier;
                        break;
                    case "bksp":
                        // remove the last digit from the result
                        result /= 10;
                        break;
                    case "oct":
                        // convert the result to octal
                        result = Convert.ToInt32(Convert.ToString(result, 8));
                        break;
                    case var i when i.Contains("->"):
                        // split the instruction into two parts
                        string[] parts = instruction.Split("->");
                        int from = int.Parse(parts[0]);
                        int to = int.Parse(parts[1]);
                        // replace all occurrences of 'from' with 'to' in the result
                        string resultStr = result.ToString();
                        resultStr = resultStr.Replace(from.ToString(), to.ToString());
                        result = int.Parse(resultStr);
                        break;
                    default:
                        // if the instruction is a number, add it to the result by adding it as a digit to the end of the result
                        if (int.TryParse(instruction, out int number))
                        {
                            result = result * 10 + number;
                        }
                        break;
                }
            }
            return result;
        }
    }
    
}