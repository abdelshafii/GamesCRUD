using GamesCRUD.Data;
using GamesCRUD.Options;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace GamesCRUD.Attriputes
{
    public class AllowedExtensionsAttribute : ValidationAttribute
    {


        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var options = ServiceProviderHelper.Instance!
            .GetRequiredService<IOptions<ConstOptions>>()
            .Value;

            var file = value as IFormFile;
            if (file != null) 
            { 
                var extension = Path.GetExtension(file.FileName).ToLower();

                if (!options.AllowedExtension.Contains(extension))
                {
                    return new ValidationResult($"Only {options.AllowedExtension} are allowed !");
                }
            }
            return ValidationResult.Success;
        }
    }
}
