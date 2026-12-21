using Microsoft.EntityFrameworkCore;
using FlashcardsApp.Models;
using System.Collections.Generic;

namespace FlashcardsApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Deck> Decks { get; set; }
        public DbSet<Card> Cards { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=flashcards.db");
        }
    }
}
