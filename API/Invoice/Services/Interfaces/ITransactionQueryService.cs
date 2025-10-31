using Invoice.Models;

namespace Invoice.Services.Interfaces
{
    public interface ITransactionQueryService
    {
        List<TransactionItemModel> QueryTransactions(TransactionQueryRequestModel model);

        ConfigModel GetConfigs();
    }
}
