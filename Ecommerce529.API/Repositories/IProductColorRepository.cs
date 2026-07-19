namespace Ecommerce529.API.Repositories
{
    public interface IProductColorRepository :IRepository<ProductColor>
    {
        public void DeleteRange(IEnumerable<ProductColor> productColors);
    }
}
