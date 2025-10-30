using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Contexts.Models
{
    [Table("FileUploadHistory")]
    public class FileUploadHistoryTableModel : BaseModel
    {
        [Column("FileName")]
        public string FileName { get; set; }
    }
}
