using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.Course
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
                

        [DisplayName("نام دوره-سربرگ صفحه")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(30, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string name { get; set; }
        [DisplayName("تیتر")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(50, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Titel { get; set; }


        [DisplayName("توضیح سئو-360")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(600, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string DESeo { get; set; }

        public int? Sort { get; set; } = 0;

        [DisplayName("متن دوره")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public string? Description { get; set; }

        [MaxLength(4)]
        public string? ShortKey { get; set; }
        public string author { get; set; }
        [DisplayName("قیمت دوره")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string price { get; set; }

        public string? DemoFile { get; set; }
        public DateTime Date { get; set; }
        [DisplayName("وضعیت دوره")]
        public bool Status { get; set; }
        [DisplayName("سطح دوره")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string level { get; set; }
        [DisplayName("عکس دوره")]
        public string img { get; set; }
        [DisplayName("تگ دوره")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(600, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Tag { get; set; }

        public int view { get; set; }
        public bool Lock { get; set; } = false;

        public virtual List<CourseComment>? CourseComment { get; set; }
        public virtual List<FileCourse>? FileCourse { get; set; }

        public virtual List<UserCourse>? UserCourse { get; set; }
    }

    public class FileCourse
    {
        [Key]
        public int IdFC { get; set; }
        [ForeignKey("Course")]
        public int IdC { get; set; }
        public string author { get; set; }
        public bool Lock { get; set; }
        [DisplayName("نام ویدیو")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(60, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string name { get; set; }

        [DisplayName("توضیح ویدیو")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(1054, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string? description { get; set; }

        [DisplayName("ساعت ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Hour { get; set; }
        [DisplayName("دقیقه ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string minet { get; set; }
        [DisplayName("ثانیه ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string secend { get; set; }

        [DisplayName("ترتیب ودیو ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public int? sort { get; set; }
        public DateTime Date { get; set; }
        public string? file { get; set; }
        public string? fileCode { get; set; }
        public virtual Course? Course { get; set; }
    }
    public class Categorycorse
    {
        [Key]
        public int Id { get; set; }
        public int? Sort { get; set; }
        public string name { get; set; }
        public string Titel { get; set; }
        public string author { get; set; }
        public int view { get; set; }
        public string price { get; set; }
        public DateTime Date { get; set; }
        public string? ShortKey { get; set; }
        public string DESeo { get; set; }
        public bool Status { get; set; }
        public string img { get; set; }
        [DisplayName("ساعت ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(20, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string hour { get; set; }
        public string minet { get; set; }

        public string secend { get; set; }
        public bool Lock { get; set; }
    }
    public class ListCourseViewModel
    {
        public List<Categorycorse> Listcourse { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
    public class ListCourseVideoViewModel
    {
        public List<FileCourse> ListcourseVideo { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
    public class CartShop
    {
        public int id { get; set; }
        public int Count { get; set; }
        public string shortkey { get; set; }
        public string Type { get; set; }

    }
    //منظور از type نوع دوره است یا فایل
    public class ShowCartShop
    {
        public int id { get; set; }
        public string titel { get; set; }
        public string name { get; set; }
        public string author { get; set; }
        public string price { get; set; }
        public string priceoff { get; set; }
        public string Totalprice { get; set; }
        public string Type { get; set; }
        public string shortkey { get; set; }
        public string image { get; set; }
    }
    public class ShowCartshopViewModel
    {
        public List<CartShop> CartShop { get; set; }
        public List<ShowCartShop>  ShowCartShop { get; set; }
        public double totalprice { get; set; }
        public string Allpricecource { get; set; }
        public string Shortkey { get; set; }
        public string offdiscount { get; set; }
        public string type { get; set; }



    }
    public class ListCourseRowBlazorVideoViewModel
    {
        public string Pathvideo { get; set; }
        public string titel { get; set; }
        public bool UserIdentityIsAuthenticated { get; set; }
        public string UserIdentityName { get; set; }
        public int ModelId { get; set; }
        public bool IsLock { get; set; }
        public string timevideo { get; set; }
        public int row { get; set; }
        public int IdFC { get; set; }
        public string description { get; set; }
    }

    public class CourseEmail
    {


        public string TitelC { get; set; }
        public string TitelV { get; set; }
        public DateTime Date { get; set; }
        public string? ShortKey { get; set; }
        public string author { get; set; }
    }
}
