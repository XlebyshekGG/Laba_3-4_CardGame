using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace CardGame
{
    // Записывает состояние партии в JSON и читает его обратно
    public static class GameStorage
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            // Отступы и читаемая кириллица упрощают просмотр файла вручную
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static void Save(Game game, string path)
        {
            if (game == null)
            {
                throw new ArgumentNullException(nameof(game));
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к файлу сохранения.", nameof(path));
            }

            string json = JsonSerializer.Serialize(game, Options);
            File.WriteAllText(path, json);
        }

        public static Game Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к файлу сохранения.", nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл сохранения не найден.", path);
            }

            string json = File.ReadAllText(path);
            Game? game = JsonSerializer.Deserialize<Game>(json, Options);

            if (game == null)
            {
                throw new InvalidDataException("Файл сохранения пуст или повреждён.");
            }

            // Проверяем состояние из файла и возвращаем партию с того же места
            game.Validate();
            return game;
        }
    }

}
