using System;

class StoreTest
{
    static int failures;

    static Request Order(string customer, string title = "Дубровский")
    {
        return new Request { Customer = customer, Author = "Пушкин", Title = title };
    }

    static Book BookData(string author = "пушкин", decimal price = 100)
    {
        return new Book { Author = author, Title = "Дубровский",
            Publisher = "Изд", Year = 2021, Price = price };
    }

    static bool Missing()
    {
        var store = new Store();

        bool found = store.Order(Order("А"));

        return !found && store.Waiting.Count == 1;
    }

    static bool Author()
    {
        var store = new Store();
        store.Order(Order("А"));
        store.Order(Order("Б"));
        store.Order(Order("В", "Метель"));

        var ready = store.Receive(BookData("Другой"));

        return ready.Count == 0 && store.Waiting.Count == 3;
    }

    static bool Notify()
    {
        var store = new Store();
        store.Order(Order("А"));
        store.Order(Order("Б"));
        store.Order(Order("В", "Метель"));

        var ready = store.Receive(BookData());

        return ready.Count == 2 && ready[0].Customer == "А"
            && ready[1].Customer == "Б" && store.Notices.Count == 2
            && store.Waiting.Count == 1 && store.Waiting[0].Customer == "В";
    }

    static bool Available()
    {
        var store = new Store();
        store.Order(Order("В", "Метель"));
        store.Receive(BookData());

        bool found = store.Order(Order("Г"));

        return found && store.Waiting.Count == 1;
    }

    static bool Repeat()
    {
        var store = new Store();
        store.Order(Order("А"));
        store.Order(Order("Б"));
        store.Receive(BookData());

        var ready = store.Receive(BookData());

        return ready.Count == 0 && store.Notices.Count == 2;
    }

    static bool Empty()
    {
        var store = new Store();

        try { store.Order(Order(" ")); }
        catch (ArgumentException) { return store.Waiting.Count == 0; }

        return false;
    }

    static bool Price()
    {
        var store = new Store();

        try { store.Receive(BookData(price: -1)); }
        catch (ArgumentException) { return store.Books.Count == 0; }

        return false;
    }

    static void Check(Func<bool> test)
    {
        bool passed;
        try { passed = test(); }
        catch (Exception error)
        {
            Console.WriteLine(error.Message);
            passed = false;
        }
        if (!passed) failures++;
        Console.WriteLine("{0} {1}", passed ? "." : "E", test.Method.Name);
    }

    static int Main()
    {
        Check(Missing);
        Check(Author);
        Check(Notify);
        Check(Available);
        Check(Repeat);
        Check(Empty);
        Check(Price);
        return failures;
    }
}
