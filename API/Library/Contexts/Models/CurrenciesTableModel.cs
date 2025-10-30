using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Contexts.Models
{
    [Table("Currencies")]
    public class CurrenciesTableModel : BaseModel
    {
        [Column("Name")]
        public string Name { get; set; }

        [Column("Code")]
        public string CurrencyCode { get; set; }
    }
}
