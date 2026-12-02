using System;
using System.Collections.Generic;
using System.Text;

namespace Library_1;

   public interface IBookRepository
   {
        List<Book> Load();
        void Save(IEnumerable<Book> books);
   }
