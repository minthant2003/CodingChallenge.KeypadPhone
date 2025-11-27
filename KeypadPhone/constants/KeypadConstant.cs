using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeypadPhone.constants
{
    internal static class KeypadConstant
    {
        internal static readonly Dictionary<int, Dictionary<int, string>> capitalKeyCounterData =
            new Dictionary<int, Dictionary<int, string>>()
            {
                { 1, new Dictionary<int, string>() { { 1, "&" }, { 2, "'" }, { 3, "(" } } },
                { 2, new Dictionary<int, string>() { { 1, "A" }, { 2, "B" }, { 3, "C" } } },
                { 3, new Dictionary<int, string>() { { 1, "D" }, { 2, "E" }, { 3, "F" } } },
                { 4, new Dictionary<int, string>() { { 1, "G" }, { 2, "H" }, { 3, "I" } } },
                { 5, new Dictionary<int, string>() { { 1, "J" }, { 2, "K" }, { 3, "L" } } },
                { 6, new Dictionary<int, string>() { { 1, "M" }, { 2, "N" }, { 3, "O" } } },
                { 7, new Dictionary<int, string>() { { 1, "P" }, { 2, "Q" }, { 3, "R" }, { 4, "S" } } },
                { 8, new Dictionary<int, string>() { { 1, "T" }, { 2, "U" }, { 3, "V" } } },
                { 9, new Dictionary<int, string>() { { 1, "W" }, { 2, "X" }, { 3, "Y" }, { 4, "Z" } } },
            };

        /* 
         * small letters if we wish to extend our app
         */

        //internal static readonly Dictionary<int, Dictionary<int, string>> smallKeyCounterData =
        //    new Dictionary<int, Dictionary<int, string>>()
        //    {
        //        { 1, new Dictionary<int, string>() { { 1, "&" }, { 2, "'" }, { 3, "(" } } },
        //        { 2, new Dictionary<int, string>() { { 1, "a" }, { 2, "b" }, { 3, "c" } } },
        //        { 3, new Dictionary<int, string>() { { 1, "d" }, { 2, "e" }, { 3, "f" } } },
        //        { 4, new Dictionary<int, string>() { { 1, "g" }, { 2, "h" }, { 3, "i" } } },
        //        { 5, new Dictionary<int, string>() { { 1, "j" }, { 2, "k" }, { 3, "l" } } },
        //        { 6, new Dictionary<int, string>() { { 1, "m" }, { 2, "n" }, { 3, "o" } } },
        //        { 7, new Dictionary<int, string>() { { 1, "p" }, { 2, "q" }, { 3, "r" }, { 4, "s" } } },
        //        { 8, new Dictionary<int, string>() { { 1, "t" }, { 2, "u" }, { 3, "v" } } },
        //        { 9, new Dictionary<int, string>() { { 1, "w" }, { 2, "x" }, { 3, "y" }, { 4, "z" } } },
        //    };
    }
}
