using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Http;
using Library.Models;

namespace Library.Controllers
{
    public abstract class BaseController : ApiController
    {
        protected Response<T> Response<T>(T data)
        {
            return new Response<T>(data);
        }

        protected Response Response()
        {
            return new Response();
        }
    }
}
