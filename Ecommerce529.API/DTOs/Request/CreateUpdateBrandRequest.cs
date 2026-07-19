using System.ComponentModel.DataAnnotations;

namespace Ecommerce529.API.DTOs.Request
{
    public class CreateUpdateBrandRequest
    {
        [MaxLength(30)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
