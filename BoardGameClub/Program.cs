using BoardGameClub.Models;
using BoardGameClub.Services;

// BoardGameClub — курсовая работа «Клуб настольных игр»
// Шаг 8: статистика популярности
// Работу выполнили: Талаева и Хрустель, группа 2121у
// Program — консольное приложение клуба. Здесь только меню, ввод и вывод.
// Хранение данных — в моделях (папка Models), операции над ними — в сервисах (папка Services).
class Program
{
    // Сервисы клуба: коллекция игр, расписание встреч, история партий
    // и подсчёт статистики
    static GameLibrary library = new GameLibrary();
    static MeetingService meetings = new MeetingService();
    static SessionHistory history = new SessionHistory();
    static StatisticsService stats = new StatisticsService();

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
                    case "2":
                        MeetingsMenu();
                        break;
                    case "3":
                        HistoryMenu();
                        break;
                    case "4":
                        ShowStatisticsFlow();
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
        Console.WriteLine(" 2 - встречи (создание и участники)");
        Console.WriteLine(" 3 - история партий");
        Console.WriteLine(" 4 - статистика популярности");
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
    // Подменю поиска: четыре способа найти игру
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

    // ================= ВСТРЕЧИ =================
    // Подменю встреч: создание встречи и регистрация участников
    static void MeetingsMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Встречи ---");
            Console.WriteLine(" 1 - создать встречу");
            Console.WriteLine(" 2 - список встреч");
            Console.WriteLine(" 3 - зарегистрировать участника");
            Console.WriteLine(" 0 - назад");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();
            if (choice == null)
                choice = "";
            choice = choice.Trim();
            switch (choice)
            {
                case "1":
                    CreateMeetingFlow();
                    break;
                case "2":
                    PrintMeetings(meetings.GetAll());
                    break;
                case "3":
                    RegisterParticipantFlow();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Такого пункта нет, попробуйте ещё раз.");
                    break;
            }
        }
    }

    // Диалог создания встречи: выбираем игру из коллекции и вводим дату
    static void CreateMeetingFlow()
    {
        Console.WriteLine("--- Новая встреча ---");
        // Встреча без игры невозможна: проверяем, что коллекция не пуста
        if (library.Count == 0)
        {
            Console.WriteLine("Сначала добавьте хотя бы одну игру (меню «Игры»).");
            return;
        }
        // Показываем игры с номерами, чтобы выбрать по номеру
        Console.WriteLine("Для какой игры встреча?");
        List<BoardGame> games = library.GetAll();
        PrintNumberedGames(games);
        int gameNumber = ReadInt("Номер игры: ", 1, games.Count);
        BoardGame game = games[gameNumber - 1];
        // Дата вводится тремя числами; правильность даты проверит сервис
        int day = ReadInt("День встречи (1-31): ", 1, 31);
        int month = ReadInt("Месяц встречи (1-12): ", 1, 12);
        int year = ReadInt("Год встречи (например, 2027): ", 2020, 2100);
        GameMeeting meeting = meetings.Create(game, day, month, year);
        Console.WriteLine("Встреча создана: " + meeting.GetInfo());
    }

    // Диалог регистрации участника: выбираем встречу и вводим имя игрока
    static void RegisterParticipantFlow()
    {
        Console.WriteLine("--- Регистрация участника ---");
        if (meetings.Count == 0)
        {
            Console.WriteLine("Сначала создайте хотя бы одну встречу.");
            return;
        }
        Console.WriteLine("На какую встречу регистрируем?");
        List<GameMeeting> all = meetings.GetAll();
        PrintMeetings(all);
        int meetingNumber = ReadInt("Номер встречи: ", 1, all.Count);
        GameMeeting meeting = meetings.GetAt(meetingNumber - 1);
        // Показываем встречу целиком: видно, кто уже записан
        Console.WriteLine("Встреча: " + meeting.GetInfo());
        string name = ReadNonEmptyString("Имя игрока: ");
        bool added = meetings.RegisterParticipant(meeting, name);
        if (added)
            Console.WriteLine($"{name} зарегистрирован(а) на встречу.");
        else
            Console.WriteLine($"{name} уже был(а) зарегистрирован(а) на эту встречу — повторно нельзя.");
    }

    // ================= ИСТОРИЯ ПАРТИЙ =================
    // Подменю истории: запись состоявшейся партии и просмотр истории
    static void HistoryMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- История партий ---");
            Console.WriteLine(" 1 - записать сыгранную партию");
            Console.WriteLine(" 2 - вся история");
            Console.WriteLine(" 0 - назад");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();
            if (choice == null)
                choice = "";
            choice = choice.Trim();
            switch (choice)
            {
                case "1":
                    RecordSessionFlow();
                    break;
                case "2":
                    PrintSessions(history.GetAll());
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Такого пункта нет, попробуйте ещё раз.");
                    break;
            }
        }
    }

    // Диалог записи партии: выбираем состоявшуюся встречу и вводим результат.
    // Встреча при этом уходит из расписания — одна встреча = одна запись в истории
    static void RecordSessionFlow()
    {
        Console.WriteLine("--- Сыгранная партия ---");
        if (meetings.Count == 0)
        {
            Console.WriteLine("Расписание пусто: сначала создайте встречу (меню «Встречи»).");
            return;
        }
        Console.WriteLine("Какая встреча состоялась?");
        List<GameMeeting> all = meetings.GetAll();
        PrintMeetings(all);
        int meetingNumber = ReadInt("Номер встречи: ", 1, all.Count);
        // RemoveAt убирает встречу из расписания и отдаёт её нам:
        // дальше она «переедет» в историю
        GameMeeting meeting = meetings.RemoveAt(meetingNumber - 1);
        Console.WriteLine("Встреча: " + meeting.GetInfo());
        string result = ReadNonEmptyString("Результат партии (например, «Победила Маша»): ");
        PlayedSession session = history.AddFromMeeting(meeting, result);
        // Здесь работает полиморфизм: session имеет тип PlayedSession,
        // поэтому вызовется её переопределённый GetInfo со своим форматом
        Console.WriteLine("Записано в историю: " + session.GetInfo());
    }

    // ================= СТАТИСТИКА =================
    // Статистика популярности (требование 7): рейтинг игр и жанров по истории
    static void ShowStatisticsFlow()
    {
        Console.WriteLine("--- Статистика популярности ---");
        // Статистика считается по истории: без сыгранных партий считать нечего
        if (history.Count == 0)
        {
            Console.WriteLine("Партий ещё не было, статистика пока пуста.");
            Console.WriteLine("Сыграйте партию через меню «История партий» — и она появится здесь.");
            return;
        }
        // Берём данные из других сервисов и передаём их StatisticsService
        List<BoardGame> games = library.GetAll();
        List<PlayedSession> sessions = history.GetAll();

        Console.WriteLine();
        Console.WriteLine($"Сыграно партий всего: {history.Count}");

        // Рейтинг игр по числу сыгранных партий
        List<GameStat> rating = stats.GameRating(games, sessions);
        Console.WriteLine("Рейтинг игр:");
        Console.WriteLine($"{"Место",-6} {"Игра",-25} {"Жанр",-14} {"Партий",-7}");
        Console.WriteLine(new string('-', 55));
        for (int i = 0; i < rating.Count; i++)
        {
            GameStat row = rating[i];
            Console.WriteLine($"{i + 1,-6} {Truncate(row.Game.Name, 25),-25} {row.Game.Genre,-14} {row.Count,-7}");
        }

        // Популярность жанров
        Console.WriteLine();
        Console.WriteLine("Партий по жанрам:");
        int[] genreCounts = stats.GenreCounts(sessions);
        for (int i = 0; i < genreCounts.Length; i++)
        {
            Genre genre = (Genre)i;
            Console.WriteLine($" {genre,-14} {genreCounts[i]}");
        }

        // Итоги
        GameStat top = stats.MostPopularGame(games, sessions);
        Genre topGenre = stats.MostPopularGenre(sessions);
        Console.WriteLine();
        Console.WriteLine($"Самая популярная игра: {top.Game.Name} ({top.Count} партий)");
        Console.WriteLine($"Самый популярный жанр: {topGenre}");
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

    // Нумерованный список игр — чтобы выбрать игру для встречи по номеру
    static void PrintNumberedGames(List<BoardGame> games)
    {
        for (int i = 0; i < games.Count; i++)
        {
            Console.WriteLine($" {i + 1} - {games[i].GetInfo()}");
        }
    }

    // Нумерованный список встреч — чтобы выбрать встречу по номеру
    static void PrintMeetings(List<GameMeeting> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Встреч пока нет.");
            return;
        }
        Console.WriteLine($"{"№",-3} {"Дата",-12} {"Игра",-25} {"Жанр",-14} {"Участн.",-8}");
        Console.WriteLine(new string('-', 66));
        for (int i = 0; i < list.Count; i++)
        {
            GameMeeting m = list[i];
            Console.WriteLine($"{i + 1,-3} {m.Date.ToString("dd.MM.yyyy"),-12} {Truncate(m.Game.Name, 25),-25} {m.Game.Genre,-14} {m.ParticipantsCount,-8}");
        }
    }

    // Таблица истории: сыгранные партии
    static void PrintSessions(List<PlayedSession> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("История пока пуста: ни одной партии не сыграно.");
            return;
        }
        Console.WriteLine($"{"№",-3} {"Дата",-12} {"Игра",-25} {"Результат",-25} {"Участн.",-8}");
        Console.WriteLine(new string('-', 77));
        for (int i = 0; i < list.Count; i++)
        {
            PlayedSession s = list[i];
            Console.WriteLine($"{i + 1,-3} {s.Date.ToString("dd.MM.yyyy"),-12} {Truncate(s.Game.Name, 25),-25} {Truncate(s.Result, 25),-25} {s.ParticipantsCount,-8}");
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