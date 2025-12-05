using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using System.Linq;
using System;

namespace DS.Utils
{
    public static class TextUtils
    {
        // Source - https://stackoverflow.com/a
        // Posted by Amarghosh
        // Retrieved 2025-12-05, License - CC BY-SA 2.5
        public static string RemoveSpecialCharacters(this string text)
        {
            Regex rgx = new Regex("[^a-zA-Z0-9 -]");
            text = rgx.Replace(text, "");
            return text;
        }
        // Source - https://stackoverflow.com/a
        // Posted by Jay Byford-Rew, modified by community. See post 'Timeline' for change history
        // Retrieved 2025-12-05, License - CC BY-SA 4.0
        public static string RemoveWhitespace(this string str)
        {
            return string.Join("", str.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
