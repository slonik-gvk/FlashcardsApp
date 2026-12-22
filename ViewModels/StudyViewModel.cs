using System; 
using System.Collections.Generic; // Нужно для списков и очереди
using System.Linq; // Нужно для перемешивания карточек
using CommunityToolkit.Mvvm.ComponentModel; // Инструмент для обновления экрана
using CommunityToolkit.Mvvm.Input; // Инструмент для работы кнопок
using FlashcardsApp.Data; // Подключаем базу данных
using FlashcardsApp.Models; // Подключаем шаблоны Deck и Card

namespace FlashcardsApp.ViewModels // Папка с логикой экранов
{
    public partial class StudyViewModel : ObservableObject // Логика экрана тренировки
    {
        private readonly Queue<Card> _cardsQueue = new(); // Очередь карточек на текущую тренировку
        private readonly AppDbContext _db = new(); // Подключение к базе данных
        private readonly Action _onBack; // Действие для возврата назад

        [ObservableProperty] // Автоматически обновляет экран при смене карточки
        private Card? _currentCard; // Карточка, которая сейчас на экране

        [ObservableProperty] // Обновляет экран при показе/скрытии ответа
        private bool _isAnswerVisible; // Виден ли сейчас ответ (да/нет)

        [ObservableProperty] // Обновляет цифру счётчика на экране
        private int _remainingCount; // Сколько карточек осталось

        [ObservableProperty] // Переключает на финальный экран в конце
        private bool _isFinished; // Закончилась ли тренировка (да/нет)

        public StudyViewModel(List<Card> cards, Action onBack) // Запуск тренировки
        {
            _onBack = onBack; // Запоминаем, как вернуться назад

            var shuffledCards = cards.OrderBy(_ => Random.Shared.Next()); // Перемешиваем карточки случайно

            foreach (var card in shuffledCards) // Берём каждую перемешанную карточку
                _cardsQueue.Enqueue(card); // Кладём её в очередь

            NextCard(); // Показываем первую карточку
        }

        [RelayCommand] // Привязка к кнопке "Показать ответ"
        private void ShowAnswer() => IsAnswerVisible = true; // Делаем ответ видимым

        [RelayCommand] // Привязка к кнопке "Знаю"
        private void AnswerKnown()
        {
            if (CurrentCard == null) return; // Если карточки нет — выходим
            CurrentCard.CorrectCount++; // Прибавляем +1 к правильным ответам
            _db.Cards.Update(CurrentCard); // Готовим обновление в базе
            _db.SaveChanges(); // Сохраняем в файл
            NextCard(); // Берём следующую карточку (эту в очередь не возвращаем)
        }

        [RelayCommand] // Привязка к кнопке "Не знаю"
        private void AnswerUnknown()
        {
            if (CurrentCard == null) return; // Если карточки нет — выходим
            CurrentCard.WrongCount++; // Прибавляем +1 к ошибкам
            _db.Cards.Update(CurrentCard); // Готовим обновление в базе
            _db.SaveChanges(); // Сохраняем в файл

            _cardsQueue.Enqueue(CurrentCard); // Возвращаем карточку в конец очереди, чтобы спросить снова
            NextCard(); // Берём следующую карточку
        }

        [RelayCommand] // Привязка к кнопке "Назад"
        private void GoBack() => _onBack?.Invoke(); // Возвращаемся на главный экран

        private void NextCard() // Переход к следующей карточке
        {
            IsAnswerVisible = false; // Прячем ответ

            if (_cardsQueue.Count > 0) // Если в очереди ещё есть карточки
            {
                CurrentCard = _cardsQueue.Dequeue(); // Достаём следующую из очереди
                RemainingCount = _cardsQueue.Count + 1; // Считаем, сколько осталось
                IsFinished = false; // Тренировка ещё идёт
            }
            else // Если очередь пуста
            {
                CurrentCard = null; // Убираем карточку
                RemainingCount = 0; // Осталось 0
                IsFinished = true; // Показываем экран "Все карточки изучены"
            }
        }
    }
}
