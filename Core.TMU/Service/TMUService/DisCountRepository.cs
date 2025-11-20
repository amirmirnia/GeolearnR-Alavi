using Core.TMU.Genarator;
using Core.TMU.Service.ITMUService;
using Core.TMU.Varible;
using Data.TMU.Context;
using Data.TMU.Model.Discount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.TMUService
{
    public class DisCountRepository : IDiscount
    {
        private ContextTMU _db;
        private IUser _user;
        private IGeneric<DisCount> gDisCount;
        public DisCountRepository(ContextTMU db, IUser user, IGeneric<DisCount> _gDisCount)
        {
            _db = db;
            _user = user;
            gDisCount = _gDisCount;
        }

        public double actionsDiscount(float price, int percent)
        {
            var t= Math.Ceiling(price - ((price * percent) / 100)); ;
            return t;
        }

        public bool AddDisCount(DisCount DisCount)
        {
            throw new NotImplementedException();
        }

        public DiscountType CheckDiscount(string CodeDiscount)
        {
            var Discount = gDisCount.GetEntity(p => p.CodeDiscount == CodeDiscount);
            if (Discount == null)
            {
               return DiscountType.NotFound;
            }
            else
            {
                if ( Discount.EndDiscount>DateTime.Now)
                {
                    return DiscountType.Active;

                }
                if (Discount.StartDiscount < DateTime.Now)
                {
                    return DiscountType.Expire;

                }
            }
            return DiscountType.NotFound;
        }

        public Tuple<bool, DisCount> FindTagDiscount(string tag)
        {
            IQueryable<DisCount> result = _db.DisCounts;

            result = result.Where(p => p.EndDiscount > DateTime.Now && p.StartDiscount < DateTime.Now);
            result=result.OrderByDescending(p => p.EndDiscount);
            foreach (var item in result)
            {
                if (item.TagDiscount.Contains("ALL"))
                {
                    return Tuple.Create(true,item);
                }
                //if (item.TagDiscount.Contains("Free"))
                //{
                //    return Tuple.Create(true, item);

                //}
                var T= SpelitTag.tag(item.TagDiscount);
                
                foreach (var item2 in T)
                {
                    if (item2== tag)
                    {
                        return Tuple.Create(true, item);

                    }
                }
            }
            return Tuple.Create(false, new DisCount());
        }

        public ListDisCountViewModel GetAllDiscount(int pageid = 1, string filtertitel = null, int take = 0, string codeAuthor = null)
        {
            IQueryable<DisCount> result = _db.DisCounts;
            if (!string.IsNullOrEmpty(filtertitel))
            {
                result = result.Where(p => p.TitelDiscount.Contains(filtertitel) );
            }
            if (!string.IsNullOrEmpty(codeAuthor))
            {
                result = result.Where(p => p.CreatDisCountent == codeAuthor);
            }

            int skip = (pageid - 1) * take;

            var count = result.Select(n => new DisCount
            {
                CodeDiscount=n.CodeDiscount,
                CreatDisCountent=n.CreatDisCountent,
                EndDiscount=n.EndDiscount,
                StartDiscount=n.StartDiscount,
                TitelDiscount=n.TitelDiscount,
                PercentDiscount=n.PercentDiscount,
                IdDiscount=n.IdDiscount

            }).Count();
            var ListDiscount = result.Select(n => new DisCount
            {
                CodeDiscount = n.CodeDiscount,
                CreatDisCountent = n.CreatDisCountent,
                EndDiscount = n.EndDiscount,
                StartDiscount = n.StartDiscount,
                TitelDiscount = n.TitelDiscount,
                PercentDiscount = n.PercentDiscount,
                IdDiscount = n.IdDiscount

            }).OrderByDescending(p => p.EndDiscount).Skip(skip).Take(take).ToList();

            return new ListDisCountViewModel()
            {
                ListDisCount = ListDiscount,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public Tuple<bool, DisCount> IsActiveDiscountForCourse(string idcourse)
        {
            if (FindTagDiscount(idcourse).Item1)//ایا این دوره در تگ های تخفیف هست
            {
                return Tuple.Create(true, FindTagDiscount(idcourse).Item2);
            }
            return Tuple.Create(false, new DisCount());
        }
    }
}
