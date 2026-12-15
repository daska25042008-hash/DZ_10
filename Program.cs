using BankLibrary;
namespace DZ_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[]
            {
                new Book("Война и мир", "Толстой", "Эксмо"),
                new Book("Преступление и наказание", "Достоевский", "АСТ"),
                new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
                new Book("Евгений Онегин", "Пушкин", "Азбука")
            };
            BookContainer container = new BookContainer(books);
            Console.WriteLine("Исходный список книг:");
            container.PrintBooks();
            Console.WriteLine();
            Console.WriteLine("Сортировка по названию:");
            container.Sort(BookContainer.CompareByTitle);
            container.PrintBooks();
            Console.WriteLine();
            Console.WriteLine("Сортировка по автору:");
            container.Sort(BookContainer.CompareByAuthor);
            container.PrintBooks();
            Console.WriteLine();
            Console.WriteLine("Сортировка по издательству:");
            container.Sort(BookContainer.CompareByPublisher);
            container.PrintBooks();
        }
    }
}
