using BoardGameClub.Models;

namespace BoardGameClub.Services
{
    // GameLibrary — сервис коллекции настольных игр клуба (шаги 4-5).
    // Хранит список всех игр клуба и операции над ним: добавление и поиск.
    // Список закрыт (private): менять его можно только через методы сервиса —
    // это инкапсуляция. List — динамический список: он сам растёт,
    // когда мы добавляем новые игры.
    public class GameLibrary
    {
        // Приватные поля — инкапсуляция
        private List<BoardGame> _games = new List<BoardGame>();

        // Сколько игр в коллекции
        public int Count
        {
            get { return _games.Count; }
        }

        // Возвращает КОПИЮ списка игр: снаружи наш список изменить нельзя
        public List<BoardGame> GetAll()
        {
            return new List<BoardGame>(_games);
        }

        // Добавляет новую игру в коллекцию и возвращает её
        public BoardGame Add(string name, Genre genre, int minPlayers, int maxPlayers, int durationMinutes)
        {
            BoardGame game = new BoardGame(name, genre, minPlayers, maxPlayers, durationMinutes);
            _games.Add(game);
            return game;
        }

        // ================= ПОИСК (шаг 5) =================

        // Поиск по названию: игра подходит, если введённый текст содержится
        // в её названии. ToLower() делает поиск без учёта регистра,
        // чтобы «катан» находил и «Катан», и «КАТАН»
        public List<BoardGame> SearchByName(string text)
        {
            List<BoardGame> found = new List<BoardGame>();
            string lowerText = text.ToLower();
            foreach (BoardGame game in _games)
            {
                if (game.Name.ToLower().Contains(lowerText))
                    found.Add(game);
            }
            return found;
        }

        // Поиск по жанру: перечисления сравниваем напрямую через ==
        public List<BoardGame> SearchByGenre(Genre genre)
        {
            List<BoardGame> found = new List<BoardGame>();
            foreach (BoardGame game in _games)
            {
                if (game.Genre == genre)
                    found.Add(game);
            }
            return found;
        }

        // Поиск по числу игроков: «у нас собралось N человек — во что сыграем?»
        // Игра подходит, если число попадает в диапазон MinPlayers-MaxPlayers.
        // Саму проверку делает готовый метод CanPlay модели BoardGame
        public List<BoardGame> SearchByPlayers(int playerCount)
        {
            List<BoardGame> found = new List<BoardGame>();
            foreach (BoardGame game in _games)
            {
                if (game.CanPlay(playerCount))
                    found.Add(game);
            }
            return found;
        }

        // Поиск по длительности: игра подходит, если партия
        // укладывается в отведённое время
        public List<BoardGame> SearchByDuration(int maxDuration)
        {
            List<BoardGame> found = new List<BoardGame>();
            foreach (BoardGame game in _games)
            {
                if (game.DurationMinutes <= maxDuration)
                    found.Add(game);
            }
            return found;
        }
    }
}