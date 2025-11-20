using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.Wallet
{
    public class Wallet
    {
        [Key]
        public int walletid { get; set; }

        [ForeignKey("walletType")]
        public int TypeId { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        [DisplayName("مبلغ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(100, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public int Amount { get; set; }
        [DisplayName("توضیح")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        [MaxLength(100, ErrorMessage = "{0}نمی تواند بیشتر از {1}باشد")]
        public string Description { get; set; }

        public string Type { get; set; }

        //شماره ترمینال
        public string? terminalId { get; set; }

        //شماره ارجاع
        public string? retrievalReferenceNumber { get; set; }

        //مبلغ واریزی از بانک
        public string? Amountresponsbank { get; set; } 
        //شماره سند/ پیگیری
        public string? systemTraceAuditNumber { get; set; }

        //توکن
        public string? tokenIdentity { get; set; }


        ////شماره پذیرنده
        //public string acceptorId { get; set; }



        ////ریسپانس کد
        public string? responseCode { get; set; }


        public bool IsPay { get; set; }
        public DateTime DetaTime { get; set; }
        public string? RefId { get; set; }
        public string CourseId { get; set; }
        public string? Descountoff { get; set; }
        public string? Allpricecource { get; set; }

        public virtual User User { get; set; }
        public virtual walletType walletType { get; set; }
    }
    public class ChargeWalletViewMode
    {
        [DisplayName("مبلغ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public int Amount { get; set; }
    }
    public class ChargeWalletByAdminViewMode
    {
        [DisplayName("مبلغ")]
        [Required(ErrorMessage = "{0}را وارد کنید")]
        public int Amount { get; set; }
        public string codeiduser { get; set; }
    }

}
