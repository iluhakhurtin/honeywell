using Honeywell.Services;
using Honeywell.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Honeywell.Web.Controllers
{
    [Route("api/videofiles")]
    public class VideoFilesApiController : BaseApiController
    {
        private readonly IVideoFilesService videoFilesService;

        public VideoFilesApiController(ILogger<VideoFilesApiController> logger, IServices services)
            : base(logger)
        {
            this.videoFilesService = services.VideoFilesService;
        }

        [HttpPost("add")]
        public async Task<HttpResponseMessage> Add(IFormFileCollection files)
        {
            try
            {
                await this.videoFilesService.AddFiles(files);
                return base.CreateOkResponseMessage();
            }
            catch (Exception ex)
            {
                if (base.Logger.IsEnabled(LogLevel.Error))
                    base.Logger.LogError(ex, ex.Message);
                return base.CreateErrorResponseMessage(ex.Message);
            }
        }

        [HttpGet("get")]
        public async Task<IEnumerable<VideoFileModel>> Get()
        {
            var result = new List<VideoFileModel>();
            try
            {
                var files = await this.videoFilesService.GetFiles();
                foreach (var file in files)
                {
                    var sizeInKB = file.Length / 1024;
                    result.Add(new VideoFileModel()
                    {
                        Name = file.Name,
                        Size = sizeInKB
                    });
                }
            }
            catch (Exception ex)
            {
                if (base.Logger.IsEnabled(LogLevel.Error))
                    base.Logger.LogError(ex, ex.Message);
            }
            return result;
        }
    }
}