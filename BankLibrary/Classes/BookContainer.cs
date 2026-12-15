namespace BankLibrary
{
    public delegate int BookComparison(Book a, Book b);
    public class BookContainer
    {
        private Book[] books;
        public BookContainer(Book[] bookArray)
        {
            books = bookArray;
        }
        public void Sort(BookComparison comparison)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
        public void PrintBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }
        public static int CompareByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title);
        }
        public static int CompareByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author);
        }
        public static int CompareByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher);
        }
    }
}
