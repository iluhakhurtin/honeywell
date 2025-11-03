using System.Net;
using Honeywell.Common;
using Honeywell.Services;
using Microsoft.AspNetCore.Http.Features;

namespace Honeywell.Web.Middlewares
{
    /// <summary>
    /// Middleware to validate SanaHealth version on any request.
    /// </summary>
    public class VideoFileUploadMiddleware
    {
        private readonly IVideoFilesService videoFilesService;

        private RequestDelegate next;

        public VideoFileUploadMiddleware(RequestDelegate next, IServices services)
        {
            this.next = next;
            this.videoFilesService = services.VideoFilesService;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            bool callNext = true;
            if (httpContext.Request.Path.HasValue && httpContext.Request.Path.Value.Contains("api/videofiles/add"))
            {
                callNext = this.videoFilesService.ValidateSize(httpContext.Request.ContentLength ?? 0);
                if (callNext)
                {
                    var maxSizeFeature = httpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
                    if (maxSizeFeature?.IsReadOnly == false)
                    {
                        maxSizeFeature.MaxRequestBodySize = Constants.MAX_ALLOWED_FILE_SIZE;
                    }
                }
            }

            if (callNext)
            {
                await this.next.Invoke(httpContext);
            }
            else
            {
                httpContext.Response.Clear();
                httpContext.Response.StatusCode = (int)HttpStatusCode.PreconditionFailed;
                httpContext.Response.ContentType = "text/plain";
                await httpContext.Response.WriteAsync($"Selected file(s) size either 0 or exceed allowed limit of {Constants.MAX_ALLOWED_FILE_SIZE} bytes.");
            }
        }
    }

    public static class VideoFileUploadMiddlewareExtensions
    {
        public static IApplicationBuilder UseVideoFileUploadMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<VideoFileUploadMiddleware>();

            return app;
        }
    }
}

