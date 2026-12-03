using Microsoft.EntityFrameworkCore;
using ToDoList.DAL.Entities;
using ToDoList.DAL.Persistence;

namespace ToDoList.xUnitTest.Persistence
{
    public class ToDoListDbContextModelTests
    {
        [Fact]
        public void Model_WhenBuilt_ShouldConfigureItem()
        {
            var options = new DbContextOptionsBuilder<ToDoListDbContext>()
                .UseSqlServer(
                    "Server=.;Database=Test;")
                .Options;

            var context = new ToDoListDbContext(options);

            var entityType = context.Model.FindEntityType(typeof(ItemRecord));

            Assert.NotNull(entityType);

            var itemTitle = entityType.FindProperty(
                nameof(ItemRecord.Title));
            var itemDescription = entityType.FindProperty(
                nameof(ItemRecord.Description));

            Assert.NotNull(itemTitle);
            Assert.NotNull(itemDescription);
            Assert.Equal(ItemRecord.TileMaxLength, itemTitle.GetMaxLength());
            Assert.Equal(ItemRecord.DescriptionMaxLength, itemDescription.GetMaxLength());
        }
    }
}