using System;
using System.Collections.Generic;
using System.Text;

namespace al_utils_app
{
    public class Utils
    {
        public static string UpperToCapitalize(string s)
        {
            return s[0] + s.Substring(1).ToLower();
        }

        public static int IsID(string s)
        {
            try
            {
                var x = Int32.Parse(s);
                return x;
            }
            catch
            {
                return -1;
            }
        }
    }
}
