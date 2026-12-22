using System;
using System.Collections.Generic;

namespace Lab1_Proxy
{
    // Реальна колекція книг (RealSubject / Service).
    // Тільки зберігає книги, ніяких перевірок тут немає.
    class BookCollection : IBookCollection
    {
        private List<Book> books = new List<Book>();

        public int Count
        {
            get { return books.Count; }
        }

        public Book this[int index]
        {
            get { return books[index]; }
        }

        public void Add(Book book)
        {
            books.Add(book);
        }

        public List<Book> FindByAuthor(string author)
        {
            List<Book> result = new List<Book>();
            foreach (Book b in books)
            {
                if (b.Author.IndexOf(author, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.Add(b);
            }
            return result;
        }

        public bool Remove(string title)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (string.Equals(books[i].Title, title, StringComparison.OrdinalIgnoreCase))
                {
                    books.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}
