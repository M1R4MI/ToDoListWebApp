using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoList.DAL.Entities;

namespace ToDoList.DAL.Persistence.Configurations
{
    public class ItemRecordConfiguration : IEntityTypeConfiguration<ItemRecord>
    {
        public void Configure (EntityTypeBuilder<ItemRecord> builder)
        {
            builder.ToTable("items", "taskList");
            builder.HasKey(record => record.Id);

            builder.HasIndex(record => new
            {
                record.Id
            }).IsUnique();
        }
    }
}