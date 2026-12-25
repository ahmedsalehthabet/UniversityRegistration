using System;
using System.Text.Json;
using UniversityRegistration.Exceptions;

namespace UniversityRegistration.Persistence
{
    public class JsonDataStore
    {
        private readonly string _dataDirectory;

        public JsonDataStore()
        {
            _dataDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "Data"
            );

            Directory.CreateDirectory(_dataDirectory);
        }

        public void Save(string fileName, object data)
        {
            string filePath = Path.Combine(
                _dataDirectory,
                fileName
            );

            string json = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(filePath, json);
        }


        public object? Load(string fileName, Type type)
        {
            string filePath = Path.Combine(
                _dataDirectory,
                fileName
            );

            if (!File.Exists(filePath))
                throw new FileExistException($"File Doesn't Exist In: {filePath}");

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize(json, type);
        }



    }
}
