using GamesCRUD.Options;
using Microsoft.Extensions.Options;

namespace GamesCRUD.Services.Upload
{
    public class UploadService
    {
        private readonly ConstOptions _options;

        public UploadService(IOptions<ConstOptions> options)
        {
            _options = options.Value;
        }

        public void ValidateFile(IFormFile file)
        {
            if (file == null)
                throw new Exception("can not be empty");

            var ext = Path.GetExtension(file.FileName).ToLower();

            var allowed = _options.AllowedExtension
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .ToList();

            if (!allowed.Contains(ext))
                throw new Exception($"Only {string.Join(", ", allowed)} are allowed!");

            if (file.Length > _options.MaxSizeInBytes)
                throw new Exception($"File size cannot exceed {_options.MaxSizeInMB} MB");
        }

        public string GetSavePath(string fileName)
        {
            if (!Directory.Exists(_options.ImagePath))
                Directory.CreateDirectory(_options.ImagePath);

            return Path.Combine(_options.ImagePath, fileName);
        }
    }
}
