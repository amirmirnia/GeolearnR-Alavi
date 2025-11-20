using Core.TMU.Genarator;
using Core.TMU.Img;
using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.Course;
using Data.TMU.Model.FileDownload;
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
    public class FileDownloadRepository : IFDownload
    {
        private ContextTMU _db;
        private IUser _user;
        private IGeneric<User> _guser;
        private IGeneric<FileDownload> _gFileDownload;
        public FileDownloadRepository(ContextTMU db, IUser user, IGeneric<FileDownload> gFileDownload, IGeneric<User> guser)
        {
            _db = db;
            _user = user;
            _gFileDownload = gFileDownload;

        }

        void IFDownload.AddFileDownloadUser(string idcode, int IdFD)
        {
            UserFileDownload userFD = new UserFileDownload()
            {
                FDId = IdFD,
                userid = _user.GetiduserWhitidcode(idcode),
                CodeId = idcode
            };
            _db.Add(userFD);
            _db.SaveChanges();

        }

        ListFileDownloadViewModel IFDownload.GetAllFileDownload(int pageid = 1, string filtertitel = null, string tag = null, int take = 0, string codeAuthor = null, string mony = null, bool favarite = false)
        {
            IQueryable<FileDownload> result = _db.filedownload;
            if (!string.IsNullOrEmpty(tag) || !string.IsNullOrEmpty(filtertitel))
            {
                result = result.Where(p => p.name.Contains(filtertitel) || p.Tag.Contains(tag));
            }
            if (!string.IsNullOrEmpty(codeAuthor))
            {
                result = result.Where(p => p.author == codeAuthor);
            }
            if (mony != null)
            {
                result = result.Where(p => p.Lock == bool.Parse(mony));
            }
            int skip = (pageid - 1) * take;

            var count = result.Select(n => new CategoryFileDownload
            {
                author = n.author,
                Status = n.Status,
                Date = n.Date,
                urlcloud = n.urlcloud,
                Id = n.Id,
                name = n.name,
                price = n.price,
                Titel = n.Titel,
                ShortKey=n.ShortKey,
                Lock = n.Lock,
                DESeo=n.DESeo,
                view = n.view,
                file = n.file,
                img = n.img,

            }).Count();
            var List = result.Select(n => new CategoryFileDownload
            {
                author = n.author,
                Status = n.Status,
                Date = n.Date,
                Id = n.Id,
                name = n.name,
                price = n.price,
                Titel = n.Titel,
                urlcloud = n.urlcloud,
                ShortKey = n.ShortKey,
                Lock = n.Lock,
                DESeo = n.DESeo,
                view = n.view,
                file = n.file,
                img = n.img,


            }).OrderByDescending(p => p.Date).Skip(skip).Take(take).ToList();
            if (favarite==true)
            {
                List = List.OrderByDescending(p => p.view).Skip(skip).Take(take).ToList();
            }
            return new ListFileDownloadViewModel()
            {
                ListFileDownload = List,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        ListFiledownloadUserViewModel IFDownload.GetFileDownloaduseUser(int pageid = 1, int take = 0, string CodeId = null)
        {
            IQueryable<UserFileDownload> result = _db.UserFileDownload;

            if (!string.IsNullOrEmpty(CodeId))
            {
                result = result.Where(p => p.CodeId == CodeId);
            }


            int skip = (pageid - 1) * take;

            var count = result.Include(n => n.FileDownload).Select(n => new FiledownloadUserViewModel
            {
                author = n.CodeId,
                name = n.FileDownload.name,
                IdFD = n.UFDId,
                

            }).Count();
            var list = result.Select(n => new FiledownloadUserViewModel
            {
                author = n.CodeId,
                name = n.FileDownload.name,
                IdFD = n.UFDId

            }).OrderByDescending(p => p.IdFD).Skip(skip).Take(take).ToList();
            return new ListFiledownloadUserViewModel()
            {
                list = list,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }




        bool IFDownload.IsBuyFileDownloaduser(string idcode, int IdFD)
        {
            if (idcode!=null && IdFD!= null)

            {
                return _db.UserFileDownload.Any(p => p.FDId == IdFD && p.userid == _user.GetiduserWhitidcode(idcode));

            }
            return false;
        }

        public bool IsFileExist(string filename)
        {
            var P = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/FileDownload/File", filename);
            return File.Exists(P);
        }


        public bool IsShortKey(string key)
        {
            return _db.filedownload.Any(p => p.ShortKey == key);
        }



        public async Task<List<string>> ListUserFileDownload(int IdFD)
        {
            return  _db.UserFileDownload.Where(p=>p.FDId== IdFD).Select(p=>p.CodeId).ToList();
        }


        public bool IsFileExistByPath(string path, string filename)
        {
            var P = Path.Combine(Directory.GetCurrentDirectory(), path, filename);
            return File.Exists(P);
        }

        public List<string> GetAllMoreTaginFD(int take = 10)
        {
            List<string> resultTagfd = _db.filedownload.ToList().Select(p => p.Tag).ToList();
            var TagFinal = new List<string>();
            foreach (var item in resultTagfd)
            {
                foreach (var item2 in SpelitTag.tag(item))
                {
                    TagFinal.Add(item2);
                }
            }

            List<string> mostFrequentWords = TagFinal.GroupBy(w => w)
                                      .OrderByDescending(g => g.Count()).Select(g => g.Key)
                                      .Take(take).ToList();

            return mostFrequentWords;
        }
    }
}
