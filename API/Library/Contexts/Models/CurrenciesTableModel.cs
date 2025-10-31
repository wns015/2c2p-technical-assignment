using System.ComponentModel.DataAnnotations.Schema;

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
