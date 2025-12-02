using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assement_04
{
    internal class LibraryEngine
    {
        public static void ProcessBooks(List<book> BList, GetBookInfo bookInfo)
        {
            if (BList != null && BList.Count > 0)
            {
                foreach (book b in BList)
                    Console.WriteLine(bookInfo.Invoke(b));
            }
        }
        public static Func<book, String> Func01 = BookFunctions.GetTitle;
        public static Func<book, String> Func02 = BookFunctions.GetAuthors;
        public static Func<book, String> Func03 = BookFunctions.GetPrice;

        public static void ProcessBooks<T>(List<book> BList, Func<book, T> func)
        {
            if (BList != null && BList.Count > 0)
            {
                foreach (book b in BList)
                {
                    var result = func(b);

                    if (result is string[])
                    {
                        string[] authors = result as string[];
                        Console.WriteLine(string.Join(", ", authors));
                    }
                    else
                    {
                        Console.WriteLine(result);
                    }
                }

            }
        }


    }
}
 