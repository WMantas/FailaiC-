
namespace WordCounter_V1.Services

{
    public class FileReader
    {
        public string[] GetTextFiles(string path)
        {
            if (!Directory.Exists(path))
                return new string[0];

            return Directory.GetFiles(path, "*.txt");
        }

        public string ReadFile(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}