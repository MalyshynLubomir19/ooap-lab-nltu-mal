using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_Proxy
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Клієнт знає лише інтерфейс IBookCollection
            BookCollectionProxy proxy = new BookCollectionProxy(UserRole.Librarian);
            IBookCollection library = proxy;

            Console.WriteLine("=== Бібліотекар додає книги ===");
            library.Add(new Book("Кобзар", "Тарас Шевченко", 1840));
            library.Add(new Book("Гайдамаки", "Тарас Шевченко", 1841));
            library.Add(new Book("Лісова пісня", "Леся Українка", 1911));
            library.Add(new Book("Тіні забутих предків", "Михайло Коцюбинський", 1911));
            library.Add(new Book("Intermezzo", "Михайло Коцюбинський", 1908));
            library.Add(new Book("Захар Беркут", "Іван Франко", 1883));
            library.Add(new Book("Кобзар", "Тарас Шевченко", 1840));   // дублікат
            library.Add(new Book("", "Невідомий", 2000));               // некоректні дані

            Console.WriteLine();
            PrintAll(library);

            Console.WriteLine();
            Console.WriteLine("=== Пошук за автором ===");
            PrintList(library.FindByAuthor("Шевченко"));
            PrintList(library.FindByAuthor("коцюбинський"));
            PrintList(library.FindByAuthor("Сковорода"));

            Console.WriteLine();
            Console.WriteLine("=== Доступ до елементів за індексом ===");
            Console.WriteLine("  library[2] = " + library[2]);
            Console.WriteLine("  library[10] = " + (library[10] == null ? "null" : library[10].ToString()));

            Console.WriteLine();
            Console.WriteLine("=== Видалення ===");
            library.Remove("Intermezzo");
            library.Remove("Енеїда");

            Console.WriteLine();
            Console.WriteLine("=== Читач намагається змінити колекцію ===");
            proxy.SetRole(UserRole.Reader);
            library.Add(new Book("Енеїда", "Іван Котляревський", 1798));
            library.Remove("Кобзар");
            PrintList(library.FindByAuthor("Франко"));   // пошук читачу дозволено

            Console.WriteLine();
            PrintAll(library);

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }

        static void PrintAll(IBookCollection library)
        {
            Console.WriteLine("--- Список книг (" + library.Count + ") ---");
            for (int i = 0; i < library.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + library[i]);
            }
        }

        static void PrintList(List<Book> books)
        {
            if (books.Count == 0)
            {
                Console.WriteLine("    (нічого не знайдено)");
                return;
            }
            foreach (Book b in books)
            {
                Console.WriteLine("    " + b);
            }
        }
    }
}
