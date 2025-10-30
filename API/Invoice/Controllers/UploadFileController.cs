using Invoice.Models;
using Invoice.Services.Interfaces;
using Library.Controllers;
using Library.Models;
using Microsoft.AspNetCore.Mvc;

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
            return Response(await uploadService.UploadFile(file)).Success();
        }
    }
}
