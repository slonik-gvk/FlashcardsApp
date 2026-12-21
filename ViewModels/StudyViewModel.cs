using System;
using System.Linq;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlashcardsApp.Data;
using FlashcardsApp.Models;

namespace FlashcardsApp.ViewModels
{
    public partial class StudyViewModel : ObservableObject
    {
        private readonly Queue<Card> _cardsQueue = new();
        private readonly AppDbContext _db = new();
        private readonly Action _onBack;

        [ObservableProperty]
        private Card? _currentCard;

        [ObservableProperty]
        private bool _isAnswerVisible;

        [ObservableProperty]
        private int _remainingCount;

        [ObservableProperty]
        private bool _isFinished;

        public StudyViewModel(List<Card> cards, Action onBack)
        {
            _onBack = onBack;
            foreach (var card in cards.OrderBy(_=> Random.Shared.Next()))
                _cardsQueue.Enqueue(card);

            NextCard();
        }

        [RelayCommand]
        private void ShowAnswer() => IsAnswerVisible = true;

        [RelayCommand]
        private void AnswerKnown()
        {
            if (CurrentCard == null) return;
            CurrentCard.CorrectCount++;
            _db.Cards.Update(CurrentCard);
            _db.SaveChanges();
            NextCard();
        }

        [RelayCommand]
        private void AnswerUnknown()
        {
            if (CurrentCard == null) return;
            CurrentCard.WrongCount++;
            _db.Cards.Update(CurrentCard);
            _db.SaveChanges();

            // Возвращаем в конец очереди, чтобы спросить снова
            _cardsQueue.Enqueue(CurrentCard);
            NextCard();
        }

        [RelayCommand]
        private void GoBack() => _onBack?.Invoke();

        private void NextCard()
        {
            IsAnswerVisible = false;
            if (_cardsQueue.Count > 0)
            {
                CurrentCard = _cardsQueue.Dequeue();
                RemainingCount = _cardsQueue.Count + 1;
                IsFinished = false;
            }
            else
            {
                CurrentCard = null;
                RemainingCount = 0;
                IsFinished = true;
            }
        }
    }
}
