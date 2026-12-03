using Ardalis.Specification;
using ToDoList.DAL.Entities;

namespace ToDoList.DAL.Repositories.Interfaces.Item
{
    public interface IItemRepository : IRepositoryBase<ItemRecord>
    {
        Task<IEnumerable<ItemRecord>> GetItemByIdAsync(int itemId);
        Task<ItemRecord?> GetByTitleAsync(string title);

    }
}