
namespace WordCounter_V1.Services

{
    public class WordCounter
    {
        public Dictionary<string, int> CountWords(List<string> words)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (var word in words)
            {
                if (result.ContainsKey(word))
                    result[word]++;
                else
                    result[word] = 1;
            }

            return result;
        }
    }
}