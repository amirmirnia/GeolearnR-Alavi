using Data.TMU.Model.FileDownload;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.FileDownload
{
    public class UserFileDownload
    {
        [Key]
        public int UFDId { get; set; }

        [ForeignKey("User")]
        public int userid { get; set; }

        [ForeignKey("FileDownload")]
        public int FDId { get; set; }

        public string CodeId { get; set; }

        public virtual User User { get; set; }
        public virtual FileDownload FileDownload { get; set; }
    }
}
