using Newtonsoft.Json;
using System.IO;

namespace AdvanceTaskMarsPart2.Utilities
{
    public class JsonDataReader
    {
        public static T Load<T>(string fileName)
        {
            string fullPath;

            if (Path.IsPathRooted(fileName))
            {
                
                fullPath = fileName;
            }
            else
            {
                
                fullPath = Path.Combine(AppContext.BaseDirectory, "Config", fileName);
            }

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"JSON file not found: {fullPath}");

            var json = File.ReadAllText(fullPath);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}

