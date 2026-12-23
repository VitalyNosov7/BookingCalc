using BookingCalc.ServiceData;

namespace BookingCalc.Repositories
{
    public interface IAUDRepository<TEntity> where TEntity : class
    {
        event Action<TEntity, ChangeType>? Changed;

        List<TEntity> GetAll();
        TEntity? GetById(int id);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        void DeleteRange(IEnumerable<TEntity> entities);
    }
}
