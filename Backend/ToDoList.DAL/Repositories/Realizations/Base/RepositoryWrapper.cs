using ToDoList.DAL.Entities;
using ToDoList.DAL.Persistence;
using ToDoList.DAL.Repositories.Base;
using ToDoList.DAL.Repositories.Interfaces.Item;

namespace ToDoList.DAL.Repositories.Realizations.Base
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private readonly ToDoListDbContext _dbContext;
        
        private IItemRepository _itemsRepository;

        public RepositoryWrapper(ToDoListDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IItemRepository ItemRepository
        {
            get
            {
                if (_itemsRepository is null)
                {
                    _itemsRepository = new ItemRecordRepository(_dbContext);
                }

                return _itemsRepository;
            }
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}