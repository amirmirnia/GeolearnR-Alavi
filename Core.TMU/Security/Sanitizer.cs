using Ganss.Xss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Security
{
    public static class Sanitizer
    {
        public static string SA(this string body)
        {
            var sanitizer = new HtmlSanitizer();
            var sanitized = sanitizer.Sanitize(body);
            return sanitized;
        }
    }
}
