namespace Ecommerce529.API.DTOs.Response
{
    public class BrandResponse
    {
        public IEnumerable<Brand> Brands { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
