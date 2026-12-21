using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using FlashcardsApp.Data;
using FlashcardsApp.Models;
using System.Windows.Controls;

namespace FlashcardsApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _db = new();

        [ObservableProperty]
        private ObservableCollection<Deck> _decks = new();

        [ObservableProperty]
        private Deck? _selectedDeck;

        [ObservableProperty]
        private string _newDeckTitle = string.Empty;

        [ObservableProperty]
        private string _newQuestion = string.Empty;

        [ObservableProperty]
        private string _newAnswer = string.Empty;

        // Если null — показываем главный экран, если StudyViewModel — экран тренировки
        [ObservableProperty]
        private StudyViewModel? _activeStudyViewModel;

        public MainViewModel()
        {
            _db.Database.EnsureCreated(); // Создаст файл flashcards.db при первом запуске
            LoadDecks();
        }

        private void LoadDecks()
        {
            var list = _db.Decks.Include(d => d.Cards).ToList();
            Decks = new ObservableCollection<Deck>(list);
            if (SelectedDeck != null)
                SelectedDeck = Decks.FirstOrDefault(d => d.Id == SelectedDeck.Id);
        }

        [RelayCommand]
        private void CreateDeck()
        {
            if (string.IsNullOrWhiteSpace(NewDeckTitle)) return;

            var deck = new Deck { Title = NewDeckTitle.Trim() };
            _db.Decks.Add(deck);
            _db.SaveChanges();

            NewDeckTitle = string.Empty;
            LoadDecks();
            SelectedDeck = Decks.LastOrDefault();
        }

        [RelayCommand]
        private void AddCard()
        {
            if (SelectedDeck == null || string.IsNullOrWhiteSpace(NewQuestion) || string.IsNullOrWhiteSpace(NewAnswer))
                return;

            var card = new Card
            {
                Question = NewQuestion.Trim(),
                Answer = NewAnswer.Trim(),
                DeckId = SelectedDeck.Id
            };

            _db.Cards.Add(card);
            _db.SaveChanges();

            NewQuestion = string.Empty;
            NewAnswer = string.Empty;
            LoadDecks();
        }
        [RelayCommand]
        private void DeleteCard(Card? card)
        {
            if (card == null) return;

            _db.Cards.Remove(card); // Вот тут
            _db.SaveChanges();
            LoadDecks();
        }

        [RelayCommand]
        private void StartStudy()
        {
            if (SelectedDeck == null || SelectedDeck.Cards.Count == 0) return;

            ActiveStudyViewModel = new StudyViewModel(
                SelectedDeck.Cards.ToList(),
                onBack: () =>
                {
                    ActiveStudyViewModel = null;
                    LoadDecks();
                });
        }
    }
}
