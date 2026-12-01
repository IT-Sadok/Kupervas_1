using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Library_1
{
    public  class Library
    {
        private List<Book> books;
        public Library()
        {
            books = new List<Book>();
        }
        public void AddBook(Book book)
        {
            book.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
        }
        public IReadOnlyList<Book> GetAllBooks()
        {
            return books.ToList();
        }
        public IReadOnlyList<Book> GetAvailableBooks()
        {
            return books.Where(b => b.Status == Book.BookStatus.Available).ToList();
        }
        public TakeResult TakeBook(string title)
        {
            var book = books.FirstOrDefault(b => b.Title == title);
            if (book != null && book.Status == Book.BookStatus.Available)
            {
                book.Status = Book.BookStatus.Taken;
                return TakeResult.Success;
            }
            else if (book != null && book.Status == Book.BookStatus.Taken)
            {
                return TakeResult.NotAvailable;
            }
            else
            {
                return TakeResult.NotFound;
            }
        }
        public TakeResult ReturnBook(string title)
        {
            var book = books.FirstOrDefault(b => b.Title == title);
            if (book != null && book.Status == Book.BookStatus.Taken)
            {
                book.Status = Book.BookStatus.Available;
                return TakeResult.Success;
            }
            else if (book != null && book.Status == Book.BookStatus.Available)
            {
                return TakeResult.NotAvailable;
            }
            else
            {
                return TakeResult.NotFound;
            }
        }
        public DeleteResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
                return DeleteResult.Success;
            }
            else
            {
                return DeleteResult.NotFound;
            }
        }
        public List<Book> SearchBooksByAuthor(string author)
        {
            return books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public enum TakeResult
        {
            Success,
            NotAvailable,
            NotFound
        }
        public enum DeleteResult
        {
            Success,
            NotFound
        }

    }
}
