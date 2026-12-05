#region question 1
//Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why
//using System;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//class Book
//{
//    private string password = "secret";
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        Console.WriteLine(book.password);
//    }
//}
//Reason: The password field is private so it can only be accessed inside the book class trying to access it from main causes a compilation error
#endregion
#region question 2
//Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why
//using System;

//class Book
//{
//    internal int copiesInStock = 5;
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        Console.WriteLine(book.copiesInStock);
//    }
//}
//Reason: The internal access modifier allows a field to be accessed from any class within the same assembly since book and program are in the same assembly
#endregion
#region question 3
//Add a public string Title; field to Book. Set it and print it from Main
//using System;

//class Book
//{
//    public string Title;
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        book.Title = "Clean Code";

//        Console.WriteLine(book.Title);
//    }
//}
#endregion
#region question 4
//Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it
//using System;

//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

//class Book
//{
//    public Genre Genre { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        book.Genre = Genre.Science;

//        Console.WriteLine(book.Genre);
//    }
//}
#endregion
#region question 5
//Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
//using System;

//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine((int)Genre.Fiction);
//        Console.WriteLine((int)Genre.NonFiction);
//        Console.WriteLine((int)Genre.Science);
//    }
//}
#endregion
#region question 6
//Given int genreNumber = 1;, cast it into a Genre value and print the result.
//using System;

//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

//class Program
//{
//    static void Main()
//    {
//        int genreNumber = 1;

//        Genre genre = (Genre)genreNumber;

//        Console.WriteLine(genre);
//    }
//}
#endregion
#region question 7
//Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it
//using System;

//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

//class Program
//{
//    static void Main()
//    {
//        Genre genre = Genre.Fiction;

//        string genreText = genre.ToString();

//        Console.WriteLine(genreText);
//    }
//}
#endregion
#region question 8
//Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result
//using System;

//enum Genre
//{
//    Fiction,
//    NonFiction,
//    Science
//}

//class Program
//{
//    static void Main()
//    {
//        string genreText = "Science";

//        Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

//        Console.WriteLine(genre);
//    }
//}
#endregion
#region question 9
//Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fail
using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Program
{
    static void Main()
    {
        string genreText = "Mystery";

        Genre genre;

        bool result = Enum.TryParse(genreText, out genre);

        if (result == false)
        {
            Console.WriteLine("Unknown genre");
        }
        else
        {
            Console.WriteLine(genre);
        }
    }
}
#endregion