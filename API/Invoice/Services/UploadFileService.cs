using Invoice.Models;
using Invoice.Services.Interfaces;
using Library.Contexts.Models;
using Library.Exceptions;
using Library.Logs;
using Library.Repositories;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using Invoice.Utils;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;

namespace Invoice.Services
{
    public class UploadFileService : IUploadFileService
    {
        private readonly IConfiguration config;
        private readonly IRepository<TransactionsTableModel> transactionsRepository;
        private readonly IRepository<FileUploadHistoryTableModel> fileHistoryRepository;
        private readonly IRepository<CurrenciesTableModel> currenciesRepository;
        private readonly IRepository<StatusCodesTableModel> statusCodeRepository;
        private readonly string serviceName = "Upload File Service";
        private const long MaxFileSize = 1 * 1024 * 1024; //1 MB
        private readonly string[] allowedExtensions = [".csv", ".xml"];
        private readonly string[] validStatuses = ["approved", "rejected", "failed", "done", "finished"];

        public UploadFileService(IConfiguration config, 
            IRepository<TransactionsTableModel> transactionsRepository, 
            IRepository<FileUploadHistoryTableModel> fileHistoryRepository,
            IRepository<CurrenciesTableModel> currenciesRepository,
            IRepository<StatusCodesTableModel> statusCodeRepository)
        {
            this.config = config;
            this.transactionsRepository = transactionsRepository;
            this.fileHistoryRepository = fileHistoryRepository;
            this.currenciesRepository = currenciesRepository;
            this.statusCodeRepository = statusCodeRepository;
        }

        public async Task<string> UploadFile(IFormFile file)
        {
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [UploadFile] | Begin Upload File");
            if (file == null || file.Length == 0)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | No file was uploaded");
                throw new InvalidFileException("No file was uploaded");
            }

            var uploadedFile = fileHistoryRepository.Find(p => p.FileName == file.FileName && p.IsActive);

            if (uploadedFile != null)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | File has already been imported");
                throw new InvalidFileException("File has already been imported");
            }

            if (file.Length > MaxFileSize)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | File size exceeds maximum file size.");
                throw new InvalidFileException("File size too large");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | Invalid file type");
                throw new InvalidFileException("Invalid file type");
            }

            var data = new List<UploadDataModel>();

            try
            {
                using var stream = file.OpenReadStream();
                switch (extension)
                {
                    case ".csv":
                        data = await ProcessCsvDataAsync(stream);
                        break;
                    case ".xml":
                        data = await ProcessXmlDataAsync(stream);
                        break;
                    default:
                        GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | Invalid file type");
                        throw new InvalidFileException("Invalid file type");
                }
            }
            catch (Exception ex) when (ex is not InvalidFileException)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [UploadFile] | {ex.Message}");
                throw new Exception(ex.Message);
            }

            var fileUploadRecord = new FileUploadHistoryTableModel
            {
                FileName = file.FileName,
                IsActive = true,
                CreateDate = DateTime.Now
            };

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [UploadFile] | Insert File Upload History");
            fileHistoryRepository.Add(fileUploadRecord);
            await fileHistoryRepository.SaveChangesAsync();

            var uploadFileGuid = fileHistoryRepository.Find(p => p.FileName == file.FileName && p.IsActive).Id;

            var tableData = ConvertToTable(data, uploadFileGuid);

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [UploadFile] | Insert Transaction records");
            transactionsRepository.AddRange(tableData);
            await transactionsRepository.SaveChangesAsync();

            return "File was imported successfully";
        }

        public async Task<string> ResetData()
        {
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [ResetData] | Begin resetting data");
            try
            {
                var activeFileHistory = fileHistoryRepository.FindAll(p => p.IsActive);
                await activeFileHistory.ExecuteUpdateAsync(setters => setters.SetProperty(p => p.IsActive, false));

                var activeTransactions = transactionsRepository.FindAll(p => p.IsActive);
                await activeTransactions.ExecuteUpdateAsync(setters => setters.SetProperty(p => p.IsActive, false));
            }
            catch (Exception ex)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [ResetData] | {ex}");
                throw new Exception("Error updating database records");
            }

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [ResetData] | End of reset data");
            return "Reset data successfully";
        }

        private async Task<List<UploadDataModel>> ProcessCsvDataAsync(Stream filestream)
        {
            string methodName = "ProcessCsvDataAsync";
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [{methodName}] | Begin processing csv file");

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                IgnoreBlankLines = true,
                TrimOptions = TrimOptions.Trim
            };

            using var reader = new StreamReader(filestream);
            using var csv = new CsvReader(reader, config);

            var records = new List<UploadDataModel>();
            int rowNumber = 1;

            var hasInvalidData = false;

            while (await csv.ReadAsync())
            {
                var rawRecord = csv.Parser.Record;

                if (rawRecord == null || rawRecord.Length != 5)
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [ProcessCsvData] | Incomplete data found at item {rowNumber}");
                    hasInvalidData = true;
                    rowNumber++;
                    continue;
                }

                if (!ValidateFields(rawRecord, rowNumber, methodName))
                {
                    hasInvalidData = true;
                    rowNumber++;
                    continue;
                }

                DateUtils.ParseTransactionDateCsv(rawRecord[3], out DateTime txnDate);

                var record = new UploadDataModel
                {
                    TransactionId = rawRecord[0],
                    Amount = decimal.Parse(rawRecord[1]),
                    CurrencyCode = rawRecord[2],
                    TransactionDate = txnDate,
                    Status = rawRecord[4]
                };

                records.Add(record);
                rowNumber++;
            }

            if (hasInvalidData)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [{methodName}] | File has invalid or missing data");
                throw new InvalidFileException("Missing or invalid data");
            }

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [{methodName}] | End processing csv file");
            return records;
        }

        private async Task<List<UploadDataModel>> ProcessXmlDataAsync(Stream fileStream)
        {
            string methodName = "ProcessXmlDataAsync";
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [{methodName}] | Begin processing xml file");
            var records = new List<UploadDataModel>();
            var document = await XDocument.LoadAsync(fileStream, LoadOptions.None, CancellationToken.None);

            var root = document.Root;
            if (root.Name != "Transactions")
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [{methodName}] | XML file has incorrect format");
                throw new InvalidFileException("XML file has incorrect format");
            }

            int itemNumber = 1;
            var hasInvalidData = false;
            foreach (var dataItem in root.Elements("Transaction"))
            {
                var hasMissingElements = false;
                var id = dataItem.Attribute("id");
                if (id == null)
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Missing Transaction Id found at item {itemNumber}]");
                    hasMissingElements = true;
                }

                var transactionDateElement = dataItem.Element("TransactionDate");
                if (transactionDateElement == null)
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Missing Transaction Date found at item {itemNumber}]");
                    hasMissingElements = true;
                }

                var paymentDetailElement = dataItem.Element("PaymentDetails");
                var amountElement = paymentDetailElement?.Element("Amount");
                var currencyCodeElement = paymentDetailElement?.Element("CurrencyCode");
                if (paymentDetailElement == null || amountElement == null || currencyCodeElement == null)
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Missing Payment Details found at item {itemNumber}]");
                    hasMissingElements = true;
                }

                var statusElement = dataItem.Element("Status");
                if (statusElement == null)
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Missing Payment Details found at item {itemNumber}]");
                    hasMissingElements = true;
                }

                if (hasMissingElements)
                {
                    hasInvalidData = true;
                    itemNumber++;
                    continue;
                }

                string[] elementData = [id.Value, amountElement.Value, currencyCodeElement.Value, transactionDateElement.Value, statusElement.Value];

                if (!ValidateFields(elementData, itemNumber, methodName, false))
                {
                    hasInvalidData = true;
                    itemNumber++;
                    continue;
                }

                DateUtils.ParseTransactionDateXml(transactionDateElement.Value, out DateTime txnDate);

                var record = new UploadDataModel
                {
                    TransactionId = id.Value,
                    Amount = decimal.Parse(amountElement.Value),
                    CurrencyCode = currencyCodeElement.Value,
                    TransactionDate = txnDate,
                    Status = statusElement.Value
                };

                records.Add(record);
                itemNumber++;
            }

            if (hasInvalidData)
            {
                GlobalLoggingHandler.Logging.Error($"[{serviceName}] [{methodName}] | File has invalid or missing data");
                throw new InvalidFileException("Missing or invalid data");
            }

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [{methodName}] | End processing xml file");
            return records;
        }

        private bool ValidateFields(string[] data, int item, string methodName, bool isCsv = true)
        {
            var validTxnId = ValidateTransactionId(data[0], item, methodName);
            var validAmount = ValidateAmount(data[1], item, methodName);
            var validCurrency = ValidateCurrencyCode(data[2], item, methodName);
            var validTxnDate = ValidateTransactionDate(data[3], item, methodName, isCsv);
            var validStatus = ValidateStatus(data[4], item, methodName);

            return (validTxnDate && validAmount && validCurrency && validTxnDate && validStatus);
        }

        private bool ValidateTransactionId(string transactionId, int item, string methodName)
        {
            var result = true;

            if (string.IsNullOrWhiteSpace(transactionId) || transactionId.Length > 50)
            {
                GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid TransactionId found at item {item}");
                result = false;
            }

            return result;
        }

        private bool ValidateAmount(string amount, int item, string methodName)
        {
            var result = true;

            if (string.IsNullOrWhiteSpace(amount) || !decimal.TryParse(amount, out decimal decimalAmount))
            {
                GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid Amount found at item {item}");
                result = false;
            }

            return result;
        }

        private bool ValidateCurrencyCode(string currencyCode, int item, string methodName)
        {
            var result = true;

            var currency = currenciesRepository.Find(p => p.CurrencyCode == currencyCode);

            if (currency == null)
            {
                GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid Currency Code found at item {item}");
                result = false;
            }

            return result;
        }

        private bool ValidateTransactionDate(string transactionDate, int item, string methodName, bool isCsv = true)
        {
            var result = true;

            if (isCsv)
            {
                if (!DateUtils.ParseTransactionDateCsv(transactionDate, out DateTime txnDate))
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid Transaction Date found at item {item}");
                    result = false;
                }
            }
            else
            {
                if (!DateUtils.ParseTransactionDateXml(transactionDate, out DateTime txnDate))
                {
                    GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid Transaction Date found at item {item}");
                    result = false;
                }
            }

            return result;
        }

        private bool ValidateStatus(string status, int item, string methodName)
        {
            var result = true;

            if (!validStatuses.Contains(status.ToLowerInvariant()))
            {
                GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid Status found at item {item}");
                result = false;
            }

            return result;
        }

        private List<TransactionsTableModel> ConvertToTable(List<UploadDataModel> records, Guid uploadFileGuid)
        {
            var result = new List<TransactionsTableModel>();

            foreach (var record in records)
            {

                var currencyCode = currenciesRepository.Find(p => p.CurrencyCode == record.CurrencyCode).Id;
                var statusCode = statusCodeRepository.Find(p => p.Status == record.Status).Id;

                var txn = new TransactionsTableModel
                {
                    TransactionId = record.TransactionId,
                    Amount = record.Amount,
                    CurrencyFK = currencyCode,
                    TransactionDate = record.TransactionDate,
                    StatusFK = statusCode,
                    FileUploadHistoryFK = uploadFileGuid,
                    IsActive = true
                };
                result.Add(txn);
            }

            return result;
        }
    }
}
