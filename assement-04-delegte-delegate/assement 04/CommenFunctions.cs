using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assement_04
{
    internal class CommenFunctions
    {
        #region Predicate
        public static bool TestNum(int num)
        {
            return num > 0;
        }
        #endregion
        #region Func
        public static string Cast(int num)
        {
            return num.ToString();
        }
        #endregion
        #region Action
        public static void Print()
        {
            Console.WriteLine("Hello G01");
        }
        #endregion
        #region Action with generic
        public static void Message(string message)
        {
            Console.WriteLine($"Hello   {message}");
        }
        #endregion
    }
}
