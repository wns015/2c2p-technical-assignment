using System.Net;
using Library.Exceptions.Responses;

namespace Library.Exceptions
{
    public class InvalidParameterException : BaseException
    {
        public InvalidParameterException() : base(ExceptionResponse.InvalidParameterException) { }

        public InvalidParameterException(string message) : base(message) { }

        public string GetErrorCode()
        {
            return ExceptionCodes.InvalidParameterCode;
        }

        public string GetErrorResponse()
        {
            return ExceptionResponse.InvalidParameterException;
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
