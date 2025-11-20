using Core.TMU.Img;
using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.EmailNews;
using Data.TMU.Model.News;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.TMUService
{
    public class NewsRepository : INews
    {
        private ContextTMU _db;
        private IGeneric<FileNews> _gFileNews;
        private IGeneric<User> _guser;

        private IGeneric<NewsComment> _gNewsComment;
        public NewsRepository(ContextTMU db, IGeneric<FileNews> gFileNews, IGeneric<NewsComment> gNewsComment, IGeneric<User> guser)
        {
            _db = db;
            _gFileNews = gFileNews;
            _gNewsComment = gNewsComment;
            _guser = guser;
        }

        public FileNews FindImageNews(int IDFiledNews)
        {
            return _db.FileNews.Find(IDFiledNews);
        }

        public ListNewsViewModel GetAllNews(int pageid = 1, string filtertitel = null, string tag = null, int take = 0, bool Search = false, string idcode = null, bool favarite = false)
        {
            IQueryable<News> result = _db.News;
            if (!string.IsNullOrEmpty(tag) || !string.IsNullOrEmpty(filtertitel))
            {
                result = result.Where(p => p.TitelNews.Contains(filtertitel) || p.Tags.Contains(tag));
            }
            if (!string.IsNullOrEmpty(idcode))
            {
                result = result.Where(p => p.author.Contains(idcode));
            }
            result = result.Where(p => p.IsSearch == Search);
           


            int skip = (pageid - 1) * take;

            var count = result.Include(n => n.FileNews).Select(n => new CategoryNews
            {
                author = n.author,
                Mark = n.Mark,
                DESeo = n.DESeo,
                ShortKey = n.ShortKey,
                subjectNews = n.SubjectNews,
                CountView = n.CountView,
                DescriptionNews = n.DescriptionNews,
                DetaNews = n.DetaNews,
                FileName = n.FileName,
                IdNews = n.IdNews,
                Tags = n.Tags,
                TitelNews = n.TitelNews,
                Sort = n.Sort,
                image = n.FileNews.Where(p => p.IsFirst == true).Single().PathFile

            }).Count();
            var listnews = result.Include(n => n.FileNews).Select(n => new CategoryNews
            {
                author = n.author,
                CountView = n.CountView,
                Mark = n.Mark,
                DESeo = n.DESeo,
                ShortKey = n.ShortKey,
                subjectNews = n.SubjectNews,
                DescriptionNews = n.DescriptionNews,
                DetaNews = n.DetaNews,
                FileName = n.FileName,
                IdNews = n.IdNews,
                Tags = n.Tags,
                TitelNews = n.TitelNews,
                Sort = n.Sort,
                image = n.FileNews.Where(p => p.IsFirst == true).Single().PathFile

            }).ToList();
            if (favarite==true)
            {
                listnews=listnews.OrderByDescending(p => p.CountView).Skip(skip).Take(take).ToList();
            }
            else
            {
                listnews = listnews.OrderByDescending(p => p.DetaNews).Skip(skip).Take(take).ToList();

            }


            return new ListNewsViewModel()
            {
                ListNews = listnews,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public FileNews GetImageFirstnews(int idnews)
        {
            return _db.FileNews.Where(p=>p.IdN==idnews && p.IsFirst==true).Single();
        }

        public List<FileNews> GetImageNews(int IdNews)
        {
            return _db.FileNews.Where(p => p.IdN == IdNews).ToList();
        }

        public bool IsShortKey(string key)
        {
            return _db.News.Any(p => p.ShortKey == key);
        }

        public bool NewsIsImage(int IdNews)
        {
            
            if (GetImageNews(IdNews).Count!=0)
            {
                return true;
            }
            return false;
        }

        public void SetFirstImage(int IDFiledNews,int IdNews)
        {
            if (_db.FileNews.FirstOrDefault(i =>i.IdN==IdNews && i.IsFirst == true)!=null)
            {
                _db.FileNews.First(i => i.IdN == IdNews && i.IsFirst == true).IsFirst = false;

            }
            FindImageNews(IDFiledNews).IsFirst = true;
            _db.SaveChanges();
        }

        public Tuple<List<NewsComment>, int, int> GetAllNewsComment(int newsid, int pageid = 1)
        {
            int take = 15;
            int skip = (pageid - 1) * take;
            int pagecount = _db.NewsComment.Where(p => p.idC == newsid && p.Parentid==null).Count() / take;
            return Tuple.Create(_db.NewsComment.Include(p => p.User).Where(p => p.idC == newsid && p.Parentid == null).OrderByDescending(p=>p.Date)/*.Skip(skip).Take(take)*/.ToList(), pagecount, pageid);


        }

        public NewsComment newscomment(int idnewscomment)
        {
            return _db.NewsComment.Include(p=>p.User).SingleOrDefault(p => p.IsAllow == false && p.Id==idnewscomment);
        }

        public bool IsSubcomment(int Idnewscomment)
        {
            return _db.NewsComment.Any(p => p.Parentid == Idnewscomment);
        }

        public List<NewsComment> GetParentNewsComment(int Idnewscomment)
        {
            return _db.NewsComment.Include(p => p.User).Where(p => p.Parentid == Idnewscomment).OrderByDescending(p => p.Date).ToList();
        }

        public int GetCountNews()
        {
            return _db.News.Count();
        }

        public int GetCountCommentAllNews(int idU, int parrent, bool visit)
        {

            if (parrent == 0)
            {
                return _db.NewsComment.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.Parentid == null && p.IsVisit == visit).ToList().Count();

            }

            return _db.NewsComment.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.Parentid == parrent && p.IsVisit == visit).ToList().Count();
        }

        public int GetCountCommentNews(int idU, int idN, int parrent, bool visit)
        {

            if (parrent == 0)
            {
                return _db.NewsComment.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.Parentid == null && p.idC == idN && p.IsVisit == visit).ToList().Count();

            }
            return _db.NewsComment.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.idC == idN && p.Parentid == parrent && p.IsVisit == visit).ToList().Count();
        }

        public async Task<bool> AddEmailSendNews(string Email)
        {
            if (!await IsExistEmailSendNews(Email))
            {
                EmailNews emailNews = new EmailNews()
                {
                    Email = Email,
                    Active = true,
                };
                _db.EmailNews.Add(emailNews);
                _db.SaveChanges();
               return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        public Task<bool> IsExistEmailSendNews(string Email)
        {

            return Task.FromResult(_db.EmailNews.Any(p=>p.Email==Email));
        }

        public  Task<List<EmailNews>> GetAllEmailSendNews()
        {
            return  _db.EmailNews.Where(p=>p.Active==true).ToListAsync();
        }
    }
}
