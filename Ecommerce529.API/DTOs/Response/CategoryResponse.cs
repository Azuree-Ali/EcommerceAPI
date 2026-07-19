namespace Ecommerce529.API.DTOs.Response
{
    public class CategoryResponse
    {
        public IEnumerable<Category> Categories { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
