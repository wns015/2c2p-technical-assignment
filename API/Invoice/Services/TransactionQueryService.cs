using Invoice.Models;
using Invoice.Services.Interfaces;
using Library.Contexts.Models;
using Library.Exceptions;
using Library.Logs;
using Library.Repositories;

namespace Invoice.Services
{
    public class TransactionQueryService : ITransactionQueryService
    {
        private readonly string serviceName = "TransactionQuery";
        private readonly IRepository<TransactionsTableModel> transactionsRepository;
        private readonly IRepository<CurrenciesTableModel> currenciesRepository;
        private readonly IRepository<StatusCodesTableModel> statusCodeRepository;

        public TransactionQueryService(IRepository<TransactionsTableModel> transactionsRepository, IRepository<CurrenciesTableModel> currenciesRepository, IRepository<StatusCodesTableModel> statusCodeRepository)
        {
            this.transactionsRepository = transactionsRepository;
            this.currenciesRepository = currenciesRepository;
            this.statusCodeRepository = statusCodeRepository;
        }

        public List<TransactionItemModel> QueryTransactions(TransactionQueryRequestModel model)
        {
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [QueryTransactions] | Start query for transactions]");
            var result = new List<TransactionItemModel>();

            if (model == null)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [QueryTransactions] | Model is null");
                throw new InvalidParameterException("Request model is null");
            }

            try
            {
                

                var fromDate = model.FromDate.HasValue ? model.FromDate.Value : DateTime.MinValue;
                var toDate = model.ToDate.HasValue ? model.ToDate.Value : DateTime.MaxValue;

                if(model.Status == null)
                {
                    //do something
                }
                
                var query = transactionsRepository.FindAll(p => p.TransactionDate >= fromDate && p.TransactionDate <= toDate 
                    && (model.Currency == null || p.Currencies.CurrencyCode == model.Currency) && (model.Status == null || p.StatusCodes.StatusCode == model.Status) 
                    && p.IsActive);


                result = query.Select(p => new TransactionItemModel
                {
                    TransactionId = p.TransactionId,
                    TransactionAmount = $"{p.Amount.ToString("N2")} {p.Currencies.CurrencyCode}",
                    TransactionStatus = p.StatusCodes.StatusCode
                }).ToList();
            }
            catch (Exception ex)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [QueryTransactions] | {ex.InnerException}");
                throw new Exception("Error retrieving data");
            }

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [QueryTransactions] | End query for transactions]");
            return result;
        }

        public ConfigModel GetConfigs()
        {
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [GetConfigs] | Start get configs]");
            var config = new ConfigModel();

            try
            {
                config.CurrencyCodeList = currenciesRepository.FindAll(p => p.IsActive).Select(o => o.CurrencyCode).OrderBy(m => m).ToList();
                config.StatusCodeList = statusCodeRepository.FindAll(p => p.IsActive).GroupBy(o => o.StatusCode).Select(m => m.Key).OrderBy(m => m).ToList();
            }
            catch (Exception ex)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [GetConfigs] | {ex.InnerException}");
                throw new Exception("Error retrieving configs");
            }

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [GetConfigs] | End get configs]");
            return config;
        }
    }
}
