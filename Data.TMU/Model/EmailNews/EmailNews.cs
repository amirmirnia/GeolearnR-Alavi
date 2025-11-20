using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.EmailNews
{
    public class EmailNews
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("ایمیل")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public string Email { get; set; }
        public bool Active { get; set; }
    }
}
