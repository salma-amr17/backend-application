
using System.Drawing;
using System.Reflection;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Csharp {

    internal class Program {

        public static void PrintWelcomeMessage() {
            Console.WriteLine("Welcome to the Library!");
        }

        public static void PrintBookTitle(string title) {
            Console.WriteLine($"Book title: {title}");
        }


        public static void AddBonusPages(int pages) {
            pages += 50;
        }

        public static void ApplyDiscount(double[] prices) {
            prices[0] -= 5;
        }

        public static void AddBonusPages2(ref int pages) {
            pages += 50;
        }

        public static void ReplaceArray(ref double[] prices) {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        public static bool TryGetPrice(string title, out double price) {
            if (title == "Clean Code") {
                price = 25.5;
                return true;
            }
            price = 0;
            return false;
        }

        public static void PrintBookInfo(string title, int pages = 300) {
            Console.WriteLine($"book {title} has {pages} pages");
        }

        public static void PrintAllTitles(params string[] titles) {
            foreach (string book in titles) {
                Console.WriteLine(book);
            }
        }
        static void Main(string[] args) {
            //            Create a one - dimensional array double[] prices with the values 25.5, 40.0, 33.75.Print
            //            the second price(index 1).

            double[] prices = { 25.5, 40.4, 33.75 };
            Console.WriteLine(prices[1]);
            Console.WriteLine("*********************************");

            //            Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //            shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

            int[,] shelfCopies = new int[2, 2];
            shelfCopies[0, 0] = 3;
            shelfCopies[0, 1] = 5;
            shelfCopies[1, 0] = 1;
            shelfCopies[1, 1] = 4;

            Console.WriteLine(shelfCopies[1, 0]);
            Console.WriteLine("*********************************");

            //            Write a method called PrintWelcomeMessage that takes no parameters and prints
            //            "Welcome to the Library!".Call it from Main.

            PrintWelcomeMessage();
            Console.WriteLine("*********************************");


            //            Write a method PrintBookTitle(string title) that prints "Book title: " + title.Call it with
            //            "Clean Code".

            PrintBookTitle("Clean Code");
            Console.WriteLine("*********************************");

            //            Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //            int pages = 400; and print pages afterward. What do you expect to see, and why?

            int pages = 100;
            AddBonusPages(pages);
            Console.WriteLine(pages);// output will be 100 it will not change because we passed it by value
            Console.WriteLine("*********************************");


            //            Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
            //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //see, and why?

            double[] prices_ = { 25.5, 40.0 };
            Console.WriteLine(prices[0]); // it will print 20.5 because array is ref type and
                                          // we passed it's refernece so changes will be applied
            Console.WriteLine("*********************************");

            //            Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //            Call it and print pages afterward. How is the result different from question 5 ?

            int pages2 = 100;
            AddBonusPages2(ref pages2);
            Console.WriteLine(pages2); // it will be 150 because we passed the reference not the value
            Console.WriteLine("*********************************");

            //            Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //            new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
            //            afterward.
            double[] prices__ = { 2.4, 5.7 };
            ReplaceArray(ref prices__);
            Console.WriteLine(prices__.Length); // it will change bc we make it refer to a 
                                                // completely different array

            Console.WriteLine("*********************************");

            //            Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            //            price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            //            and print the price if found

            bool ok = TryGetPrice("Clean Code", out double price);
            Console.WriteLine(price);

            Console.WriteLine("*********************************");

            //            Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
            //it once with only a title, and once passing both a title and pages.

            PrintBookInfo("clean code");
            PrintBookInfo("clean code", 300);

            Console.WriteLine("*********************************");

            //            Using the PrintBookInfo method from the question above, call it by naming the
            //            parameters, passing pages before title.

            PrintBookInfo(pages: 200, title: "clean code");
            Console.WriteLine("*********************************");

            //            Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //            Call it with three book titles.

            PrintAllTitles("clean code", "spider man", "harry potter");
        }
    }
}
