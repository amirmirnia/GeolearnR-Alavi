using Core.TMU.Genarator;
using Core.TMU.Img;
using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.Course;
using Data.TMU.Model.ImageServer;
using Data.TMU.Model.News;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Core.TMU.Service.TMUService
{
    public class IImageSRepository : IImageS
    {
        private ContextTMU _db;
        private IUser _user;

        public IImageSRepository(ContextTMU db, IUser user)
        {
            _db = db;
            _user = user;

        }

        public ListImageServerViewModel GetAllUserImageS(int pageid = 1, string filtertitel = null, string codeAuthor = null, int take = 0)
        {
            IQueryable<ImageServer> result = _db.ImageServer;
            if (!string.IsNullOrEmpty(filtertitel))
            {
                result = result.Where(p => p.titel.Contains(filtertitel));
            }
            if (!string.IsNullOrEmpty(codeAuthor))
            {
                result = result.Where(p => p.IdCode == codeAuthor);
            }
            int skip = (pageid - 1) * take;
            var count = result.Select(n => new CategoryImageServer
            {
                IdCode = n.IdCode,
                titel = n.titel,
                FileName = n.FileName,
                IdIS = n.IdIS,
                Seo = n.Seo,
                ShortLink = n.ShortLink,
                Deta = n.Deta,

            }).Count();
            var List = result.Select(n => new CategoryImageServer
            {
                IdCode = n.IdCode,
                titel = n.titel,
                FileName = n.FileName,
                IdIS = n.IdIS,
                Seo = n.Seo,
                ShortLink = n.ShortLink,
                Deta = n.Deta,
            }).OrderByDescending(p => p.Deta).Skip(skip).Take(take).ToList();

            return new ListImageServerViewModel()
            {
                ListImageServer = List,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public bool IsShortKey(string key)
        {
            return _db.ImageServer.Any(p => p.ShortLink == key);
        }



    }
}
