using System.Collections.Generic; //Для работы со списками 

namespace FlashcardsApp.Models // Папка с шаблонами данных 
{
    public class Deck // Шаблон темы(Колоды)
    {
        public int Id { get; set; } //Уникальный номер темы в базе
        public string Title { get; set; } = string.Empty; //Название темы
        public List<Card> Cards { get; set; } = new(); //Список всех карточек внутри этой темы
    }
}
