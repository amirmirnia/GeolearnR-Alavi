using Core.TMU.Genarator;
using Core.TMU.Img;
using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.Course;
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
    public class CourseRepository : ICourse
    {
        private ContextTMU _db;
        private IUser _user;
        private IGeneric<User> _guser;

        private IGeneric<CourseComment> gCourseComment;
        public CourseRepository(ContextTMU db, IUser user, IGeneric<CourseComment> _gCourseComment, IGeneric<User> guser)
        {
            _db = db;
            _user = user;
            gCourseComment = _gCourseComment;
            _guser = guser;

        }

        public void AddCoursUser(string idcode, int Idcourse)
        {
            UserCourse userCourse = new UserCourse()
            {
                CourseId = Idcourse,
                userid = _user.GetiduserWhitidcode(idcode),
                CodeId = idcode
            };
            _db.Add(userCourse);
            _db.SaveChanges();

        }

        public ListCourseViewModel GetAllCourse(int pageid = 1, string filtertitel = null, string tag = null, int take = 0, string codeAuthor = null, string mony = null, bool favarite = false)
        {
            IQueryable<Course> result = _db.Courses;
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

            var count = result.Select(n => new Categorycorse
            {
                author = n.author,
                Status = n.Status,
                Date = n.Date,
                Id = n.Id,
                img = n.img,
                name = n.name,
                price = n.price,
                Titel = n.Titel,
                ShortKey = n.ShortKey,
                Lock = n.Lock,
                DESeo = n.DESeo,
                view = n.view,
                Sort = n.Sort

            }).Count();
            var Listcourse = result.Select(n => new Categorycorse
            {
                author = n.author,
                Status = n.Status,
                Date = n.Date,
                Id = n.Id,
                img = n.img,
                name = n.name,
                price = n.price,
                Titel = n.Titel,
                ShortKey = n.ShortKey,
                Lock = n.Lock,
                DESeo = n.DESeo,
                view = n.view,
                Sort = n.Sort
            }).ToList();
            if (favarite == true)
            {
                Listcourse = Listcourse.OrderByDescending(p => p.view).Skip(skip).Take(take).ToList();
            }
            else
            {
                Listcourse = Listcourse.OrderByDescending(p => p.Date).Skip(skip).Take(take).ToList();

            }
            return new ListCourseViewModel()
            {
                Listcourse = Listcourse,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public ListCourseUserViewModel GetAllCourseUser(int pageid = 1, int take = 0, string CodeId = null)
        {
            IQueryable<UserCourse> result = _db.UserCourse;

            if (!string.IsNullOrEmpty(CodeId))
            {
                result = result.Where(p => p.CodeId == CodeId);
            }




            int skip = (pageid - 1) * take;

            var count = result.Include(n => n.Course).Select(n => new CourseUserViewModel
            {
                author = n.CodeId,
                name = n.Course.name,
                img = n.Course.img,
                IdCourse = n.CourseId

            }).Count();
            var ListcourseUser = result.Select(n => new CourseUserViewModel
            {
                author = n.CodeId,
                name = n.Course.name,
                img = n.Course.img,
                IdCourse = n.CourseId

            }).OrderByDescending(p => p.IdCourse).Skip(skip).Take(take).ToList();
            return new ListCourseUserViewModel()
            {
                CourseUserViewModel = ListcourseUser,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public Tuple<List<CourseComment>, int, int> GetAllCourseComment(int courseid, int pageid = 1)
        {
            int take = 15;
            int skip = (pageid - 1) * take;
            int pagecount = _db.courseComments.Where(p => p.Parentid == null && p.idC == courseid).Count() / take;
            return Tuple.Create(_db.courseComments.Include(p => p.User).Where(p => p.Parentid == null && p.idC == courseid).OrderByDescending(p => p.Date).Skip(skip).Take(take).ToList(), pagecount, pageid);


        }

        public ListCourseVideoViewModel GetAllVideoCourse(int pageid = 1, string filtertitel = null, int take = 0, int idcourse = 0)
        {
            IQueryable<FileCourse> result = _db.FileCourse;
            if (!string.IsNullOrEmpty(filtertitel))
            {
                result = result.Where(p => p.name.Contains(filtertitel));
            }
            result = result.Where(p => p.IdC == idcourse);

            int skip = (pageid - 1) * take;

            var count = result.Select(n => new FileCourse
            {
                author = n.author,
                Date = n.Date,
                file = n.file,
                Hour = n.Hour,
                minet = n.minet,
                secend = n.secend,
                fileCode = n.fileCode,
                IdC = n.IdC,
                Lock = n.Lock,
                name = n.name,
                IdFC = n.IdFC,
                sort = n.sort,
                description = n.description,


            }).Count();
            var ListcourseVideo = result.Select(n => new FileCourse
            {
                author = n.author,
                Date = n.Date,
                file = n.file,
                Hour = n.Hour,
                minet = n.minet,
                secend = n.secend,
                fileCode = n.fileCode,
                IdC = n.IdC,
                Lock = n.Lock,
                name = n.name,
                IdFC = n.IdFC,
                sort = n.sort,
                description = n.description

            }).OrderBy(p => p.sort).Skip(skip).Take(take).ToList();
            return new ListCourseVideoViewModel()
            {
                ListcourseVideo = ListcourseVideo,
                CountPage = (count / take) + 1,
                IdPage = pageid
            };
        }

        public int GetCoutVideoCourse(int idcourse)
        {
            return _db.FileCourse.Where(p => p.IdC == idcourse).Count();
        }

        public bool IsBuyCurseuser(string idcode, int Idcourse)
        {
            if (idcode != null && Idcourse != null)

            {
                return _db.UserCourse.Any(p => p.CourseId == Idcourse && p.userid == _user.GetiduserWhitidcode(idcode));

            }
            return false;
        }

        public bool IsFileExist(string filename)
        {
            var P = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/video/Course", filename);
            return File.Exists(P);
        }

        public Tuple<string, string, string> GetTimeCourse(int idCourse)
        {


            IQueryable<FileCourse> resualt = _db.FileCourse;
            var hour = ((_db.FileCourse.Where(p => p.IdC == idCourse)).ToList().Sum(p => int.Parse(p.Hour))).ToString("00");
            var minet = (resualt.Where(p => p.IdC == idCourse).ToList().Sum(p => (int.Parse(p.minet)))).ToString("00");
            var secend = (resualt.Where(p => p.IdC == idCourse).ToList().Sum(p => (int.Parse(p.secend)))).ToString("00");

            Core.TMU.Convertor.ConvertTime.ConvertTimeSpan(ref hour, ref minet, ref secend);
            return new Tuple<string, string, string>(hour, minet, secend);

        }

        public Tuple<bool, int> IsandcountCourseVideo(int courseid)
        {
            return Tuple.Create(_db.FileCourse.Any(p => p.IdC == courseid), _db.FileCourse.Where(p => p.IdC == courseid).Count());
        }

        public bool IsShortKey(string key)
        {
            return _db.Courses.Any(p => p.ShortKey == key);
        }

        public List<int> GetIdCommentCourse(int idcourse)
        {
            return _db.courseComments.Where(p => p.idC == idcourse).Select(p => p.Id).ToList();
        }

        public bool DeleteAllcommentcourse(List<int> idcomment)
        {

            try
            {
                gCourseComment.DeleteWhitList(idcomment);
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public CourseComment Coursecomment(int idCoursecomment)
        {
            return _db.courseComments.Include(p => p.User).SingleOrDefault(p => p.IsAllow == false && p.Id == idCoursecomment);
        }

        public bool IsSubcomment(int IdCoursecomment)
        {
            return _db.courseComments.Any(p => p.Parentid == IdCoursecomment);
        }

        public List<CourseComment> GetParentCourseComment(int IdCoursecomment)
        {
            return _db.courseComments.Include(p => p.User).Where(p => p.Parentid == IdCoursecomment).OrderByDescending(p => p.Date).ToList();
        }

        public int GetCountCourse()
        {
            return _db.Courses.Count();
        }

        public async Task<List<string>> ListUserRegisterCourse(int idcourse)
        {
            return _db.UserCourse.Where(p => p.CourseId == idcourse).Select(p => p.CodeId).ToList();
        }

        public async Task<List<string>> ListEmailwhitCodeId(List<string>? idCode)
        {
            List<string> listemail = new List<string> { };
            foreach (var item in idCode)
            {
                listemail.Add(_user.FindUser(item).Email);
            }
            return listemail;
        }

        public bool IsFileExistByPath(string path, string filename)
        {
            var P = Path.Combine(Directory.GetCurrentDirectory(), path, filename);
            return File.Exists(P);
        }

        public int GetCountCommentAllCourse(int idU, int parrent, bool visit)
        {
            if (parrent == 0)
            {
                return _db.courseComments.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.Parentid == null && p.IsVisit == visit).ToList().Count();

            }
            return _db.courseComments.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.Parentid == parrent && p.IsVisit == visit).ToList().Count();

        }

        public int GetCountCommentCourse(int idU, int idC, int parrent, bool visit)
        {
            if (parrent == 0)
            {
                return _db.courseComments.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.idC == idC && p.Parentid == null && p.IsVisit == visit).ToList().Count();

            }
            return _db.courseComments.Where(p => p.idAuthor == _guser.GetById(idU).IdCode && p.idC == idC && p.Parentid == parrent && p.IsVisit == visit).ToList().Count();

        }

        public List<string> GetAllMoreTaginCourse(int take = 10)
        {
            List<string> resultTagCourse = _db.Courses.ToList().Select(p => p.Tag).ToList();
            var TagFinal = new List<string>();
            foreach (var item in resultTagCourse)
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
