using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.sitemap
{
    public class SitemapUrl
    {
        public string Loc { get; set; }
        public DateTime? LastModified { get; set; }
        public string ChangeFrequency { get; set; }
        public float Priority { get; set; } = 0.5f;
    }
}
