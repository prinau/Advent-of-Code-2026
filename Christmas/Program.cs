namespace Christmas;
public class Program
{

    public static int December1(int[] input, bool wantBiggest = true)
    {
        Dictionary<int, int> counts = new Dictionary<int, int>();
        int threeToBeMultiplied = 1;
        foreach (int number in input)
        {
            if (counts.ContainsKey(number))
            {
                counts[number]++;
            }
            else
            {
                counts[number] = 1;
            }
        }

        // get the three most common numbers
        var mostCommon = wantBiggest 
                        ? counts.OrderByDescending(x => x.Value).Take(3) 
                        : counts.OrderBy(x => x.Value).Take(3);
        foreach (var kvp in mostCommon)
        {
            Console.WriteLine($"Number: {kvp.Key}, Count: {kvp.Value}");
            threeToBeMultiplied *= kvp.Key;
        }
        return threeToBeMultiplied;
    }
    
    public static int December2(char[] input)
    {
        char[] waypointOrder = new char[] { 'r', 'o', 'y', 'g', 'b', 'v' };
        int travelLength = 0;
        int waypointIndex = 0;

        // iterate through the input and calculate the travel length
        foreach (char c in input)
        {
            int newWaypointIndex = Array.IndexOf(waypointOrder, c);
            if (newWaypointIndex > waypointIndex)
            {
                travelLength += newWaypointIndex - waypointIndex;
            }
            else
            {
                travelLength += waypointOrder.Length - waypointIndex + newWaypointIndex;
            }
            waypointIndex = newWaypointIndex;
        }

        return travelLength;
    }

    public static char[] RearrangeArray(char[] input)
    {
        // count each element occurrences
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            if (counts.ContainsKey(c))
            {
                counts[c]++;
            }
            else
            {
                counts[c] = 1;
            }
        }

        // Refill the array in the requested order: r, v, b, g, y, o.
        char[] rearranged = new char[input.Length];
        int index = 0;
        foreach (char c in new[] { 'r', 'v', 'b', 'g', 'y', 'o' })
        {
            if (counts.TryGetValue(c, out int count))
            {
                for (int i = 0; i < count; i++)
                {
                    rearranged[index++] = c;
                }
            }
        }
        return rearranged;
    }

    public static int December3(char[][] input)
    {
        int numOfSquares = 0;

        for (int row = 0; row < input.Length; row++)
        {
            for (int column = 0; column < input[row].Length; column++)
            {
                if (input[row][column] != '#')
                    continue;

                // Enumerate possible vectors to the adjacent corner.
                for (int dr = -input.Length; dr <= input.Length; dr++)
                {
                    for (int dc = -input[row].Length; dc <= input[row].Length; dc++)
                    {
                        if (dr == 0 && dc == 0)
                            continue;

                        int r2 = row + dr;
                        int c2 = column + dc;

                        int r3 = row - dc;
                        int c3 = column + dr;

                        int r4 = row + dr - dc;
                        int c4 = column + dc + dr;

                        if (r2 < 0 || r2 >= input.Length ||
                            c2 < 0 || c2 >= input[r2].Length ||
                            r3 < 0 || r3 >= input.Length ||
                            c3 < 0 || c3 >= input[r3].Length ||
                            r4 < 0 || r4 >= input.Length ||
                            c4 < 0 || c4 >= input[r4].Length)
                            continue;

                        if (input[r2][c2] == '#' &&
                            input[r3][c3] == '#' &&
                            input[r4][c4] == '#')
                        {
                            numOfSquares++;
                        }
                    }
                }
            }
        }

return numOfSquares / 4;
    }

    public static int December4(string[] input)
    {
        int totalInstructions = 0;
        foreach (string barcode in input)
        {
            int minInstructions = GetMinimumInstructions(barcode);
            totalInstructions += minInstructions;
            Console.WriteLine($"Barcode: {barcode}, Minimum Instructions: {minInstructions}");
        }

        return totalInstructions;
    }

    public static int GetMinimumInstructions(string barcode)
    {
        int n = barcode.Length;

        for (int k = 1; k <= n; k++)
        {
            char[] pattern = new char[k];
            bool valid = true;

            for (int i = 0; i < n; i++)
            {
                if (barcode[i] == '?')
                    continue;

                int position = i % k;

                if (pattern[position] == '\0')
                {
                    pattern[position] = barcode[i];
                }
                else if (pattern[position] != barcode[i])
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return k;
        }

        return n;
    }

    public static void Main(string[] args)
    {
        //string[] input = ReadInput("input/december2.txt");
        //Console.WriteLine("input length: " + input.Length);
        //Console.WriteLine("December 2: " + December2(["r", "o", "y", "g", "b", "v"]));
        //Console.WriteLine("December 2: " + December2(input[0].ToCharArray()));
        // char[] rearranged = RearrangeArray(input[0].ToCharArray());
        // Console.WriteLine("Rearranged array: " + new string(rearranged));
        // Console.WriteLine("December 2: " + December2(rearranged));
        // char[][] input2 = readInputAsCharArrays("input/december3.txt");
        // Console.WriteLine("December 3: " + December3(input2));
        string[] input3 = ReadInput("input/december4.txt");
        //Console.WriteLine("December 4: " + December4(input3));
        // remove the new line characters from the input for one large string
        string input4 = string.Join("", input3);
        //Console.WriteLine("December 4 (one large string): " + GetMinimumInstructions(input4));

        //string[] input5 = ReadInput("input/december5.txt");
        string[] input5 = December5.ReadInputDec5("input/december5.txt");
        string[] firstInstructions = December5.GetPotentialFirstInstructions(input5);
        string[] permutations = December5.CreateAllCombinations(firstInstructions, input5, 3);
        December5.Solve(permutations);
    }


    // helper method to read input from a file
    public static string[] ReadInput(string fileName)
    {
        return File.ReadAllLines(fileName);
    }

    public static char[][] readInputAsCharArrays(string fileName)
    {
        string[] lines = File.ReadAllLines(fileName);
        char[][] charArrays = new char[lines.Length][];
        for (int i = 0; i < lines.Length; i++)
        {
            charArrays[i] = lines[i].ToCharArray();
        }
        return charArrays;
    }
}
