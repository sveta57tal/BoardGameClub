namespace BoardGameClub.Models
{
    // Genre — жанры настольных игр. Перечисление задаёт фиксированный список,
    // поэтому в поиск и статистику жанр попадает всегда «чистым» словом
    public enum Genre
    {
        Strategy,     // стратегия
        Family,       // семейная
        Cooperative,  // кооперативная
        Party,        // вечериночная
        Card          // карточная
    }

    // BoardGame — настольная игра из коллекции клуба (курсовая работа).
    // Хранит название, жанр, диапазон числа игроков и длительность партии.
    public class BoardGame
    {
        // Приватные поля — инкапсуляция: менять данные напрямую снаружи нельзя
        private string _name;
        private Genre _genre;
        private int _minPlayers;
        private int _maxPlayers;
        private int _durationMinutes;

        // Свойства только для чтения — наружу данные отдаём, менять не даём
        public string Name { get { return _name; } }
        public Genre Genre { get { return _genre; } }
        public int MinPlayers { get { return _minPlayers; } }
        public int MaxPlayers { get { return _maxPlayers; } }
        public int DurationMinutes { get { return _durationMinutes; } }

        // Конструктор: вызывается при new BoardGame(...) и сразу задаёт все данные
        public BoardGame(string name, Genre genre, int minPlayers, int maxPlayers, int durationMinutes)
        {
            _name = name;
            _genre = genre;
            _minPlayers = minPlayers;
            _maxPlayers = maxPlayers;
            _durationMinutes = durationMinutes;
        }

        // Подходит ли игра для указанного числа игроков:
        // количество должно попасть в диапазон от MinPlayers до MaxPlayers
        public bool CanPlay(int playerCount)
        {
            return playerCount >= _minPlayers && playerCount <= _maxPlayers;
        }

        // Краткое описание игры для вывода в списке
        public string GetInfo()
        {
            return $"{_name} — жанр: {_genre}, игроков: {_minPlayers}-{_maxPlayers}, партия: {_durationMinutes} мин";
        }
    }
}