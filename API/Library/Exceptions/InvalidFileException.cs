using Library.Exceptions.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Library.Exceptions
{
    public class InvalidFileException : BaseException
    {
        public InvalidFileException() : base(ExceptionResponse.InvalidFileException) { }

        public InvalidFileException(string message) : base(message) { }

        public string GetErrorCode()
        {
            return ExceptionCodes.InvalidFileCode;
        }

        public HttpStatusCode GetHttpStatusCode()
        {
            return HttpStatusCode.BadRequest;
        }

        public object GetObject()
        {
            return null;
        }
    }
}
