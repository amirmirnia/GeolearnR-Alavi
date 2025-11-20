using Data.TMU.Model.Course;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.FileDownload
{
    public class FileDownload
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("نام -سربرگ صفحه")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(50, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string name { get; set; }
        [DisplayName("تیتر")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(100, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Titel { get; set; }

        [DisplayName("توضیح سئو-360")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(600, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string DESeo { get; set; }

        [DisplayName("متن")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public string? Description { get; set; }

        [DisplayName("لینک ابری")]
        public string? urlcloud { get; set; }

        [DisplayName("فایل")]
        public string? file { get; set; }
        [DisplayName("عکس")]
        public string? img { get; set; }

        [MaxLength(4)]
        public string? ShortKey { get; set; }
        public string author { get; set; }
        [DisplayName("قیمت دوره")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string price { get; set; }
        public DateTime Date { get; set; }
        [DisplayName("وضعیت")]
        public bool Status { get; set; }
        [DisplayName("تگ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(600, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Tag { get; set; }
        public bool Lock { get; set; } = false;

        public int view { get; set; }

        public virtual List<UserFileDownload>? UserFileDownload { get; set; }


    }
    public class CategoryFileDownload
    {
        [Key]
        public int Id { get; set; }
        public string name { get; set; }
        public string Titel { get; set; }
        public string author { get; set; }
        public int view { get; set; }
        public string price { get; set; }
        public DateTime Date { get; set; }
        public string? ShortKey { get; set; }
        public string? urlcloud { get; set; }
        public string DESeo { get; set; }
        public bool Status { get; set; }
        public string file { get; set; }
        public string img { get; set; }

        public string Tag { get; set; }
        public bool Lock { get; set; }
        public string? Description { get; set; }

    }
    public class ListFileDownloadViewModel
    {
        public List<CategoryFileDownload> ListFileDownload { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
}
