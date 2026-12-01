using Library_1;

class Program
{
    static void Main()
    {
        var library = new Library();

        while (true)
        {
            Console.WriteLine("===== LIBRARY =====");
            Console.WriteLine("1. Show all books");
            Console.WriteLine("2. Show available books");
            Console.WriteLine("3. Add book");
            Console.WriteLine("4. Take book");
            Console.WriteLine("5. Return book");
            Console.WriteLine("6. Delete book");
            Console.WriteLine("7. Search by author");
            Console.WriteLine("0. Exit");
            Console.Write("Your Choice: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var allBooks = library.GetAllBooks();
                    if (allBooks.Count > 0)
                    {
                        foreach (var book in allBooks)
                        {
                            Console.WriteLine(book);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No books are currently available.");
                    }
                    break;

                case "2":
                    var availableBooks = library.GetAvailableBooks();
                    if (availableBooks.Count > 0)
                    {
                        foreach (var book in availableBooks)
                        {
                            Console.WriteLine(book);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No books are currently available.");
                    }
                    break;

                case "3":
                    Console.WriteLine("Name: ");
                    string title = Console.ReadLine();
                    Console.WriteLine("Author: ");
                    string author = Console.ReadLine();
                    Console.WriteLine("Year: ");
                    if (int.TryParse(Console.ReadLine(), out int year))
                    {
                        library.AddBook(new Book(title, author, year));
                        Console.WriteLine($"Books added successfully");
                    }
                    else
                    {
                        Console.WriteLine("Invalid year. Please enter a valid integer.");
                    }
                    break;

                case "4":
                    Console.WriteLine("Type name of the book you want to take:");
                    var result = library.TakeBook(Console.ReadLine());
                    switch (result)
                    {
                        case Library.TakeResult.Success:
                            Console.WriteLine("Book taken successfully.");
                            break;
                        case Library.TakeResult.NotAvailable:
                            Console.WriteLine("The book is not available.");
                            break;
                        case Library.TakeResult.NotFound:
                            Console.WriteLine("The book was not found.");
                            break;
                    }
                    break;

                case "5":
                    Console.WriteLine("Type name of the book you want to return:");
                    var returnResult = library.ReturnBook(Console.ReadLine());
                    switch (returnResult)
                    {
                        case Library.TakeResult.Success:
                            Console.WriteLine("Book returned successfully.");
                            break;
                        case Library.TakeResult.NotAvailable:
                            Console.WriteLine("The book is not available.");
                            break;
                        case Library.TakeResult.NotFound:
                            Console.WriteLine("The book was not found.");
                            break;
                    }
                    break;

                case "6":
                    Console.WriteLine("Which book do you want to delete? (enter ID)");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        var deleteResult = library.DeleteBook(deleteId);
                        switch (deleteResult)
                        {
                            case Library.DeleteResult.Success:
                                Console.WriteLine("Book deleted successfully.");
                                break;
                            case Library.DeleteResult.NotFound:
                                Console.WriteLine("The book was not found.");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Please enter a valid integer.");
                    }
                    break;

                case "7":
                    Console.WriteLine("Which author do you want to search for?");
                    var searchAuthor = Console.ReadLine();
                    var booksByAuthor = library.SearchBooksByAuthor(searchAuthor);
                    if (booksByAuthor.Count > 0)
                    {
                        foreach (var book in booksByAuthor)
                        {
                            Console.WriteLine(book);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"No books found by author: {searchAuthor}");
                    }
                    break;

                case "0":
                    Console.WriteLine(" Bye!");
                    return;

                default:
                    Console.WriteLine("Unknown option. Please choose from the menu.");
                    break;

            }
        }
    }
}