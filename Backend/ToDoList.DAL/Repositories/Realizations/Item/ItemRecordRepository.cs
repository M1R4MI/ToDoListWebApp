using Ardalis.Specification.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDoList.DAL.Entities;
using ToDoList.DAL.Persistence;
using ToDoList.DAL.Repositories.Interfaces.Item;

namespace ToDoList.DAL.Repositories.Realizations
{
    public class ItemRecordRepository
        : RepositoryBase<ItemRecord>, IItemRepository
    {
        private readonly ToDoListDbContext _dbContext;
        public ItemRecordRepository(ToDoListDbContext dbContext)
            : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<ItemRecord>> GetItemByIdAsync(int itemId)
        {
            return await _dbContext.Set<ItemRecord>()
                .Where(x => x.Id == itemId)
                .Include(x => x.Title)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<ItemRecord?> GetByTitleAsync(string title)
        {
            return await _dbContext.Set<ItemRecord>()
                .FirstOrDefaultAsync(x => x.Title == title);
        }
    }
}