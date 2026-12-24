using BoardGameClub.Models;

namespace BoardGameClub.Services
{
    // MeetingService — сервис игровых встреч клуба (шаг 6).
    // Хранит список всех запланированных встреч и операции над ним:
    // создание встречи и регистрация участников.
    // Встречи хранятся отдельно от игр: у клуба две «базы» —
    // коллекция игр (GameLibrary) и расписание встреч (MeetingService).
    public class MeetingService
    {
        // Приватный список встреч — инкапсуляция
        private List<GameMeeting> _meetings = new List<GameMeeting>();

        // Сколько встреч запланировано
        public int Count
        {
            get { return _meetings.Count; }
        }

        // Возвращает КОПИЮ списка встреч: снаружи наш список изменить нельзя
        public List<GameMeeting> GetAll()
        {
            return new List<GameMeeting>(_meetings);
        }

        // Создаёт новую встречу для игры и даты и возвращает её.
        // Дату собираем из трёх чисел (день, месяц, год). Если такой даты
        // не существует (например, 31 февраля), конструктор DateTime выбросит
        // техническую ошибку ArgumentOutOfRangeException. Перехватываем её здесь
        // и превращаем в понятную InvalidOperationException — Program умеет
        // показывать такие ошибки пользователю как обычное сообщение
        public GameMeeting Create(BoardGame game, int day, int month, int year)
        {
            DateTime date;
            try
            {
                date = new DateTime(year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new InvalidOperationException("Такой даты не существует, проверьте день, месяц и год.");
            }
            GameMeeting meeting = new GameMeeting(game, date);
            _meetings.Add(meeting);
            return meeting;
        }

        // Возвращает встречу по номеру в списке.
        // Пользователь видит встречи с 1, поэтому в Program передаём номер минус 1.
        // Проверка на всякий случай: если номер вне списка — понятная ошибка
        public GameMeeting GetAt(int index)
        {
            if (index < 0 || index >= _meetings.Count)
                throw new InvalidOperationException("Встречи с таким номером нет.");
            return _meetings[index];
        }

        // Регистрирует игрока на встречу по имени.
        // Сервис сам создаёт объект Player и передаёт его модели.
        // Возвращает true — зарегистрирован, false — такое имя уже в списке
        // (повторную регистрацию запрещает сама модель GameMeeting)
        public bool RegisterParticipant(GameMeeting meeting, string playerName)
        {
            Player player = new Player(playerName);
            return meeting.RegisterParticipant(player);
        }
    }
}