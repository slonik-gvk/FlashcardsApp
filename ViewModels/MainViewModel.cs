using System.Collections.ObjectModel; // Список, который сам обновляет экран при изменениях
using System.Linq; // Инструмент для поиска в списках
using CommunityToolkit.Mvvm.ComponentModel; // Инструмент для обновления экрана
using CommunityToolkit.Mvvm.Input; // Инструмент для работы кнопок
using Microsoft.EntityFrameworkCore; // Нужно для загрузки карточек вместе с темами
using FlashcardsApp.Data; // Подключаем базу данных
using FlashcardsApp.Models; // Подключаем шаблоны Deck и Card

namespace FlashcardsApp.ViewModels // Папка с логикой экранов
{
    public partial class MainViewModel : ObservableObject // Логика главного окна
    {
        private readonly AppDbContext _db = new(); // Подключение к базе данных

        [ObservableProperty] // Обновляет список тем на экране
        private ObservableCollection<Deck> _decks = new(); // Список всех тем

        [ObservableProperty] // Обновляет экран при клике на тему
        private Deck? _selectedDeck; // Выбранная сейчас тема

        [ObservableProperty] // Связь с полем ввода названия темы
        private string _newDeckTitle = string.Empty; // Текст новой темы

        [ObservableProperty] // Связь с полем ввода вопроса
        private string _newQuestion = string.Empty; // Текст нового вопроса

        [ObservableProperty] // Связь с полем ввода ответа
        private string _newAnswer = string.Empty; // Текст нового ответа

        [ObservableProperty] // Переключает между главным экраном и тренировкой
        private StudyViewModel? _activeStudyViewModel; // Активный экран тренировки (если null — открыт главный экран)

        public MainViewModel() // Запускается при старте программы
        {
            _db.Database.EnsureCreated(); // Создаёт файл базы данных, если его ещё нет
            LoadDecks(); // Загружает темы на экран
        }

        private void LoadDecks() // Загрузка тем и карточек из базы
        {
            var list = _db.Decks.Include(d => d.Cards).ToList(); // Берём все темы вместе с их карточками
            Decks = new ObservableCollection<Deck>(list); // Выводим их в список на экран

            if (SelectedDeck != null) // Если тема была выбрана
                SelectedDeck = Decks.FirstOrDefault(d => d.Id == SelectedDeck.Id); // Оставляем её выбранной
        }

        [RelayCommand] // Привязка к кнопке "+ Создать тему"
        private void CreateDeck()
        {
            if (string.IsNullOrWhiteSpace(NewDeckTitle)) return; // Если название пустое — ничего не делаем

            var deck = new Deck { Title = NewDeckTitle.Trim() }; // Создаём новую тему
            _db.Decks.Add(deck); // Добавляем её в базу
            _db.SaveChanges(); // Сохраняем файл

            NewDeckTitle = string.Empty; // Очищаем поле ввода
            LoadDecks(); // Обновляем список тем на экране
            SelectedDeck = Decks.LastOrDefault(); // Выделяем новую тему
        }

        [RelayCommand] // Привязка к кнопке "Сохранить карточку"
        private void AddCard()
        {
            // Если тема не выбрана или не заполнен вопрос/ответ — выходим
            if (SelectedDeck == null || string.IsNullOrWhiteSpace(NewQuestion) || string.IsNullOrWhiteSpace(NewAnswer))
                return;

            var card = new Card // Создаём новую карточку
            {
                Question = NewQuestion.Trim(), // Записываем вопрос
                Answer = NewAnswer.Trim(), // Записываем ответ
                DeckId = SelectedDeck.Id // Привязываем к выбранной теме
            };

            _db.Cards.Add(card); // Добавляем карточку в базу
            _db.SaveChanges(); // Сохраняем файл

            NewQuestion = string.Empty; // Очищаем поле вопроса
            NewAnswer = string.Empty; // Очищаем поле ответа
            LoadDecks(); // Обновляем список карточек на экране
        }

        [RelayCommand] // Привязка к кнопке удаления "✕"
        private void DeleteCard(Card? card)
        {
            if (card == null) return; // Если карточка не передалась — выходим

            _db.Cards.Remove(card); // Удаляем карточку из базы
            _db.SaveChanges(); // Сохраняем изменения
            LoadDecks(); // Обновляем список на экране
        }

        [RelayCommand] // Привязка к кнопке "Начать учить карточки"
        private void StartStudy()
        {
            // Если тема не выбрана или в ней 0 карточек — не запускаем
            if (SelectedDeck == null || SelectedDeck.Cards.Count == 0) return;

            // Открываем экран тренировки и передаём ему карточки
            ActiveStudyViewModel = new StudyViewModel(
                SelectedDeck.Cards.ToList(),
                onBack: () => // Что сделать при нажатии "Назад"
                {
                    ActiveStudyViewModel = null; // Закрыть тренировку и показать главный экран
                    LoadDecks(); // Обновить данные из базы
                });
        }
    }
}