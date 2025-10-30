using Library.Exceptions.Responses;
using System.Net;

namespace Library.Exceptions
{
    public class InvalidCurrencyException : BaseException
    {
        public InvalidCurrencyException() : base(ExceptionResponse.InvalidCurrencyException) { }

        public InvalidCurrencyException(string message) : base(message) { }

        public string GetErrorCode()
        {
            return ExceptionCodes.InvalidCurrencyCode;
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
