using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Genarator
{
    public static class ShortLink
    {

        public static string Make(int Lenght=0)
        {
            return Guid.NewGuid().ToString().Replace("-","").Substring(0,Lenght);
           
        }
    }
}
