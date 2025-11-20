using Core.TMU.Service.TMUService;
using Core.TMU.Varible;
using Data.TMU.Model.Discount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface IDiscount
    {
        ListDisCountViewModel GetAllDiscount(int pageid = 1, string filtertitel = null, int take = 0, string codeAuthor = null);

        Tuple<bool, DisCount> FindTagDiscount(string tag);
        Tuple<bool, DisCount> IsActiveDiscountForCourse(string idcourse);
        double actionsDiscount(float price, int percent);
        DiscountType CheckDiscount(string CodeDiscount);
        bool AddDisCount(DisCount DisCount);
    }
}
