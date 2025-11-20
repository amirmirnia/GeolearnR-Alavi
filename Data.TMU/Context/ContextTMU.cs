using Data.TMU.Model;
using Data.TMU.Model.baner;
using Data.TMU.Model.Chat;
using Data.TMU.Model.Course;
using Data.TMU.Model.Discount;
using Data.TMU.Model.EmailNews;
using Data.TMU.Model.FileDownload;
using Data.TMU.Model.Image;
using Data.TMU.Model.ImageServer;
using Data.TMU.Model.Menu;
using Data.TMU.Model.Nav;
using Data.TMU.Model.News;
using Data.TMU.Model.Page;
using Data.TMU.Model.Slider;
using Data.TMU.Model.Wallet;
using Data.TMU.Permissions;
using Data.TMU.User;
using Microsoft.EntityFrameworkCore;

namespace Data.TMU.Context
{
    public class ContextTMU : DbContext
    {

        public ContextTMU(DbContextOptions<ContextTMU> options) : base(options)
        {

        }
        public DbSet<News> News { get; set; }
        public DbSet<FileNews> FileNews { get; set; }
        public DbSet<permission> Permissions { get; set; }
        public DbSet<Model.User> Users { set; get; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<Navbar> Navbars { get; set; }
        public DbSet<FilePage> FilePages { get; set; }
        public DbSet<ImagePage> imagePages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<FileCourse> FileCourse { get; set; }
        public DbSet<Slider> Sliders { get; set; }

        public DbSet<CourseComment> courseComments { get; set; }
        public DbSet<NewsComment> NewsComment { get; set; }
        public DbSet<Wallet> Wallet { get; set; }

        public DbSet<walletType> walletType { get; set; }
        public DbSet<UserCourse> UserCourse { get; set; }

        public DbSet<DisCount> DisCounts { get; set; }

        DbSet<User.Useronline> Useronline { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<Chatmessage> Chatmessage { get; set; }

        public DbSet<ImageServer> ImageServer { get; set; }
        public DbSet<FileDownload> filedownload { get; set; }
        public DbSet<UserFileDownload> UserFileDownload { get; set; }
        public DbSet<EmailNews> EmailNews { get; set; }
        public DbSet<baner> Baner { get; set; }


        #region modelBuilder

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            base.OnModelCreating(modelBuilder);
        }


        #endregion



    }
}
