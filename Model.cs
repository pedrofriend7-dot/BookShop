using System.Collections.Generic;

public partial class Book
{
    public string Author { get; set; }
    public string Title { get; set; }
    public string Publisher { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
}

public partial class Request
{
    public string Customer { get; set; }
    public string Author { get; set; }
    public string Title { get; set; }
}

public partial class Store
{
    public List<Book> Books { get; set; }
    public List<Request> Waiting { get; set; }
    public List<Request> Notices { get; set; }
}
