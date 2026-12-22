using System;
using System.Collections.Generic;

namespace Lab1_Proxy
{
    // Спільний інтерфейс для реальної колекції та заступника (Subject)
    interface IBookCollection
    {
        int Count { get; }
        Book this[int index] { get; }

        void Add(Book book);
        List<Book> FindByAuthor(string author);
        bool Remove(string title);
    }
}
