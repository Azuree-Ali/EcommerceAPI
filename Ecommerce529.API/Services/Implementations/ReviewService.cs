using Ecommerce529.API.Repositories;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Ecommerce529.API.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;
        private readonly IFileHandler _fileHandler;

        public ReviewService(IRepository<Review> reviewRepository, IFileHandler fileHandler)
        {
            _reviewRepository = reviewRepository;
            _fileHandler = fileHandler;
        }

        public async Task<IEnumerable<ReviewResponse>> GetReviewsByProductIdAsync(int productId)
        {
            var reviews = await _reviewRepository.GetAllAsync(r=>r.ProductId == productId);
            var result = reviews.Adapt<IEnumerable<ReviewResponse>>(); 
            return result;
        }
        public async Task<Review> CreateAsync(string userId, CreateUpdateReviewRequest createUpdateReviewRequest)
        {
            var review = createUpdateReviewRequest.Adapt<Review>();
            review.ApplicationUserId = userId;
            if (createUpdateReviewRequest.ImgFile != null)
            {
                var fileName = _fileHandler.SaveFile(createUpdateReviewRequest.ImgFile , "images\\reviews_images");
                review.Img = fileName;
            }
            var result = await _reviewRepository.CreateAsync(review);
            await _reviewRepository.CommitAsync();
            return result.Entity;
        }
        public async Task<Review> UpdateAsync(int id , string userId, CreateUpdateReviewRequest createUpdateReviewRequest)
        {
            var review = await _reviewRepository.GetOneAsync(r=>r.Id == id && r.ApplicationUserId == userId);
            if (review is null ) throw new Exception("you dont have a permission to delete this Review ");
            review = createUpdateReviewRequest.Adapt(review);
            if (createUpdateReviewRequest.ImgFile != null)
            {
                if (!string.IsNullOrEmpty(review.Img))
                {
                    _fileHandler.RemoveFile("images\\reviews_images", review.Img); 
                }
                var fileName = _fileHandler.SaveFile(createUpdateReviewRequest.ImgFile, "images\\reviews_images");
                review.Img = fileName;
            }
            _reviewRepository.Update(review);
            await _reviewRepository.CommitAsync();
            return review;
        }
        public async Task<Review> DeleteAsync(int id, string userId)
        {
            var review = await _reviewRepository.GetOneAsync(r => r.Id == id && r.ApplicationUserId == userId);
            if (review is null) throw new Exception("you dont have a permission to delete this Review "); 
                if (!string.IsNullOrEmpty(review.Img))
            {
                _fileHandler.RemoveFile("images\\reviews_images", review.Img);
            }
            _reviewRepository.Delete(review);
            await _reviewRepository.CommitAsync();
            return review;
        }
    }
}
