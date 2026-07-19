using Ecommerce529.API.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce529.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IRepository<Product> _productRepository;

        public HomeController(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            //var products = await _context.Products.Include(p => p.Category).AsQueryable();
            var products =await _productRepository.GetAllAsync(includes: [p => p.Category]); 
            // filter 

            // pagination 
            products = products.Skip(0).Take(8);
            return Ok(new ApiResponse<IEnumerable<Product>>()
            {
                IsSuccess = true,
                Message = "products returnd Seccessfully",
                Data = products.AsEnumerable()
            }); 
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ProductDetails(int id)
        {
            //var products = _context.Products.Include(p => p.Category).AsQueryable();
            var product = await _productRepository.GetOneAsync(p => p.Id == id, includes:[p => p.Category]);
            

            if (product is null)
            {
                return NotFound();
            }

            var relatedProducts = (await _productRepository.GetAllAsync(p => p.CategoryId == product.CategoryId && p.Id != id))
                                        .Skip(0)
                                        .Take(4); 
            return Ok(new ApiResponse<ProductWithRelatedResponse>()
            {
                IsSuccess = true,
                Message = "products  returned Seccessfully",
                Data = new ProductWithRelatedResponse()
                {
                    Product = product,
                    RelatedProducts = relatedProducts.AsEnumerable()
                }
            });
        }
    }
}
