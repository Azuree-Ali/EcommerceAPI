using Ecommerce529.API.Repositories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce529.API.Areas.Admin.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $" {CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE}  , {CD.EMPLOYEE_ROLE}")]
    public class BrandsController : ControllerBase
    {
        //private readonly ApplicationDbContext _context;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IFileHandler _fileHandler;

        public BrandsController(IRepository<Brand> brandRepository, IFileHandler fileHandler)
        {
            _brandRepository = brandRepository;
            _fileHandler = fileHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? brandName, int page = 1)
        {
            //var brands = _context.Brands.AsQueryable(); 
            var brands = await _brandRepository.GetAllAsync();
            //filter 
            if (brandName != null)
            {
                brands = brands.Where(c => c.Name.Contains(brandName));
            }

            // pagination 
            int totalPages = (int)Math.Ceiling(brands.Count() / 5.0);
            brands = brands.Skip((page - 1) * 5).Take(5);
            return Ok(new ApiResponse<BrandResponse>()
            {
                IsSuccess = true,
                Message = "categories returnd Seccessfully",
                Data = new BrandResponse()
                {
                    Brands = brands.AsEnumerable(),
                    TotalPages = totalPages,
                    CurrentPage = page
                }
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var brand = await _brandRepository.GetOneAsync(c => c.Id == id);
            if (brand is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid Category Id"
                });
            }
            return Ok(new ApiResponse<Brand>()
            {
                IsSuccess = true,
                Message = "brand returnd Seccessfully",
                Data = brand
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateUpdateBrandRequest createUpdateBrandRequest)
        {
            var brand = new Brand()
            {
                Name = createUpdateBrandRequest.Name,
                Description = createUpdateBrandRequest.Description,
                Status = createUpdateBrandRequest.Status,
            };
            if (createUpdateBrandRequest.ImageFile != null && createUpdateBrandRequest.ImageFile.Length > 0)
            {
                var fileName = _fileHandler.SaveFile(createUpdateBrandRequest.ImageFile , "images\\brand_images");
                brand.Logo = fileName;
            }
            //_context.Brands.Add(brand);
            await _brandRepository.CreateAsync(brand);
            //_context.SaveChanges(); 
            await _brandRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "brand created Seccessfully",
            });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit( int id, [FromForm] CreateUpdateBrandRequest createUpdateBrandRequest)
        {
            //var brandInDb = _context.Brands.AsNoTracking().FirstOrDefault(b => b.Id == brand.Id);
            var brand = await _brandRepository.GetOneAsync(b => b.Id == id, IsTracking: false);
            brand = createUpdateBrandRequest.Adapt(brand); 

            if (createUpdateBrandRequest.ImageFile != null && createUpdateBrandRequest.ImageFile.Length > 0)
            {
                _fileHandler.RemoveFile("images\\brand_images", brand.Logo);
                var fileName = _fileHandler.SaveFile(createUpdateBrandRequest.ImageFile , "images\\brand_images");
                brand.Logo = fileName;
            }
            //_context.Brands.Update(brand);
            _brandRepository.Update(brand);
            //_context.SaveChanges();
            await _brandRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "brand updated Seccessfully",
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var brand = _context.Brands.FirstOrDefault(c => c.Id == id);
            var brand = await _brandRepository.GetOneAsync(c => c.Id == id);
            if (brand is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid brand Id"
                });
            }
            _fileHandler.RemoveFile("images\\brand_images", brand.Logo );
            //_context.Brands.Remove(brand);
            _brandRepository.Delete(brand);
            //_context.SaveChanges();
            await _brandRepository.CommitAsync();
            return NoContent();

        }
    }
}
