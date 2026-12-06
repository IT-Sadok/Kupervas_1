
using Library_1;
using Library_1.Tests;

class Program
{
    static async Task Main()
    {
        ILibrary library = new Library(new JsonBookRepository("books.json"));
        ILibraryUI libraryUI = new LibraryConsoleUI(library);
        await ConcurrencyTest.RunConcurrencyTest(library);
        libraryUI.Run();
    }
}