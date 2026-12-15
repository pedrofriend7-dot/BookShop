using System;
using System.Collections.Generic;

public partial class Store
{
    public Store()
    {
        Books = new List<Book>();
        Waiting = new List<Request>();
        Notices = new List<Request>();
    }

    private static bool Matches(Book book, Request request)
    {
        return string.Equals(book.Author.Trim(), request.Author.Trim(), StringComparison.OrdinalIgnoreCase)
            && string.Equals(book.Title.Trim(), request.Title.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static void Required(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Заполните все поля.");
    }

    public bool Order(Request request)
    {
        Required(request.Customer);
        Required(request.Author);
        Required(request.Title);
        if (Books.Exists(book => Matches(book, request)))
            return true;

        Waiting.Add(request);
        return false;
    }

    public List<Request> Receive(Book book)
    {
        Required(book.Author);
        Required(book.Title);
        Required(book.Publisher);
        if (book.Year < 1 || book.Year > 9999 || book.Price < 0)
            throw new ArgumentException("Недопустимый год или цена.");

        Books.Add(book);
        var ready = Waiting.FindAll(request => Matches(book, request));
        Waiting.RemoveAll(request => Matches(book, request));
        Notices.AddRange(ready);
        return ready;
    }
}
