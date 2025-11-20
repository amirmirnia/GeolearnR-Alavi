using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.Discount
{
    public class DisCount
    {
        [Key]
        public int IdDiscount { get; set; }

        [DisplayName("عنوان")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(60, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string TitelDiscount { get; set; }

        [DisplayName("درصد تخفیف")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(60, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string PercentDiscount { get; set; }


        public DateTime StartDiscount { get; set; }


        public DateTime EndDiscount { get; set; }

        public string TagDiscount { get; set; }

        public string CodeDiscount { get; set; }
        public string CreatDisCountent { get; set; }

    }
    public class ListDisCountViewModel
    {
        public List<DisCount> ListDisCount { get; set; }
        public int IdPage { get; set; }
        public int CountPage { get; set; }
    }
}
