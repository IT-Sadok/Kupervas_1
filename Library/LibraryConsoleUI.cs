
using System.ComponentModel.DataAnnotations;

namespace Library_1;

public class LibraryConsoleUI : ILibraryUI
{
    private readonly ILibrary _library;

    public LibraryConsoleUI(ILibrary library)
    {
        _library = library;
    }

    public void Run()
    {
        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowBooks(_library.GetAllBooks());
                    break;
                case "2":
                    ShowBooks(_library.GetAvailableBooks());
                    break;
                case "3":
                    AddBook();
                    break;
                case "4":
                    TakeBook();
                    break;
                case "5":
                    ReturnBook();
                    break;
                case "6":
                    DeleteBook();
                    break;
                case "7":
                    SearchByAuthor();
                    break;
                case "8":
                    EditBook();
                    break;
                case "0":
                    Console.WriteLine("Bye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("===== LIBRARY =====");
        Console.WriteLine("1. Show all books");
        Console.WriteLine("2. Show available books");
        Console.WriteLine("3. Add book");
        Console.WriteLine("4. Take book");
        Console.WriteLine("5. Return book");
        Console.WriteLine("6. Delete book");
        Console.WriteLine("7. Search by author");
        Console.WriteLine("8. Edit book");
        Console.WriteLine("0. Exit");
        Console.Write("Your Choice: ");
    }

    private static void ShowBooks(IReadOnlyList<Book> books)
    {
        if (books.Count > 0)
        {
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
        }
        else
        {
            Console.WriteLine("No books are currently available.");
        }
    }

    private void AddBook()
    {
        Console.WriteLine("Name: ");
        string title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }
        Console.WriteLine("Author: ");
        string author = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(author))
        {
            Console.WriteLine("Author cannot be empty.");
            return;
        }
        Console.WriteLine("Year: ");
        if (int.TryParse(Console.ReadLine(), out int year))
        {
            _library.AddBook(new Book(title, author, year));
            Console.WriteLine("Book added successfully.");
        }
        else
        {
            Console.WriteLine("Invalid year. Please enter a valid integer.");
        }
    }

    private void TakeBook()
    {
        Console.WriteLine("Type name of the book you want to take:");
        string title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }
        var result = _library.TakeBook(title);


        switch (result)
        {
            case OperationResult.Success:
                Console.WriteLine("Book taken successfully.");
                break;
            case OperationResult.NotAvailable:
                Console.WriteLine("The book is not available.");
                break;
            case OperationResult.NotFound:
                Console.WriteLine("The book was not found.");
                break;
        }
    }

    private void ReturnBook()
    {
        Console.WriteLine("Type name of the book you want to return:");
        string title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }
        var result = _library.ReturnBook(title);

        switch (result)
        {
            case OperationResult.Success:
                Console.WriteLine("Book returned successfully.");
                break;
            case OperationResult.NotAvailable:
                Console.WriteLine("The book is not available.");
                break;
            case OperationResult.NotFound:
                Console.WriteLine("The book was not found.");
                break;
        }
    }

    private void DeleteBook()
    {
        Console.WriteLine("Which book do you want to delete? (enter ID)");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var result = _library.DeleteBook(id);

            switch (result)
            {
                case OperationResult.Success:
                    Console.WriteLine("Book deleted successfully.");
                    break;
                case OperationResult.NotFound:
                    Console.WriteLine("The book was not found.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid ID. Please enter a valid integer.");
        }
    }

    private void SearchByAuthor()
    {
        Console.WriteLine("Which author do you want to search for?");
        string author = Console.ReadLine();
        var books = _library.SearchBooksByAuthor(author);

        if (books.Count > 0)
        {
            ShowBooks(books);
        }
        else
        {
            Console.WriteLine($"No books found by author: {author}");
        }
    }
    private void EditBook()
    {
        Console.WriteLine("Enter the ID of the book you want to edit:");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID. Please enter a valid integer.");
            return;
        }

        Console.WriteLine("Enter the new title:");
        string title = Console.ReadLine();
        Console.WriteLine("Enter the new author:");
        string author = Console.ReadLine();

        Console.WriteLine("Enter the new year:");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Invalid year. Please enter a valid integer.");
            return;
        }

        var result = _library.EditBook(id, title, author, year);

        switch (result)
        {
            case OperationResult.Success:
                Console.WriteLine("Book edited successfully.");
                break;
            case OperationResult.NotFound:
                Console.WriteLine("The book was not found.");
                break;
        }
    }
}