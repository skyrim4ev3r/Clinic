using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Extensions
{
    public static class ByteExtension
    {
        public static string ConvertToDay(this byte source)
        {
            if (source == 0)
                return "یکشنبه";
            if (source == 1)
                return "دوشنبه";
            if (source == 2)
                return "سشنبه";
            if (source == 3)
                return "چهارشنبه";
            if (source == 4)
                return "پنجشنبه";
            if (source == 5)
                return "جمعه";
            if (source == 6)
                return "شنبه";
            return "نامعلوم";
        }
    }
}
