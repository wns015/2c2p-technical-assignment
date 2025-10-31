using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Contexts.Models
{
    [Table("FileUploadHistory")]
    public class FileUploadHistoryTableModel : BaseModel
    {
        [Column("FileName")]
        public string FileName { get; set; }
    }
}
