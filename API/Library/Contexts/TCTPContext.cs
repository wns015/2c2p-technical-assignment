using Library.Contexts.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Contexts
{
    public class TCTPContext : DbContext
    {
        public TCTPContext(DbContextOptions<TCTPContext> options) : base(options) { }

        public virtual DbSet<StatusCodesTableModel> statusCodesTableModels { get; set; }
        public virtual DbSet<CurrenciesTableModel> currenciesTableModels { get; set; }
        public virtual DbSet<TransactionsTableModel> transactionsTableModels { get; set; }
        public virtual DbSet<FileUploadHistoryTableModel> fileUploadHistoryTableModels { get; set;}
    }
}
