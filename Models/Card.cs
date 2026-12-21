namespace FlashcardsApp.Models
{
    public class Card
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int CorrectCount { get; set; } = 0;
        public int WrongCount { get; set; } = 0;

        public int DeckId { get; set; }
        public Deck? Deck { get; set; }
    }
}
