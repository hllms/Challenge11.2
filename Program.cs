namespace Challenge11._2
{
    internal class Program
    {
        public static int CountWords(string scrambled, string target)
        {
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in scrambled)
            {
                if (charCount.ContainsKey(c))
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }
            Dictionary<char, int> targetCount = new Dictionary<char, int>();
            foreach (char c in target)
            {
                if (targetCount.ContainsKey(c))
                    targetCount[c]++;
                else
                    targetCount[c] = 1;
            }
            int minimumWords = 0;
            foreach (var kvp in targetCount)
            {
                if (!charCount.ContainsKey(kvp.Key))
                    return 0;
                if (charCount[kvp.Key] / kvp.Value < minimumWords || minimumWords == 0)
                    minimumWords = charCount[kvp.Key] / kvp.Value;
            }
            return minimumWords;

        }
        static void Main(string[] args)
        {
            string scrambled = "loonbalxballpoon";
            string target = "lo";
            int result = CountWords(scrambled, target);
            Console.WriteLine(result);
        }
    }
}
