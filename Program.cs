using System;
using System.IO;
using System.Xml.Serialization;
using System.Globalization;
using System.Text;

class Program
{
    const string FileName = "store.xml";
    static readonly XmlSerializer Xml = new XmlSerializer(typeof(Store));

    static Store Load()
    {
        if (!File.Exists(FileName)) return new Store();
        using (var file = File.OpenRead(FileName))
            return (Store)Xml.Deserialize(file);
    }

    static void Save(Store store)
    {
        string temp = FileName + ".tmp";
        using (var file = File.Create(temp))
            Xml.Serialize(file, store);
        if (File.Exists(FileName)) File.Replace(temp, FileName, null);
        else File.Move(temp, FileName);
    }

    static string Read(string label)
    {
        Console.Write(label + " > ");
        string value = Console.ReadLine();
        if (value == null) throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Пустое поле.");
        return value.Trim();
    }

    static void Receive(Store store)
    {
        var book = new Book();
        book.Author = Read("Автор");
        book.Title = Read("Название");
        book.Publisher = Read("Издательство");
        book.Year = int.Parse(Read("Год"));
        book.Price = decimal.Parse(Read("Цена").Replace(',', '.'),
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        var ready = store.Receive(book);
        Save(store);
        Console.WriteLine("Книга добавлена.");
        foreach (var item in ready)
            Console.WriteLine("{0}, поступила книга «{1}»", item.Customer, item.Title);
    }

    static void Order(Store store)
    {
        string customer = Read("Покупатель");
        do
        {
            var item = new Request { Customer = customer, Author = Read("Автор"), Title = Read("Название") };
            if (store.Order(item)) Console.WriteLine("Есть в наличии.");
            else
            {
                Save(store);
                Console.WriteLine("Заявка сохранена. Ожидайте оповещения.");
            }
        } while (Read("Добавить ещё книгу? 1 — да, 0 — нет") == "1");
    }

    static void ShowNotices(Store store)
    {
        string name = Read("Покупатель");
        var notices = store.Notices.FindAll(n => string.Equals(n.Customer, name, StringComparison.OrdinalIgnoreCase));
        if (notices.Count == 0) Console.WriteLine("Оповещений нет.");
        foreach (var n in notices)
            Console.WriteLine("Поступила книга «{0}», автор {1}", n.Title, n.Author);
    }

    static void Main()
    {
        Console.InputEncoding = new UTF8Encoding(false);
        Console.OutputEncoding = new UTF8Encoding(false);
        while (true)
        {
            try
            {
                Console.WriteLine("1 Каталог   2 Заявка   3 Поступление   4 Оповещения   0 Выход");
                string choice = Console.ReadLine();
                if (choice == null || choice == "0") return;
                Store store = Load();
                switch (choice)
                {
                    case "1":
                        if (store.Books.Count == 0) Console.WriteLine("Каталог пуст.");
                        foreach (var b in store.Books)
                            Console.WriteLine("{0} — {1}, {2}, {3}, {4:F2}", b.Author, b.Title, b.Publisher, b.Year, b.Price);
                        break;
                    case "2": Order(store); break;
                    case "3": Receive(store); break;
                    case "4": ShowNotices(store); break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
            catch (EndOfStreamException) { return; }
            catch (ArgumentException e) { Console.WriteLine(e.Message); }
            catch (FormatException) { Console.WriteLine("Неверный формат числа."); }
            catch (OverflowException) { Console.WriteLine("Слишком большое число."); }
            catch (IOException e) { Console.WriteLine(e.Message); }
            catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); }
            catch (InvalidOperationException e) { Console.WriteLine(e.Message); return; }
        }
    }
}
