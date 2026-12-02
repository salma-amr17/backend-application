namespace TaskCsharp5 {
    enum Genre {
        Fiction,
        NonFiction,
        Science
    }

    class Book {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre BookGenre { get; set; }
    }

    internal class Program {
        static void Main(string[] args) {
            Book b = new Book();

            // 1
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?
            // Console.WriteLine(b.password); // compile error because password is private and only accessible inside Book

            // 2
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            // Why?
            Console.WriteLine(b.copiesInStock); // yes it compiles because Main and Book are in the same project (assembly)

            // 3
            // Add a public string Title; field to Book. Set it and print it from Main.
            b.Title = "Clean Code";
            Console.WriteLine(b.Title);

            // 4
            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            // assign it Genre.Science, and print it.
            b.BookGenre = Genre.Science;
            Console.WriteLine(b.BookGenre);

            // 5
            // Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            // 6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            Genre g1 = (Genre)genreNumber;
            Console.WriteLine(g1);

            // 7
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Genre genre = Genre.Fiction;
            string genreStr = genre.ToString();
            Console.WriteLine(genreStr);

            // 8
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            // print the result.
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);

            // 9
            // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            // attempt the conversion. Print "Unknown genre" if it fails.
            string invalidText = "Mystery";
            if (Enum.TryParse(invalidText, out Genre result)) {
                Console.WriteLine(result);
            } else {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}