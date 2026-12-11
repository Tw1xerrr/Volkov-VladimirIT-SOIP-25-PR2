using System;
using System.Net;
using System.Collections.Generic;

class Book
{
    public int ld { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
}

class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>()
        {
            new Book { ld = 1, Title = "Война и мир", Author = "Толстой" },
            new Book { ld = 2, Title = "Приступление и наказание", Author = "Достоевский" },
            new Book { ld = 3, Title = "Мастер и Маргарита", Author = "Булгаков" },
            new Book { ld = 4, Title = "Капитанская дочка", Author = "Пушкин" },
        };

        Dictionary<int, string> issuedBooks = new Dictionary<int, string>();

        issuedBooks.Add(1, "Алексей");
        issuedBooks.Add(3, "Мария");

        HashSet<string> readers = new HashSet<string>();
        readers.Add("Алексей");
        readers.Add("Мария");
        readers.Add("Алексей");
        readers.Add("Иван");

        Console.WriteLine("Каталог книг");

        foreach (Book book in books)
        {
            Console.WriteLine(book.ld + "." + book.Title + "-" + book.Author);
        }
        Console.WriteLine("Выданные книги");

        foreach (var item in issuedBooks)
        {
            Console.WriteLine("Книга ID" + item.Key + "Выданна читателю " + item.Value);
        }
        Console.WriteLine("Уникальные читатели");

        foreach (string reader in readers)
        { Console.WriteLine(reader); }

    }
}



