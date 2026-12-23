using BookingCalc.DataBase;
using BookingCalc.ServiceData;
using Microsoft.EntityFrameworkCore;

namespace BookingCalc.Repositories
{
    public class AUDRepository<TEntity> : IAUDRepository<TEntity> where TEntity : class
    {
        private readonly Func<ApplicationContext> _contextFactory;

        public event Action<TEntity, ChangeType>? Changed;

        public AUDRepository(Func<ApplicationContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public List<TEntity> GetAll()
        {
            using var db = _contextFactory();
            return db.Set<TEntity>().AsNoTracking().ToList();
        }

        public List<TEntity> GetAll(Func<IQueryable<TEntity>, IQueryable<TEntity>>? configure = null)
        {
            using var db = _contextFactory();
            var query = db.Set<TEntity>().AsNoTracking();
            var result = configure is null
                ? query.ToList()
                : configure(query).ToList();
            return result;
        }

        public TEntity? GetById(int id)
        {
            using var db = _contextFactory();
            return db.Set<TEntity>().Find(id);
        }

        public void Add(TEntity entity)
        {
            using var db = _contextFactory();
            db.Set<TEntity>().Add(entity);
            db.SaveChanges();
            OnChanged(entity, ChangeType.Added);
        }

        public void Update(TEntity entity)
        {
            using var db = _contextFactory();
            db.Set<TEntity>().Update(entity);
            db.SaveChanges();
            OnChanged(entity, ChangeType.Updated);
        }

        public void Delete(TEntity entity)
        {
            using var db = _contextFactory();
            db.Set<TEntity>().Remove(entity);
            db.SaveChanges();
            OnChanged(entity, ChangeType.Deleted);
        }

        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            var list = entities.ToList();
            using var db = _contextFactory();
            db.Set<TEntity>().RemoveRange(list);
            db.SaveChanges();
            // одно событие на всю пачку — UI не захлебнётся
            foreach (var e in list)
                OnChanged(e, ChangeType.Deleted);
        }

        private void OnChanged(TEntity entity, ChangeType type)
            => Changed?.Invoke(entity, type);
    }
}
