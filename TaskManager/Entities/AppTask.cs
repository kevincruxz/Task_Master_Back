using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Entities
{
    public class AppTask
    {
        public int Id { get; set; }

        [Column("title")]
        public required string Title { get; set; }

        [Column("description")]
        public required string Description { get; set; }

        [Column("completed")]
        public bool Completed { get; set; }

        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }

        [Column("updatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("userId")]
        public int UserId { get; set; }
    }
}
