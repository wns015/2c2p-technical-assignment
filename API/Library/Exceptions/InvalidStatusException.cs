using Library.Exceptions.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Library.Exceptions
{
    public class InvalidStatusException : BaseException
    {
        public InvalidStatusException() : base(ExceptionResponse.InvalidStatusException) { }

        public InvalidStatusException(string message) : base(message) { }

        public string GetErrorCode()
        {
            return ExceptionCodes.InvalidStatusCode;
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
