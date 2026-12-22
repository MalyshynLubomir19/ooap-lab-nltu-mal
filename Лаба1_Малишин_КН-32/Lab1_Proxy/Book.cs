using System;

namespace Lab1_Proxy
{
    // Книга - звичайний клас з даними
    class Book
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int Year { get; private set; }

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public override string ToString()
        {
            return "\"" + Title + "\" - " + Author + " (" + Year + ")";
        }
    }
}
