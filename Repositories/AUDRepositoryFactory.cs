using BookingCalc.DataBase;

namespace BookingCalc.Repositories
{
    public class AUDRepositoryFactory : IAUDRepositoryFactory
    {
        private readonly Func<ApplicationContext> _contextFactory;
        private readonly Dictionary<Type, object> _repositories = new();

        public AUDRepositoryFactory(Func<ApplicationContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IAUDRepository<TEntity> Get<TEntity>() where TEntity : class
        {
            lock (_repositories)
            {
                if (!_repositories.TryGetValue(typeof(TEntity), out var repo))
                {
                    repo = new AUDRepository<TEntity>(_contextFactory);
                    _repositories[typeof(TEntity)] = repo;
                }
                return (IAUDRepository<TEntity>)repo;
            }
        }
    }
}
