using Data.TMU.Model;
using Data.TMU.Model.Course;
using Data.TMU.Model.ImageServer;
using Data.TMU.Model.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface IImageS
    {
        ListImageServerViewModel GetAllUserImageS(int pageid = 1, string filtertitel = null, string codeAuthor = null, int take = 0);
        bool IsShortKey(string key);
    }
}
