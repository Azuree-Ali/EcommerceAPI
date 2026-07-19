using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce529.API.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; }
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
        public string Comment { get; set; }
        public int Rate { get; set; }
        public string Img { get; set; }
    }
}
