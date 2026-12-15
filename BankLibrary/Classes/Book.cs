namespace BankLibrary
{
    public class Book
    {
        public string Title;
        public string Author;
        public string Publisher;
        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }
        public override string ToString()
        {
            return "Название: " + Title + ", автор: " + Author + ", издательство: " + Publisher;
        }
    }
}
