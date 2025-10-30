using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Contexts.Models
{
    public class BaseModel
    {
        [Column("Id")]
        public Guid Id { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; }

        [Column("CreateDate")]
        public DateTime CreateDate = DateTime.Now;
    }
}
