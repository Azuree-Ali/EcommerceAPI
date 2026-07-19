namespace Ecommerce529.API.Repositories
{
    public interface IProductSubImageRepository :IRepository<ProductSubImage>
    {
        public void DeleteRange(IEnumerable<ProductSubImage> productSubImages);
    }
}
