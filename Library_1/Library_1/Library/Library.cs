using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
namespace Library_1;

public class Library : ILibrary
{
    private readonly IBookRepository _repository;
    private readonly List<Book> books = new();

    public Library(IBookRepository repository)
    {
        _repository = repository;
        books = _repository.Load();
    }


    public void Save()
    {
        _repository.Save(books);
    }


    public void AddBook(Book book)
    {
        book.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
        books.Add(book);
        Save();
    }


    public IReadOnlyList<Book> GetAllBooks()
    {
        return books.ToList();
    }


    public IReadOnlyList<Book> GetAvailableBooks()
    {
        return books.Where(b => b.Status == BookStatus.Available).ToList();
    }


    public OperationResult TakeBook(string title)
    {
        var book = books.FirstOrDefault(b => b.Title == title);
        if (book != null && book.Status == BookStatus.Available)
        {
            book.Status = BookStatus.Taken;
            return OperationResult.Success;
        }
        else if (book != null && book.Status == BookStatus.Taken)
        {
            return OperationResult.NotAvailable;
        }
        else
        {
            return OperationResult.NotFound;
        }
    }


    public OperationResult ReturnBook(string title)
    {
        var book = books.FirstOrDefault(b => b.Title == title);
        if (book != null && book.Status == BookStatus.Taken)
        {
            book.Status = BookStatus.Available;
            Save();
            return OperationResult.Success;
        }
        else if (book != null && book.Status == BookStatus.Available)
        {
            return OperationResult.NotAvailable;
        }
        else
        {
            return OperationResult.NotFound;
        }
    }


    public OperationResult DeleteBook(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            books.Remove(book);
            Save();
            return OperationResult.Success;
        }
        else
        {
            return OperationResult.NotFound;
        }
    }


    public IReadOnlyList<Book> SearchBooksByAuthor(string author)
    {
        return books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
