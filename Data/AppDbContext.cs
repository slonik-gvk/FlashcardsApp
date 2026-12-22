using Microsoft.EntityFrameworkCore; // Инструмент для работы с базой данных
using FlashcardsApp.Models; //Подключаем шаблоны Deck и Card
using System.Collections.Generic;

namespace FlashcardsApp.Data // Папка для работы с базой
{
    public class AppDbContext : DbContext // Класс для связи программы с файлом базы данных
    {
        public DbSet<Deck> Decks { get; set; } // Таблица с темами
        public DbSet<Card> Cards { get; set; } // Таблица с карточками

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // Настройка подключения
        {
            optionsBuilder.UseSqlite("Data Source=flashcards.db"); // Сохраняем всё в файл flashcards.ви
        }
    }
}
