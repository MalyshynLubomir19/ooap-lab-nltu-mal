using System;
using System.Collections.Generic;

namespace Lab1_Proxy
{
    enum UserRole
    {
        Reader,     // може лише переглядати та шукати
        Librarian   // може ще додавати та видаляти книги
    }

    // Заступник (Proxy). Реалізує той самий інтерфейс, що й BookCollection,
    // тому клієнт не знає, з ким працює. Усі виклики делегуються реальній
    // колекції, але перед цим заступник:
    //   1) перевіряє права доступу (Protection Proxy);
    //   2) перевіряє коректність даних та індексів;
    //   3) створює реальну колекцію лише при першому зверненні (Virtual Proxy);
    //   4) веде журнал звернень.
    class BookCollectionProxy : IBookCollection
    {
        private BookCollection realCollection;   // створюється не одразу
        private UserRole role;

        public BookCollectionProxy(UserRole role)
        {
            this.role = role;
        }

        public void SetRole(UserRole newRole)
        {
            role = newRole;
            Log("роль змінено на " + role);
        }

        private BookCollection Real
        {
            get
            {
                if (realCollection == null)
                {
                    realCollection = new BookCollection();
                    Log("реальну колекцію створено (перше звернення)");
                }
                return realCollection;
            }
        }

        public int Count
        {
            get { return Real.Count; }
        }

        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= Real.Count)
                {
                    Log("відмовлено: індекс " + index + " поза межами колекції (0.." + (Real.Count - 1) + ")");
                    return null;
                }
                return Real[index];
            }
        }

        public void Add(Book book)
        {
            if (!CheckLibrarian("додавання"))
                return;

            if (book == null || string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                Log("відмовлено: некоректні дані книги");
                return;
            }

            for (int i = 0; i < Real.Count; i++)
            {
                if (string.Equals(Real[i].Title, book.Title, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Real[i].Author, book.Author, StringComparison.OrdinalIgnoreCase))
                {
                    Log("відмовлено: книга " + book + " вже є в колекції");
                    return;
                }
            }

            Real.Add(book);
            Log("додано " + book);
        }

        public List<Book> FindByAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
            {
                Log("відмовлено: порожній запит пошуку");
                return new List<Book>();
            }

            List<Book> result = Real.FindByAuthor(author);
            Log("пошук за автором \"" + author + "\": знайдено " + result.Count);
            return result;
        }

        public bool Remove(string title)
        {
            if (!CheckLibrarian("видалення"))
                return false;

            bool removed = Real.Remove(title);
            if (removed)
                Log("видалено книгу \"" + title + "\"");
            else
                Log("книгу \"" + title + "\" не знайдено");
            return removed;
        }

        private bool CheckLibrarian(string operation)
        {
            if (role != UserRole.Librarian)
            {
                Log("відмовлено: " + operation + " доступне лише бібліотекарю (поточна роль: " + role + ")");
                return false;
            }
            return true;
        }

        private void Log(string message)
        {
            Console.WriteLine("  [Proxy] " + message);
        }
    }
}
