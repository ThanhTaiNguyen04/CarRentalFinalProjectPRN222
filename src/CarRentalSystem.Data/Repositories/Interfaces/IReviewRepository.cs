using CarRentalSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByCarIdAsync(int carId);
        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId);
        Task<Review?> GetReviewByBookingIdAsync(int bookingId);
        Task<double> GetAverageRatingByCarIdAsync(int carId);
        Task<IEnumerable<Review>> GetTopRatedReviewsAsync(int count = 10);
    }
}
