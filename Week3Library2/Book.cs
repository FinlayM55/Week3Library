using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week3Library
{
    internal class Book
    {
        string Title;
        string Author;
        string ISBN;

        void DisplayInfo()
        {
            Console.WriteLine($"Book title: {Title}");
            Console.WriteLine($"Book Author: {Author}");
            Console.WriteLine($"Book ISBN: {ISBN}");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Book myBook = new Book();
            myBook.Title = "C# for beginners";
            myBook.Author = "Bill Gates";
            myBook.ISBN = " 1234";

            Book myBook1 = new Book();
            myBook1.Title = "C# Methods";
            myBook1.Author = "Microsoft";
            myBook1.ISBN = " 345678";

            myBook.DisplayInfo();
            myBook1.DisplayInfo();


        }

    }
}
