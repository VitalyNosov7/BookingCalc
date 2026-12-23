namespace BookingCalc.Repositories
{
    public interface IAUDRepositoryFactory
    {
        IAUDRepository<TEntity> Get<TEntity>() where TEntity : class;
    }
}
