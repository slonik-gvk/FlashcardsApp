using System.Collections.Generic;

namespace FlashcardsApp.Models
{
    public class Deck
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<Card> Cards { get; set; } = new();
    }
}
