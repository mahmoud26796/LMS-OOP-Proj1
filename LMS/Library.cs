namespace LMS
{
    public class Library
    {
        private List<Book>? Books;

        public void SetBooksList(List<Book> books)
        {
            Books = books;
        }
        public void AddBook(Book book)
        {
            if (Books is not null) Books.Add(book);
            else Console.WriteLine("Please Create Your List Of Books First");
        }

        public void ListBooks()
        {
            if (Books is not null)
            {
                Console.Write("Books Available In Your Library Are: ");
                foreach (Book b in Books)
                {
                    Console.Write($" | {b.GetTitle()}");
                }
            }
            else Console.WriteLine("Books List Is Empty! Try To Create It and Insert Some New Books...");
        }

        public void SearchByTitle(string title)
        {
            bool foundFlag = false;
            if (Books is not null)
            {
                foreach (Book b in Books)
                {
                    if (b.GetTitle() == title)
                    {
                        Console.WriteLine($"{title} Found With an ISBN {b.GetISBN()}");
                        foundFlag = true;
                        break;
                    }
                }
                if (!foundFlag) Console.WriteLine($"{title} Not Found In The List");
            }
            else Console.WriteLine("Books List Is Empty! Try To Create It and Insert Some New Books...");
        }

        public void CheckOutBook(string title)
        {
            bool isFoundFlag = false;
            if (Books is not null)
            {
                foreach (Book b in Books)
                {
                    if (b.GetTitle() == title)
                    {
                        b.CheckedOut();
                        isFoundFlag = true;
                        Console.WriteLine($"{title} Checked Out For Reading...");
                        break;
                    }
                }
                if (!isFoundFlag) Console.WriteLine("Book Not Found In The List");
            }
            else Console.WriteLine("Books List Is Empty! Try To Create It and Insert Some New Books...");
        }
    }
}