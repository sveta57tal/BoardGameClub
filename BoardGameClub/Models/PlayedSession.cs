namespace BoardGameClub.Models
{
    // PlayedSession — сыгранная партия (запись в историю клуба).
    // Наследник GameMeeting: берёт у встречи игру, дату и участников,
    // добавляет результат партии и свой формат вывода (полиморфизм)
    public class PlayedSession : GameMeeting
    {
        // Результат партии, например: «Победила Маша»
        private string _result;

        public string Result { get { return _result; } }

        // Конструктор: партия «вырастает» из запланированной встречи.
        // : base(...) вызывает защищённый конструктор базового класса
        // и передаёт ему игру, дату и список участников встречи
        public PlayedSession(GameMeeting meeting, string result)
            : base(meeting.Game, meeting.Date, meeting.Participants)
        {
            _result = result;
        }

        // Переопределение описания: у сыгранной партии свой формат
        public override string GetInfo()
        {
            string names = "";
            foreach (Player p in Participants)
            {
                if (names != "")
                    names += ", ";
                names += p.Name;
            }

            if (names == "")
                names = "без участников";

            return $"[сыграно] {Date.ToString("dd.MM.yyyy")} — {Game.Name} — участников: {ParticipantsCount} — результат: {_result}";
        }
    }
}