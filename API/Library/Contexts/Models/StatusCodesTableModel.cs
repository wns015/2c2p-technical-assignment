using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
