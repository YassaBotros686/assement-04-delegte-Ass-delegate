using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assement_04
{
    public delegate string GetBookInfo(book B);
    internal class BookFunctions
    {
        public static string GetTitle(book B) { return B.Title; }


        //public static string[] GetAuthors(Book B) { return B.Authors; }
        public static string GetAuthors(book B) { return string.Join(", ", B.Authors); }


        public static string GetPrice(book B) { return B.Price.ToString(); }

    }

    }

