using BoardGameClub.Models;
using BoardGameClub.Services;

// BoardGameClub — курсовая работа «Клуб настольных игр»
// Шаг 5: поиск игр по характеристикам
// Работу выполнили: Талаева и Хрустель, группа 2121у
// Program — консольное приложение клуба. Здесь только меню, ввод и вывод.
// Хранение данных — в моделях (папка Models), операции над ними — в сервисах (папка Services).
class Program
{
    // Коллекция игр клуба
    static GameLibrary library = new GameLibrary();

    // Точка входа
    static void Main()
    {
        // Чтобы русские буквы правильно выводились в консоли
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== КЛУБ НАСТОЛЬНЫХ ИГР ===");

        // Бесконечный цикл главного меню, пока не введут 0
        while (true)
        {
            PrintMainMenu();
            string? choice = Console.ReadLine();
            if (choice == null)
                choice = "";
            choice = choice.Trim();

            // Ошибки, выброшенные сервисами, ловим здесь и показываем как сообщение:
            // программа не должна «падать» из-за неправильных действий пользователя
            try
            {
                switch (choice)
                {
                    case "1":
                        GamesMenu();
                        break;
                    case "0":
                        Console.WriteLine("До встречи!");
                        return;
                    default:
                        Console.WriteLine("Такого пункта нет, попробуйте ещё раз.");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    // Главное меню
    static void PrintMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("-------------- МЕНЮ --------------");
        Console.WriteLine(" 1 - игры (коллекция и поиск)");
        Console.WriteLine(" 0 - выход");
        Console.Write("Выберите пункт: ");
    }

    // ================= ИГРЫ =================
    static void GamesMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Игры ---");
            Console.WriteLine(" 1 - добавить игру");
            Console.WriteLine(" 2 - список всех игр");
            Console.WriteLine(" 3 - поиск игр");
            Console.WriteLine(" 0 - назад");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();
            if (choice == null)
                choice = "";
            choice = choice.Trim();
            switch (choice)
            {
                case "1":
                    AddGameFlow();
                    break;
                case "2":
                    PrintGames(library.GetAll());
                    break;
                case "3":
                    SearchMenu();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Такого пункта нет, попробуйте ещё раз.");
                    break;
            }
        }
    }

    // Диалог добавления игры: читаем данные и передаём их сервису
    static void AddGameFlow()
    {
        Console.WriteLine("--- Новая игра ---");
        string name = ReadNonEmptyString("Название: ");
        Genre genre = ReadGenre();
        int minPlayers = ReadInt("Минимальное число игроков: ", 1, 20);
        int maxPlayers = ReadInt($"Максимальное число игроков (не меньше {minPlayers}): ", minPlayers, 20);
        int duration = ReadInt("Средняя длительность партии в минутах: ", 5, 600);
        BoardGame game = library.Add(name, genre, minPlayers, maxPlayers, duration);
        Console.WriteLine("Добавлена игра: " + game.GetInfo());
    }

    // ================= ПОИСК ИГР =================
    // Подменю поиска: четыре способа найти игру (требование 3 курсовой)
    static void SearchMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Поиск игр ---");
            Console.WriteLine(" 1 - по названию");
            Console.WriteLine(" 2 - по жанру");
            Console.WriteLine(" 3 - по числу игроков");
            Console.WriteLine(" 4 - по длительности");
            Console.WriteLine(" 0 - назад");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();
            if (choice == null)
                choice = "";
            choice = choice.Trim();
            switch (choice)
            {
                case "1":
                    SearchByNameFlow();
                    break;
                case "2":
                    SearchByGenreFlow();
                    break;
                case "3":
                    SearchByPlayersFlow();
                    break;
                case "4":
                    SearchByDurationFlow();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Такого пункта нет, попробуйте ещё раз.");
                    break;
            }
        }
    }

    // Поиск по названию: читаем текст и передаём его сервису
    static void SearchByNameFlow()
    {
        Console.WriteLine("--- Поиск по названию ---");
        string text = ReadNonEmptyString("Часть названия: ");
        List<BoardGame> found = library.SearchByName(text);
        Console.WriteLine($"Найдено игр: {found.Count}");
        PrintGames(found);
    }

    // Поиск по жанру: используем уже готовое чтение жанра ReadGenre()
    static void SearchByGenreFlow()
    {
        Console.WriteLine("--- Поиск по жанру ---");
        Genre genre = ReadGenre();
        List<BoardGame> found = library.SearchByGenre(genre);
        Console.WriteLine($"Найдено игр: {found.Count}");
        PrintGames(found);
    }

    // Поиск по числу игроков
    static void SearchByPlayersFlow()
    {
        Console.WriteLine("--- Поиск по числу игроков ---");
        int playerCount = ReadInt("Сколько человек будет играть: ", 1, 20);
        List<BoardGame> found = library.SearchByPlayers(playerCount);
        Console.WriteLine($"Игры для {playerCount} игроков (найдено: {found.Count}):");
        PrintGames(found);
    }

    // Поиск по длительности
    static void SearchByDurationFlow()
    {
        Console.WriteLine("--- Поиск по длительности ---");
        int maxDuration = ReadInt("Сколько минут есть на партию: ", 5, 600);
        List<BoardGame> found = library.SearchByDuration(maxDuration);
        Console.WriteLine($"Игры не длиннее {maxDuration} минут (найдено: {found.Count}):");
        PrintGames(found);
    }

    // Спрашивает жанр: показывает список из перечисления Genre и просит число.
    // У Genre значения Strategy...Card идут по порядку, поэтому
    // (Genre)(number - 1) превращает число 1-5 обратно в жанр
    static Genre ReadGenre()
    {
        Console.WriteLine("Жанр:");
        Console.WriteLine(" 1 - Strategy (стратегия)");
        Console.WriteLine(" 2 - Family (семейная)");
        Console.WriteLine(" 3 - Cooperative (кооперативная)");
        Console.WriteLine(" 4 - Party (вечериночная)");
        Console.WriteLine(" 5 - Card (карточная)");
        int number = ReadInt("Выберите жанр (1-5): ", 1, 5);
        return (Genre)(number - 1);
    }

    // Таблица игр
    static void PrintGames(List<BoardGame> games)
    {
        if (games.Count == 0)
        {
            Console.WriteLine("Игры не найдены.");
            return;
        }
        Console.WriteLine($"{"Название",-30} {"Жанр",-14} {"Игроки",-8} {"Мин",-5}");
        Console.WriteLine(new string('-', 60));
        foreach (BoardGame game in games)
        {
            string playersRange = $"{game.MinPlayers}-{game.MaxPlayers}";
            Console.WriteLine($"{Truncate(game.Name, 30),-30} {game.Genre,-14} {playersRange,-8} {game.DurationMinutes,-5}");
        }
    }

    // ================= ВВОД С ПРОВЕРКОЙ =================
    // Пока пользователь не введёт корректное значение, вопрос повторяется:
    // программа не «падает» на неправильном вводе
    // Читает непустую строку
    static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                input = "";
            input = input.Trim();
            if (input != "")
                return input;
            Console.WriteLine("  Значение не может быть пустым, попробуйте ещё раз.");
        }
    }

    // Читает целое число в диапазоне от min до max
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                input = "";
            input = input.Trim();
            int value;
            if (int.TryParse(input, out value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"  Введите целое число от {min} до {max}.");
        }
    }

    // Обрезает длинный текст для таблицы: оставляет maxLength символов и добавляет "..."
    static string Truncate(string text, int maxLength)
    {
        if (text.Length <= maxLength)
            return text;
        return text.Substring(0, maxLength - 3) + "...";
    }
}