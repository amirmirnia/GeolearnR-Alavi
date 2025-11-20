using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface IGeneric<TEntity> where TEntity:class
    {
        IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> where = null);

        TEntity GetEntity(Expression<Func<TEntity, bool>> where = null);
        TEntity GetById(int Id);
        Task Updateasync(TEntity entity);

        IEnumerable<TEntity> GetAll();
       Task<IEnumerable<TEntity>> GetAllasync();
        void Insert(TEntity entity);

        void  Update(TEntity entity);

        void Delete(int id);
        void Delete(TEntity entity);
        Task Deleteasync(TEntity entity);
        Task<TEntity> GetByIdasync(int Id);
        void Detached(TEntity entity);


        #region File
        void DeleteWhitList(List<int> IdFile);

        #endregion
    }
}
