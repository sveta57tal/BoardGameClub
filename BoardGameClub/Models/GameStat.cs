namespace BoardGameClub.Models
{
    // GameStat — строка рейтинга популярности (шаг 8).
    // Пара «игра — сколько партий в неё сыграно».
    // Это не «вещь клуба», а результат подсчёта, поэтому модель простая:
    // только два поля и краткое описание
    public class GameStat
    {
        // Приватные поля — инкапсуляция
        private BoardGame _game;
        private int _count;

        // Свойства только для чтения
        public BoardGame Game { get { return _game; } }
        public int Count { get { return _count; } }

        // Конструктор: рейтинг строится сервисом статистики
        public GameStat(BoardGame game, int count)
        {
            _game = game;
            _count = count;
        }

        // Краткое описание строки рейтинга
        public string GetInfo()
        {
            return $"{_game.Name} — партий: {_count}";
        }
    }
}