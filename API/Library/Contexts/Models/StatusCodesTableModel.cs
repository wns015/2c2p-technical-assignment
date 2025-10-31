using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Contexts.Models
{
    [Table("StatusCodes")]
    public class StatusCodesTableModel : BaseModel
    {
        [Column("Status")]
        public string Status { get; set; }

        [Column("StatusCode")]
        public string StatusCode { get; set; }
    }
}
