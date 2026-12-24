namespace Library_1;

public interface ILibrary
{
    void AddBook(Book book);
    IReadOnlyList<Book> GetAllBooks();
    IReadOnlyList<Book> GetAvailableBooks();
    OperationResult TakeBook(string title);
    OperationResult ReturnBook(string title);
    OperationResult DeleteBook(int id);
    IReadOnlyList<Book> SearchBooksByAuthor(string author);
    OperationResult EditBook(int id, string title, string author, int year);

}