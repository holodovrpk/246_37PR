using _246_37PR.Model;
using System.Text.Json;

namespace _246_37PR.Storage
{
    public class GameStorage
    {
        private const string FilePath = "game.json";
        // Загружаем каталог из файла
        public static List<Game> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Game>();
            string json = File.ReadAllText(FilePath);
            // Восстанавливаем список объектов
            return JsonSerializer.Deserialize<List<Game>>(json)
                ?? new List<Game>();
        }
        // Метод Save размещаем здесь же

        public static void Save(List<Game> games)
        {
            // Преобразуем весь список в JSON
            string json = JsonSerializer.Serialize(games,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            // Перезаписываем файл целиком
            File.WriteAllText(FilePath, json);
        }

    }
}
