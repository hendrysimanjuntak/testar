using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.ViewModels.CustomValidationAttibute
{
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_extensions.Contains(extension))
                {
                    return new ValidationResult($"File type is not allowed. Only: {string.Join(", ", _extensions)}");
                }
            }

            return ValidationResult.Success;
        }
    }

}
