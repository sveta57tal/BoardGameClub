using BoardGameClub.Models;

namespace BoardGameClub.Services
{
    // SessionHistory — сервис истории сыгранных партий клуба (шаг 7).
    // Хранит список PlayedSession — партий, которые уже прошли.
    // Каждая запись «вырастает» из встречи: PlayedSession — наследник GameMeeting,
    // поэтому берёт у встречи игру, дату и список участников
    public class SessionHistory
    {
        // Приватный список сыгранных партий — инкапсуляция
        private List<PlayedSession> _sessions = new List<PlayedSession>();

        // Сколько партий сыграно
        public int Count
        {
            get { return _sessions.Count; }
        }

        // Возвращает КОПИЮ списка: снаружи историю изменить нельзя.
        // Этот же список пригодится для статистики на следующем шаге
        public List<PlayedSession> GetAll()
        {
            return new List<PlayedSession>(_sessions);
        }

        // Записывает партию в историю: встреча становится сыгранной партией.
        // PlayedSession сам «возьмёт» из встречи игру, дату и участников —
        // нам нужно только добавить результат партии
        public PlayedSession AddFromMeeting(GameMeeting meeting, string result)
        {
            PlayedSession session = new PlayedSession(meeting, result);
            _sessions.Add(session);
            return session;
        }
    }
}