using Data.TMU.Model.EmailNews;
using Data.TMU.Model.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface INews
    {
        ListNewsViewModel GetAllNews(int pageid=1,string filtertitel=null,string tag=null, int take=0,bool Search=false,string author = null ,bool favarite = false);
        FileNews GetImageFirstnews(int idnews);
        bool IsShortKey(string key);
        int GetCountCommentAllNews(int idU, int parrent, bool visit);
        int GetCountCommentNews(int idU, int idN, int parrent, bool visit);
        public Tuple<List<NewsComment>, int, int> GetAllNewsComment(int newsid, int pageid = 1);
        public NewsComment newscomment(int idnewscomment);
        int GetCountNews();

        bool IsSubcomment(int Idnewscomment);

        public List<NewsComment> GetParentNewsComment(int Idnewscomment);

        #region FileNews
        List<FileNews> GetImageNews(int IdNews);
        bool NewsIsImage(int IdNews);
        void SetFirstImage(int IDFiledNews, int IdNews);
        FileNews FindImageNews(int IDFiledNews);


        #endregion

        #region AddEmailSendNews
        Task<bool> AddEmailSendNews(string Email);
        Task<bool> IsExistEmailSendNews(string Email);
        Task<List<EmailNews>> GetAllEmailSendNews();
        #endregion


    }
}
