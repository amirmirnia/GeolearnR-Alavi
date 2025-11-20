using Data.TMU.Model.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.FileDownload
{
    public class FiledownloadUserViewModel
    {
        public int IdFD { get; set; }
        public string name { get; set; }
        public string author { get; set; }
    }
    public class ListFiledownloadUserViewModel
    {
        public List<FiledownloadUserViewModel> list { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
}
