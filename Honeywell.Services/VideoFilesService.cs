using Honeywell.Common;
using Microsoft.AspNetCore.Http;

namespace Honeywell.Services
{
	public interface IVideoFilesService
	{
		Task AddFiles(IFormFileCollection formFileCollection);
		Task<IEnumerable<FileInfo>> GetFiles();
        bool ValidateSize(long fileSizeInBytes);
		bool ValidateType(IFormFile formFile);
    }

	public class VideoFilesService : IVideoFilesService
	{
		private readonly IFilesService filesService;		

		public VideoFilesService(IFilesService filesService)
		{
			this.filesService = filesService;
		}

        public async Task AddFiles(IFormFileCollection formFileCollection)
        {
            if (formFileCollection.Count == 0)
                throw new ArgumentOutOfRangeException("Files collection cannot be empty.");

            foreach (var formFile in formFileCollection)
			{
                if (!this.ValidateSize(formFile.Length))
                {
					throw new ArgumentOutOfRangeException($"File {formFile.FileName} size ({formFile.Length} Bytes) is out of range (maximum is {Constants.MAX_ALLOWED_FILE_SIZE} Bytes).");
                }

                if (!this.ValidateType(formFile))
                {
                    throw new ArgumentOutOfRangeException($"File {formFile.FileName} type is not allowed.");
                }

				using (var fileStream = formFile.OpenReadStream())
				{
                    await this.filesService.SaveFile(formFile.FileName, fileStream);
                }
			}
        }

		public bool ValidateSize(long fileSizeInBytes)
		{
			return fileSizeInBytes >= Constants.MIN_ALLOWED_FILE_SIZE && fileSizeInBytes <= Constants.MAX_ALLOWED_FILE_SIZE;
		}

		public bool ValidateType(IFormFile formFile)
		{
			var extension = Path.GetExtension(formFile.FileName);
			return Constants.AllowedFileExtensions.Contains(extension.ToLower());
		}

		public async Task<IEnumerable<FileInfo>> GetFiles()
		{
			var allFiles = new List<FileInfo>();
			foreach (var extension in Constants.AllowedFileExtensions)
			{
				var files = await this.filesService.GetFiles(extension);
				allFiles.AddRange(files);
			}
			return allFiles;
		}
    }
}

