using Library_1;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library_1.Tests;

public  class ConcurrencyTest
{
    public static async Task RunConcurrencyTest(ILibrary library)
    {
        Console.WriteLine("Running concurrency test...");


        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(() => library.EditBook(1, $"Book_ {i}", "Test Author", 2023)));
        OperationResult[] results = await Task.WhenAll(tasks);


        int successful = results.Count(r => r == OperationResult.Success);
        int failed = results.Count(r => r != OperationResult.Success);


        Console.WriteLine("All tasks completed.");
        Console.WriteLine($"Successful edits: {successful}");
        Console.WriteLine($"Failed edits: {failed}");

        var book = library.GetAllBooks().FirstOrDefault(b => b.Id == 1);
        Console.WriteLine($"Final book title: {book?.Title}");
    }
}
