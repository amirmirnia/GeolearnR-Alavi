using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.baner
{
    public class baner
    {
        [Key]
        public int Idbaner { get; set; }

        [DisplayName("عنوان بنر")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(100, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public String Titelbaner { get; set; }

        [DisplayName("توضیح بنر")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public String descriptionbaner { get; set; }

        [DisplayName("لینک")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public String link { get; set; }
        public DateTime datecreat{ get; set; }
        public DateTime? dateEnd { get; set; }
        public string typebaner { get; set; }
        public string? img { get; set; }
        public string author { get; set; }
        public bool ShowTime { get; set; } = false;
    }
}
