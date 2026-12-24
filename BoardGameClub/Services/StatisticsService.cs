using BoardGameClub.Models;

namespace BoardGameClub.Services
{
    // StatisticsService — сервис статистики клуба (шаг 8).
    // Особенность: этот сервис НИЧЕГО не хранит. Он берёт готовые данные
    // из других сервисов (коллекцию игр и историю партий) и считает популярность.
    // Data передаются в методы как параметры — так сервис не зависит от того,
    // где именно данные хранятся
    public class StatisticsService
    {
        // Рейтинг игр: сколько партий сыграно в каждую игру коллекции.
        // Возвращает список GameStat, отсортированный по убыванию популярности.
        // Игры, в которые не играли, тоже попадают в рейтинг — с нулём,
        // чтобы было видно «мертвые» игры коллекции
        public List<GameStat> GameRating(List<BoardGame> games, List<PlayedSession> sessions)
        {
            List<GameStat> rating = new List<GameStat>();
            foreach (BoardGame game in games)
            {
                int count = 0;
                foreach (PlayedSession s in sessions)
                {
                    // Сравниваем игры по ссылке (==): каждая игра создана
                    // один раз при добавлении, и в истории лежит именно этот объект
                    if (s.Game == game)
                        count++;
                }
                rating.Add(new GameStat(game, count));
            }
            // Сортируем по убыванию числа партий (пузырьком — просто и наглядно):
            // если левая строка популярнее правой, меняем их местами
            for (int i = 0; i < rating.Count - 1; i++)
            {
                for (int j = 0; j < rating.Count - 1 - i; j++)
                {
                    if (rating[j].Count < rating[j + 1].Count)
                    {
                        GameStat tmp = rating[j];
                        rating[j] = rating[j + 1];
                        rating[j + 1] = tmp;
                    }
                }
            }
            return rating;
        }

        // Сколько партий сыграно в каждом жанре.
        // Возвращает массив из 5 чисел — по одному на значение перечисления Genre:
        // индекс 0 = Strategy, 1 = Family, 2 = Cooperative, 3 = Party, 4 = Card.
        // (int)genre — обратное преобразование к тому, что мы делали в ReadGenre,
        // где жанр получали из числа: (Genre)(number - 1)
        public int[] GenreCounts(List<PlayedSession> sessions)
        {
            int[] counts = new int[5];
            foreach (PlayedSession s in sessions)
            {
                counts[(int)s.Game.Genre]++;
            }
            return counts;
        }

        // Самая популярная игра — первая строка отсортированного рейтинга
        public GameStat MostPopularGame(List<BoardGame> games, List<PlayedSession> sessions)
        {
            List<GameStat> rating = GameRating(games, sessions);
            if (rating.Count == 0)
                return null;
            return rating[0];
        }

        // Самый популярный жанр: находим максимум в массиве счётчиков
        public Genre MostPopularGenre(List<PlayedSession> sessions)
        {
            int[] counts = GenreCounts(sessions);
            int maxIndex = 0;
            for (int i = 1; i < counts.Length; i++)
            {
                if (counts[i] > counts[maxIndex])
                    maxIndex = i;
            }
            return (Genre)maxIndex;
        }
    }
}