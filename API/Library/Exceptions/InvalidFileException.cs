using Library.Exceptions.Responses;
using System.Net;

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

        public string GetErrorResponse()
        {
            return ExceptionResponse.InvalidFileException;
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
