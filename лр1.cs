using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    using System;
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublisher { get; set; }
        public int Pages { get; set; }

        public string GetBookInfo()
        {
            return $"Название:{Title},Автор:{Author},Год издания:{YearPublisher},Страницы:{Pages}";
        }
    }
    class Program
    { 
        static void Main(string[] args)
        {
            Book book1 = new Book { Title = "1984", Author = "Джордж Оруэлл", YearPublisher = 1949, Pages = 328 };
            Book book2 = new Book { Title = "Война и мир", Author = "Лев Толстой ", YearPublisher = 1869, Pages = 1225 };
            Book book3 = new Book { Title = "Гарри Поттер и филосовский камень ", Author = "Джоан Роулинг", YearPublisher = 1997, Pages = 223 };

            Console.WriteLine(book1.GetBookInfo());
            Console.WriteLine(book2.GetBookInfo());
            Console.WriteLine(book3.GetBookInfo());

            Console.ReadKey();
        }
    }
}
