#region question 1
//Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Book
{
    private string password = "secret";
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        Console.WriteLine(book.password);
    }
}
//Reason: The password field is private so it can only be accessed inside the book class trying to access it from main causes a compilation error
#endregion