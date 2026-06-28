namespace LMS
{
    public class Book(string title, double isbn)
    {
        private readonly string Title = title;
        private readonly double ISBN = isbn;
        private bool IsAvailable = true;

        public override string ToString()
        {
            if (IsAvailable)
                return $"{Title} Book With {ISBN} is Now {IsAvailable}";
            return $"{Title} Book With {ISBN} is Now Unfortunately {IsAvailable}";
        }

        public string GetTitle()
        {
            return Title;
        }
        public double GetISBN()
        {
            return ISBN;
        }

        public void GetStatus()
        {
            if (IsAvailable)
                Console.WriteLine($"{Title} Status is Available to be Borrowed");
            else Console.WriteLine($"{Title} Status is Not Available to be Borrowed");
        }
        public void CheckedOut()
        {
            IsAvailable = false;
        }
    }
}