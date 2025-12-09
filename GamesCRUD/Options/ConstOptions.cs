namespace GamesCRUD.Options
{
    public class ConstOptions
    {
        public string ImagePath { get; set; } = string.Empty;
        public string AllowedExtension { get; set; } = string.Empty;
        public int MaxSizeInMB { get; set; }
        public long MaxSizeInBytes => MaxSizeInMB * 1024 * 1024;
    }
}
