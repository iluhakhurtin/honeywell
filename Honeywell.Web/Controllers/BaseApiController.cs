using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace Honeywell.Web.Controllers
{
    /// <summary>
    /// Base class for all API controllers.
    /// </summary>
    [ApiController]
    public abstract class BaseApiController : BaseController
    {
        public BaseApiController(ILogger<BaseApiController> logger) : base(logger)
        {
        }

        protected HttpResponseMessage CreateErrorResponseMessage(string? message = null)
        {
            var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            if (!String.IsNullOrEmpty(message))
                httpResponseMessage.ReasonPhrase = this.FormatMessage(message);
            return httpResponseMessage;
        }

        protected HttpResponseMessage CreateOkResponseMessage(string? message = null)
        {
            var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
            if (!String.IsNullOrEmpty(message))
                httpResponseMessage.ReasonPhrase = this.FormatMessage(message);
            return httpResponseMessage;
        }

        private string FormatMessage(string message)
        {
            if (String.IsNullOrEmpty(message))
                return message;
            string withoutNewLineChars = Regex.Replace(message, @"\t|\n|\r", "");
            return withoutNewLineChars;
        }
    }
}

