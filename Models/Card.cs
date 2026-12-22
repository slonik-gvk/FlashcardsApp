namespace FlashcardsApp.Models // папка с шаблонами данных
{
    public class Card //Шаблон одной карточки
    {
        public int Id { get; set; } // Уникальный номер карточки
        public string Question { get; set; } = string.Empty; // Текст вопроса
        public string Answer { get; set; } = string.Empty; // Текст ответа
        public int CorrectCount { get; set; } = 0; // Сколько раз нажали 'Знаю'
        public int WrongCount { get; set; } = 0; // Сколько раз нажали незнаю

        public int DeckId { get; set; } // Номер темы, к которой относится карточка
        public Deck? Deck { get; set; } // Ссылка на тему
    }
}
