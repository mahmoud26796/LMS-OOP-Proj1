namespace LMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Book b1 = new("Harry Potter", 123.0);
            Book b2 = new("Comic Book", 456.0);
            Book b3 = new("Python Black Hat", 789.0);
            Library library = new();
            List<Book> books = [];
            library.SetBooksList(books);
            library.AddBook(b1);
            library.AddBook(b2);
            library.AddBook(b3);
            library.ListBooks();
            Console.WriteLine();
            library.SearchByTitle("Jumanji");
            library.SearchByTitle("Python Black Hat");
            // Console.WriteLine(b1.GetTitle() == "Harry Potter");
            b1.GetStatus();
            library.CheckOutBook("Harry Potter");
            b1.GetStatus();
        }
    }
}