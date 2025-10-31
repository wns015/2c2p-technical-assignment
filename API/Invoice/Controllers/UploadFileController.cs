using Invoice.Services.Interfaces;
using Library.Controllers;
using Library.Exceptions;
using Library.Exceptions.Responses;
using Library.Logs;
using Library.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Invoice.Controllers
{
    [Route("api/upload-invoice")]
    [ApiController]
    public class UploadFileController : BaseController
    {
        private readonly IUploadFileService uploadService;

        public UploadFileController(IUploadFileService uploadService)
        {
            this.uploadService = uploadService;
        }

        [HttpPost, Route("upload")]
        public async Task<Response<string>> UploadFile(IFormFile file)
        {
            try
            {
                return Response(await uploadService.UploadFile(file)).Success();
            }
            catch (InvalidFileException ex) 
            {
                return Response(ex.Message).Is(ex.GetErrorCode(), ex.GetErrorResponse());
            }
            catch (Exception ex)
            {
                GlobalLoggingHandler.Logging.Error($"[UploadFileController] [UploadFile] | {ex}");
                return Response(ex.Message).Is(ExceptionCodes.SystemErrorCode, ExceptionResponse.SystemError);
            }
        }

        [HttpGet, Route("reset")]
        public async Task<Response<string>> Reset()
        {
            try
            {
                return Response(await uploadService.ResetData()).Success();
            }
            catch (Exception ex)
            {
                return Response(ex.Message).Is(ExceptionCodes.SystemErrorCode, ExceptionResponse.SystemError);
            }
        }
    }
}
