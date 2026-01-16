namespace books
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("Мастер и маргарита", "Булгаков", 1967);
            book.DisplayInfo();
        }
    }
}