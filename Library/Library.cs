using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
namespace Library_1;

public class Library : ILibrary
{
    private readonly IBookRepository _repository;
    private readonly List<Book> books = new();
    private readonly object _lock = new object();
    public Library(IBookRepository repository)
    {
        _repository = repository;
        books = _repository.Load();
    }


    public void AddBook(Book book)
    {
        lock(_lock)
        {
            book.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
            _repository.Save(books);
        }
    }


    public IReadOnlyList<Book> GetAllBooks()
    {
        lock(_lock)
        {
            return books.ToList();
        }
    }


    public IReadOnlyList<Book> GetAvailableBooks()
    {
        lock(_lock)
        {
            return books.Where(b => b.Status == BookStatus.Available).ToList();
        }
    }


    public OperationResult TakeBook(string title)
    {

        lock(_lock)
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
    }


    public OperationResult ReturnBook(string title)
    {
        lock(_lock)
        {
            var book = books.FirstOrDefault(b => b.Title == title);
            if (book != null && book.Status == BookStatus.Taken)
            {
                book.Status = BookStatus.Available;
                _repository.Save(books);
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
    }


    public OperationResult DeleteBook(int id)
    {
        lock(_lock)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
                _repository.Save(books);
                return OperationResult.Success;
            }
            else
            {
                return OperationResult.NotFound;
            }
        }
    }

    public IReadOnlyList<Book> SearchBooksByAuthor(string author)
    {
        lock(_lock)
        {
            return books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
    public OperationResult EditBook( int id, string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || year <= 0)
        {
            return OperationResult.Invalid;
        }
        lock (_lock)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return OperationResult.NotFound;
            }
            book.Title = title;
            book.Author = author;
            book.Year = year;
            _repository.Save(books);
            return OperationResult.Success;
        }
    }
}
