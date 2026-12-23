namespace BoardGameClub.Models
{
    // GameMeeting — запланированная игровая встреча в клубе настольных игр.
    // Базовый класс клубных событий: игра, дата и участники.
    // Для сыгранной партии есть класс-наследник PlayedSession (переопределяет GetInfo)
    public class GameMeeting
    {
        // Приватные поля — инкапсуляция
        private BoardGame _game;
        private DateTime _date;
        private List<Player> _participants;

        // Свойства только для чтения
        public BoardGame Game { get { return _game; } }
        public DateTime Date { get { return _date; } }

        // Список участников отдаём наружу только на чтение:
        // регистрация новых участников — строго через метод RegisterParticipant
        public List<Player> Participants { get { return _participants; } }

        // Сколько участников зарегистрировано
        public int ParticipantsCount
        {
            get { return _participants.Count; }
        }

        // Конструктор: встреча создаётся для конкретной игры и даты
        public GameMeeting(BoardGame game, DateTime date)
        {
            _game = game;
            _date = date;
            _participants = new List<Player>();
        }

        // Защищённый конструктор для класса-наследника:
        // PlayedSession передаёт в него уже собранный список участников
        protected GameMeeting(BoardGame game, DateTime date, List<Player> participants)
        {
            _game = game;
            _date = date;
            _participants = participants;
        }

        // Регистрирует участника встречи.
        // Возвращает true — зарегистрирован, false — этот игрок уже в списке
        public bool RegisterParticipant(Player player)
        {
            foreach (Player p in _participants)
            {
                if (p.Name == player.Name)
                    return false; // повторная регистрация запрещена
            }

            _participants.Add(player);
            return true;
        }

        // Описание встречи. virtual — наследник меняет формат вывода
        public virtual string GetInfo()
        {
            string names = "";
            foreach (Player p in _participants)
            {
                if (names != "")
                    names += ", ";
                names += p.Name;
            }

            if (names == "")
                names = "пока никого";

            return $"{_date.ToString("dd.MM.yyyy")} — {_game.Name} ({_game.Genre}) — участников: {_participants.Count} ({names})";
        }
    }
}