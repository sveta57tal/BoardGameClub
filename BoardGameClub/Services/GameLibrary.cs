using BoardGameClub.Models;

namespace BoardGameClub.Services
{
    // GameLibrary — сервис коллекции настольных игр клуба (шаг 4).
    // Хранит список всех игр клуба и операции над ним.
    // Список закрыт (private): менять его можно только через методы сервиса —
    // это инкапсуляция. List<BoardGame> — динамический список: он сам растёт,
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
    }
}