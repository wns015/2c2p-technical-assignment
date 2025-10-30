using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Contexts.Models
{
    [Table("Transactions")]
    public class TransactionsTableModel : BaseModel
    {
        [Column("TransactionId")]
        public string TransactionId { get; set; }

        [Column("FileUploadHistoryFK")]
        [ForeignKey("FileUploadHistory")]
        public Guid FileUploadHistoryFK { get; set; }

        [Column("Amount")]
        public decimal Amount { get; set; }

        [Column("CurrencyFK")]
        [ForeignKey("Currencies")]
        public Guid CurrencyFK { get; set; }

        [Column("StatusFK")]
        [ForeignKey("StatusCodes")]
        public Guid StatusFK { get; set; }

        [Column("TransactionDate")]
        public DateTime TransactionDate { get; set; }

        public virtual CurrenciesTableModel Currencies { get; set; }
        public virtual StatusCodesTableModel StatusCodes { get; set; }
        public virtual FileUploadHistoryTableModel FileUploadHistory { get; set; }
    }
}
