using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace Ecommerce529.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetList(int productId)
        {
            var result = await _reviewService.GetReviewsByProductIdAsync(productId);
            return Ok(new ApiResponse<IEnumerable<ReviewResponse>>()
            {
                IsSuccess = true,
                Message = "reviews returnd Seccessfully",
                Data = result
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] CreateUpdateReviewRequest createUpdateReviewRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound(); 
            var result = await _reviewService.CreateAsync(user.Id , createUpdateReviewRequest);
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "review created Seccessfully"
            });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id , [FromForm] CreateUpdateReviewRequest createUpdateReviewRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();
            var result = await _reviewService.UpdateAsync( id, user.Id, createUpdateReviewRequest);
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "review created Seccessfully"
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();
            var result = await _reviewService.DeleteAsync(id , user.Id);
            return NoContent();
        }
    }
}
