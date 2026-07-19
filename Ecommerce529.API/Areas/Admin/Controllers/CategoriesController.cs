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
    public class CategoriesController : ControllerBase
    {
        //private readonly ApplicationDbContext _context;
        private readonly IRepository<Category> _categoryRepository;

        public CategoriesController(IRepository<Category> categoryRepository)
        {
            //_context = new ApplicationDbContext();
            _categoryRepository = categoryRepository;  // = new OracleRepo<Category>();
        }
        [HttpGet]
        public async Task<IActionResult> GetList(string? categoryName, int page = 1)
        {
            //var categories = _context.Categories.AsQueryable(); 
            var categories = await _categoryRepository.GetAllAsync();
            //filter 
            if (categoryName != null)
            {
                categories = categories.Where(c => c.Name.Contains(categoryName));
            }

            // pagination 
            int totalPages = (int)Math.Ceiling(categories.Count() / 5.0);
            categories = categories.Skip((page - 1) * 5).Take(5);
            return Ok( new ApiResponse<CategoryResponse>()
            {
                IsSuccess = true,
                Message = "categories returnd Seccessfully" , 
                Data = new CategoryResponse()
                {
                    Categories = categories.AsEnumerable(),
                    TotalPages = totalPages,
                    CurrentPage = page
                }
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var category = await _categoryRepository.GetOneAsync(c=>c.Id == id); 
            if(category is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid Category Id"
                });
            }
            return Ok(new ApiResponse<Category>()
            {
                IsSuccess = true,
                Message = "categories returnd Seccessfully",
                Data = category
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateCategoryRequest createUpdateCategoryRequest)
        {
            var category = createUpdateCategoryRequest.Adapt<Category>(); 
            //category.Name = createUpdateCategoryRequest.Name; 
            //category.Description = createUpdateCategoryRequest.Description;
            //category.Status = createUpdateCategoryRequest.Status;
            //_context.Categories.Add(category);
            await _categoryRepository.CreateAsync(category);
            //_context.SaveChanges();
            await _categoryRepository.CommitAsync();
            //Response.Cookies.Append("Success_Notification" , "Category Careted Successfully");
            return CreatedAtAction(nameof(GetOne) , new { id = category .Id} , new ApiResponse<object>()
            {
                IsSuccess = true , 
                Message = "Category created Successfully"
            });
        }

        [Authorize(Roles = $" {CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE}")]

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit( int id , CreateUpdateCategoryRequest createUpdateCategoryRequest)
        {
            var category = await _categoryRepository.GetOneAsync(c=>c.Id == id);
            if (category is null) 
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid Category Id",
                });
            category = createUpdateCategoryRequest.Adapt(category); 
            //_context.Categories.Update(category);
            _categoryRepository.Update(category);
            //_context.SaveChanges();
            await _categoryRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "category updated Seccessfully",
            });
        }
        [Authorize(Roles = $" {CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id);

            if (category is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid Category Id"
                });
            }
            _categoryRepository.Delete(category);
            //_context.SaveChanges();
            await _categoryRepository.CommitAsync();
            return NoContent();

        }
    }
}
