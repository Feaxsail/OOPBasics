using System;

namespace OOPBasics
{
    public class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public bool IsAvailable;


        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестен";
            Year = 0;
            IsAvailable = false;
        }

        public Book(string title, string author, int year, bool isAvailable)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            this.IsAvailable = isAvailable;
        }

        public void PrintInfo()
        {
            string available = IsAvailable ? "Да" : "Нет";
            Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {available}");
        }
    }
}