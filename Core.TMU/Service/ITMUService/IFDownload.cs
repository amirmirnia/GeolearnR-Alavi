using Data.TMU.Model;
using Data.TMU.Model.FileDownload;
using Data.TMU.Model.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface IFDownload
    {
        ListFileDownloadViewModel GetAllFileDownload (int pageid=1,string filtertitel=null,string tag=null, int take=0,string codeAuthor=null,string mony=null,bool favarite = false);

        void AddFileDownloadUser(string idcode,int IdFD);
        bool IsBuyFileDownloaduser(string idcode, int IdFD);
        bool IsFileExist(string filename);
        bool IsFileExistByPath(string path,string filename);
        ListFiledownloadUserViewModel GetFileDownloaduseUser(int pageid = 1, int take = 0, string CodeId = null);
        bool IsShortKey(string key);
       Task<List<string>> ListUserFileDownload(int IdFD);
        List<string> GetAllMoreTaginFD(int take = 10);


    }
}
