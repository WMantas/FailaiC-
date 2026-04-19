using WordCounter_V1.Services;
class Program
{
    static void Main()
    {
        string folderPath = @"C:\Users\Mantas\Desktop\coding\ALL of coding\C#\Pazintis su C#\C#\TekstFail\FiluIsrasymas\FiluIsrasymas\TextFiles";

        FileReader fileReader = new FileReader();
        TextProcessor textProcessor = new TextProcessor();
        WordCounter counter = new WordCounter();

        var files = fileReader.GetTextFiles(folderPath);

        foreach (var file in files)
        {
            Console.WriteLine($"--- {file} ---");

            string content = fileReader.ReadFile(file);
            var words = textProcessor.SplitWords(content);

            var result = counter.CountWords(new List<string>(words));

            foreach (var pair in result)
            {
                Console.WriteLine($"{pair.Key} : {pair.Value}");
            }

            Console.WriteLine();
        }
    }
}