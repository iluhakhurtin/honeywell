namespace Honeywell.Common;

public class Constants
{
    public const long MAX_ALLOWED_FILE_SIZE = 200 * 1024 * 1024; // 200 MB
    public const long MIN_ALLOWED_FILE_SIZE = 1;

    public static readonly string[] AllowedFileExtensions = new string[] { ".mp4" };
}

