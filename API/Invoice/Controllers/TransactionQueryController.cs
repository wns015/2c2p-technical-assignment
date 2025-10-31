using Invoice.Models;
using Invoice.Services.Interfaces;
using Library.Controllers;
using Library.Exceptions;
using Library.Exceptions.Responses;
using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Invoice.Controllers
{
    [Route("api/transaction-query")]
    [ApiController]
    public class TransactionQueryController : BaseController
    {
        private readonly ITransactionQueryService transactionQueryService;

        public TransactionQueryController(ITransactionQueryService transactionQueryService)
        {
            this.transactionQueryService = transactionQueryService;
        }

        [HttpGet, Route("load-configs")]
        public Response<object> LoadConfigs()
        {
            try
            {
                return Response(transactionQueryService.GetConfigs() as object).Success();
            }
            catch (Exception ex)
            {
                return Response(ex.Message as object).Is(ExceptionCodes.SystemErrorCode, ExceptionResponse.SystemError);
            }
        }

        [HttpPost, Route("query")]
        public Response<object> Query(TransactionQueryRequestModel model)
        {
            try
            {
                return Response(transactionQueryService.QueryTransactions(model) as object).Success();
            }
            catch (InvalidParameterException ex)
            {
                return Response(ex.Message as object).Is(ExceptionCodes.InvalidParameterCode, ExceptionResponse.InvalidParameterException);
            }
            catch (Exception ex)
            {
                return Response(ex.Message as object).Is(ExceptionCodes.SystemErrorCode, ExceptionResponse.SystemError);
            }
        }
    }
}
