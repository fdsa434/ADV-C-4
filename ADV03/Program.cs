namespace ADVC_4
{
    internal class Program
    {
       public static bool Exists<T>(List<T> list, Predicate<T> predicate)
        {
            foreach (T item in list)
            {
                if (predicate(item))
                {
                    return true;
                }
            }
            return false;
        }

        public static T find<T>(List<T> list, Predicate<T> predicate)
        {
            foreach(T item in list)
            {
                if (predicate(item))
                {
                    return item;
                }
            }
            return default(T);
        }

        public static List<T> FindAll<T>(List<T> list, Predicate<T> predicate)
        {
            List<T> result = new List<T>();
            foreach (T item in list)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        public static int FindIndex<T>(List<T> list, Predicate<T> predicate)
        {
            for(int i=0;i<list.Count;i++)
            {
                if (predicate(list[i]))
                {
                    return i;
                }
            }
            return -1;
        }

        public static T FindLast<T>(List<T> list, Predicate<T> predicate)
        {
            T result = default(T);
            foreach(T item in list)
            {
                if (predicate(item))
                {
                    result = item;
                }
            }
            return result;
        }

        public static int FindLastIndex<T>(List<T> list, Predicate<T> predicate)
        {
            for(int i = list.Count - 1; i >= 0; i--)
            {
                if (predicate(list[i]))
                {
                    return i;
                }
            }
            return -1;
        }

        public static void ForEach<T>(List<T> list, Action<T> action)
        {
            foreach(T item in list)
            {
                action(item);
            }
        }

     //   TrueForAll()  --->xxx

         static void Main(string[] args)
        {
            #region abcd
            List<Book> books = new List<Book>()
            {
                new Book("1a", "C#", new[] {"mohamed", "Ahmed", "Ali"}, DateTime.Now, 30),
                new Book("2b", "c++", new[] {"Mohamed"}, DateTime.Now, 30),
                new Book("3c", "java", new[] {"Hamada", "mo"}, DateTime.Now, 10)
            };

            // A
            Console.WriteLine("=============================================================");

            BookDelegate title = BookFunctions.GetTitle;
            BookDelegate price = BookFunctions.GetPrice;
            BookDelegate authors = BookFunctions.GetAuthors;

            LibraryEngine.ProcessBooks(books, title);
            LibraryEngine.ProcessBooks(books, price);
            LibraryEngine.ProcessBooks(books, authors);
            Console.WriteLine("=============================================================");

            // B
            Console.WriteLine("=============================================================");

            Func<Book, string> func = BookFunctions.GetTitle;

            LibraryEngine.ProcessBooksv2(books, func);
            Console.WriteLine("=============================================================");


            // C
            Console.WriteLine("=============================================================");

            LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });
            LibraryEngine.ProcessBooksv2(books, delegate (Book b) { return b.ISBN; });
            Console.WriteLine("=============================================================");


            // D
            Console.WriteLine("=============================================================");

            LibraryEngine.ProcessBooks(books, (b) => $"Publication Date: {b.PublicationDate}");
            LibraryEngine.ProcessBooksv2(books, (b) => $"Publication Date: {b.PublicationDate}");
            Console.WriteLine("=============================================================");

            #endregion

        }
    }
}
