using System.Text.RegularExpressions;


namespace WordCounter_V1.Services
{
    public class TextProcessor
    {
        public IEnumerable<string> SplitWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            var words = Regex.Split(text.ToLower(), @"\W+")
                             .Where(w => !string.IsNullOrWhiteSpace(w));

            return words;
        }
    }
}