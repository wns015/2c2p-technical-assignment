using Invoice.Models;
using Invoice.Services.Interfaces;
using Library.Contexts.Models;
using Library.Exceptions;
using Library.Logs;
using Library.Repositories;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using Invoice.Utils;
using System.ComponentModel;
using System.Xml.Linq;
using System.Reflection;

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

            var uploadedFile = fileHistoryRepository.Find(p => p.FileName == file.FileName);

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
                throw new SystemException(ex.Message);
            }

            var uploadFileGuid = new Guid();

            var fileUploadRecord = new FileUploadHistoryTableModel
            {
                Id = uploadFileGuid,
                FileName = file.FileName,
                IsActive = true,
                CreateDate = DateTime.Now
            };

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [UploadFile] | Insert File Upload History");
            fileHistoryRepository.Add(fileUploadRecord);
            fileHistoryRepository.SaveChanges();

            var tableData = ConvertToTable(data, uploadFileGuid);

            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [UploadFile] | Insert Transaction records");
            transactionsRepository.AddRange(tableData);
            transactionsRepository.SaveChanges();

            return "success";
        }
        private async Task<List<UploadDataModel>> ProcessCsvDataAsync(Stream filestream)
        {
            string methodName = "ProcessCsvDataAsync";
            GlobalLoggingHandler.Logging.Info($"[{serviceName}] [{methodName}] | Begin processing csv file");

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                IgnoreBlankLines = true,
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
                    continue;
                }

                if (!ValidateTransactionId(rawRecord[0], rowNumber, methodName) || !ValidateAmount(rawRecord[1], rowNumber, methodName) || !ValidateCurrencyCode(rawRecord[2], rowNumber, methodName)
                        || !ValidateTransactionDate(rawRecord[3], rowNumber, methodName) || !ValidateStatus(rawRecord[4], rowNumber, methodName))
                {
                    hasInvalidData = true;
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
            foreach (var dataItem in root.Elements("Transactions"))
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
                    continue;
                }

                if (!ValidateTransactionId(id.Value, itemNumber, methodName) || !ValidateAmount(amountElement.Value, itemNumber, methodName) 
                    || !ValidateCurrencyCode(currencyCodeElement.Value, itemNumber, methodName) || !ValidateTransactionDate(transactionDateElement.Value, itemNumber, methodName)
                    || !ValidateStatus(statusElement.Value, itemNumber, methodName))
                {
                    hasInvalidData = true;
                    continue;
                }

                DateUtils.ParseTransactionDateCsv(transactionDateElement.Value, out DateTime txnDate);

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

        private bool ValidateTransactionId(string transactionId, int item, string methodName)
        {
            var result = true;

            if (transactionId.Length > 50 || transactionId.Length == 0)
            {
                GlobalLoggingHandler.Logging.Warn($"[{serviceName}] [{methodName}] | Invalid TransactionId found at item {item}");
                result = false;
            }

            return result;
        }

        private bool ValidateAmount(string amount, int item, string methodName)
        {
            var result = true;

            if (!decimal.TryParse(amount, out decimal decimalAmount))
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

            if (!validStatuses.Contains(status))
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
                    FileUploadHistoryFK = uploadFileGuid
                };
                result.Add(txn);
            }

            return result;
        }
    }
}
