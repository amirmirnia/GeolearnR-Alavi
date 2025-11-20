using Data.TMU.Model;
using Data.TMU.Model.Course;
using Data.TMU.Model.News;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface ICourse
    {
        ListCourseViewModel GetAllCourse(int pageid=1,string filtertitel=null,string tag=null, int take=0,string codeAuthor=null,string mony=null,bool favarite = false);
        Tuple<bool,int> IsandcountCourseVideo(int courseid);
        ListCourseVideoViewModel GetAllVideoCourse(int pageid = 1, string filtertitel = null, int take = 0,int idcourse=0);
        int GetCountCourse();
        int GetCountCommentAllCourse(int idU, int parrent, bool visit);
        int GetCountCommentCourse(int idU, int idC, int parrent, bool visit);

        int GetCoutVideoCourse(int idcourse);
        Tuple<List<CourseComment>, int, int> GetAllCourseComment(int courseid, int pageid = 1);
        public CourseComment Coursecomment(int idCoursecomment);

        bool IsSubcomment(int IdCoursecomment);

        public List<CourseComment> GetParentCourseComment(int IdCoursecomment);

        void AddCoursUser(string idcode,int Idcourse);
        bool IsBuyCurseuser(string idcode, int Idcourse);
        List<int> GetIdCommentCourse(int idcourse);
        bool DeleteAllcommentcourse(List<int> idcomment);
        bool IsFileExist(string filename);
        bool IsFileExistByPath(string path,string filename);
        Tuple<string, string, string> GetTimeCourse(int idCourse);
        ListCourseUserViewModel GetAllCourseUser(int pageid = 1, int take = 0, string CodeId = null);
        bool IsShortKey(string key);
       Task<List<string>> ListUserRegisterCourse(int idcourse);
        Task<List<string>> ListEmailwhitCodeId(List<string>? idCode);
        List<string> GetAllMoreTaginCourse(int take=10);
    }
}
