using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce529.API.DTOs.Request
{
    public class CreateUpdateReviewRequest
    {
        public int ProductId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rate { get; set; }
        public IFormFile? ImgFile { get; set; }
    }
}
