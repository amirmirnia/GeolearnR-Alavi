using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using Data.TMU.Model.Course;

namespace Data.TMU.Model.ImageServer
{
    public class ImageServer
    {
        [Key]
        public int IdIS { get; set; }

        [DisplayName("عنوان عکس")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(55, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string titel { get; set; }
        [DisplayName("سئو عکس-100کاراکتر")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(100, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Seo { get; set; }
        public DateTime Deta { get; set; }

        public string IdCode { get; set; }
        public string? FileName { get; set; }
        public string ShortLink { get; set; }



    }
    public class CategoryImageServer
    {
        public int IdIS { get; set; }
        public string titel { get; set; }
        public string Seo { get; set; }
        public string IdCode { get; set; }
        public string FileName { get; set; }
        public string ShortLink { get; set; }
        public DateTime Deta { get; set; }
    }
    public class ListImageServerViewModel
    {
        public List<CategoryImageServer> ListImageServer { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
}
