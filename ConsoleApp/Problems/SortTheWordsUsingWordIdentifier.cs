namespace ConsoleApp.Problems
{
    public class SortTheWordsUsingWordIdentifier
    {
        //W.r.t a program to Sort a sentence where
        //each word contains a number indicating its
        //position. Return the correctly ordered
        //sentence.
        //Example 1:
        //Input: is1 Thi0s T3est 2a
        //Output: This is a Test
        //Example 2:
        //Input: t2o j3oin 4Test I0 Technolog5ies wan1t
        //Output: I want to join Test Technologies

        public static void Process()
        {
            try
            {
                while (true)
                {
                    Console.WriteLine("Enter the sentence with word identifiers:");
                    Console.WriteLine("*** Else press 'Enter' to Exit ***\n");
                    string? input = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        var extractedWords = input?.Split(' ') ?? [];
                        var wordDict = new SortedDictionary<int, string>();

                        foreach (var word in extractedWords)
                        {
                            if (word.Any(c => int.TryParse(c.ToString(), out _)))
                            {
                                int identifier = word.FirstOrDefault(c => int.TryParse(c.ToString(), out _));
                                string actualWord = new string(word.Where(c => !int.TryParse(c.ToString(), out _)).ToArray()) ?? "";

                                wordDict.Add(identifier, actualWord);
                            }
                            else
                            {
                                throw new ArgumentException("Invalid Input");
                            }
                        }

                        Console.WriteLine("\n\n----------------------------------------");
                        Console.WriteLine($"Input: {input}");
                        Console.WriteLine($"Outout: {string.Join(" ", wordDict.Values)}");
                        Console.WriteLine("----------------------------------------\n\n");
                    }
                    else
                        break;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
