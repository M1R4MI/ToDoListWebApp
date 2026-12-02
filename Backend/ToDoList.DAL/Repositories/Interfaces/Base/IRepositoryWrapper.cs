namespace ToDoList.DAL.Repositories.Base
{
    public interface IRepositoryWrapper
    {
        public int SaveChanges();
        
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}