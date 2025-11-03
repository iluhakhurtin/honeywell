namespace Honeywell.Services
{
    public interface IFilesService
    {
        Task SaveFile(string fileName, Stream fileStream);
        public Task<FileInfo[]> GetFiles(string? extension);
    }


    public class FilesService : IFilesService
    {
        private readonly String filesPath;

        public FilesService(string filesPath)
        {
            if (String.IsNullOrEmpty(filesPath))
                throw new ArgumentNullException("Files path cannot be empty");
            if (!Directory.Exists(filesPath))
                throw new DirectoryNotFoundException("Files path does not exist");
            this.filesPath = filesPath;
        }

        public async Task SaveFile(string fileName, Stream fileStream)
        {
            if (fileStream.CanSeek)
            {
                fileStream.Seek(0, SeekOrigin.Begin);
            }

            var filePath = Path.Combine(this.filesPath, fileName);
            using (var newFileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(newFileStream);
            }
        }

        public Task<FileInfo[]> GetFiles(string? extension)
        {
            return Task.Run(() =>
            {
                var directory = new DirectoryInfo(this.filesPath);
                if (String.IsNullOrEmpty(extension))
                {
                    return directory.GetFiles();
                }
                else
                {
                    return directory.GetFiles($"*{extension}", SearchOption.TopDirectoryOnly);
                }
            });
        }
    }
}