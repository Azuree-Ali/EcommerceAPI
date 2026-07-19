namespace Ecommerce529.API.DTOs.Request
{
    public class CreateUpdateCategoryRequest
    {
        [MinMaxLengthAttribute(3, 20)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
    }
}
