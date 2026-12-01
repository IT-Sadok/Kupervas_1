using System;
using System.Collections.Generic;
using System.Text;

namespace Library_1
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Id { get; set; }
        public int Year { get; set; }
        public BookStatus Status { get; set; }
        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
            Status = BookStatus.Available;
        }
        public enum BookStatus
        {
            Available,
            Taken
        }
        public override string ToString()
        {
            return $"ID:{Id} | Title: {Title}, Author: {Author}, Year: {Year}, Status: {Status}";
        }
    }
}
