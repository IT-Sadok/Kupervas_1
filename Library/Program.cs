using Library_1;

class Program
{
    static void Main()
    {
        ILibrary library = new Library(new JsonBookRepository("books.json"));
        ILibraryUI libraryUI = new LibraryConsoleUI(library);
        libraryUI.Run();
    }
}