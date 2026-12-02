using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.DAL.Enums;

namespace ToDoList.DAL.Entities
{
    [Table("items", Schema = "taskList")]
    public class ItemRecord
    {
        public const int TileMaxLength = 200;
        public const int DescriptionMaxLength = 2000;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(TileMaxLength)]
        public string? Title { get; set; }

        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        public Status TaskStatus { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}