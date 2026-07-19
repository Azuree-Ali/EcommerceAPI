namespace Ecommerce529.API.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponse>> GetReviewsByProductIdAsync(int productId);
        Task<Review> CreateAsync(string userId , CreateUpdateReviewRequest createUpdateReviewRequest);
        Task<Review> UpdateAsync(int id, string userId, CreateUpdateReviewRequest createUpdateReviewRequest);
        Task<Review> DeleteAsync(int id, string userId);
    }
}
