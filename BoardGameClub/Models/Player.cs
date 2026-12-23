namespace BoardGameClub.Models
{
    // Player — участник клуба настольных игр.
    // Пока у игрока только имя: он будет регистрироваться во встречи (шаг 6-7)
    public class Player
    {
        // Инкапсуляция: имя хранится в приватном поле
        private string _name;

        public string Name { get { return _name; } }

        // Конструктор: вызывается при new Player(...)
        public Player(string name)
        {
            _name = name;
        }

        // Краткое описание участника
        public string GetInfo()
        {
            return _name;
        }
    }
}