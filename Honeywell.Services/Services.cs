namespace Honeywell.Services
{
	/// <summary>
	/// Container for services implementations.
	/// </summary>
    public interface IServices
	{
		IFilesService FilesService { get; }
		IVideoFilesService VideoFilesService { get; }
	}

	public class Services : IServices
	{
        public IFilesService FilesService { get; private set; }
		public IVideoFilesService VideoFilesService { get; private set; }

        public Services(string filesPath)
		{
			this.FilesService = new FilesService(filesPath);
			this.VideoFilesService = new VideoFilesService(this.FilesService);
		}
    }
}

