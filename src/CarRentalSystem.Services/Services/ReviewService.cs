using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReviewService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByCarIdAsync(int carId)
        {
            var reviews = await _unitOfWork.Reviews.GetReviewsByCarIdAsync(carId);
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByUserIdAsync(int userId)
        {
            var reviews = await _unitOfWork.Reviews.GetReviewsByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int reviewId)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);
            if (review == null)
                return null;

            var reviewDto = _mapper.Map<ReviewDto>(review);
            return reviewDto;
        }

        public async Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewDto createReviewDto)
        {
            // Get booking to verify user and car
            var booking = await _unitOfWork.Bookings.GetByIdAsync(createReviewDto.BookingId);
            if (booking == null)
                throw new Exception("Booking not found");

            if (booking.UserId != userId)
                throw new Exception("You can only review your own bookings");

            if (booking.Status != "Completed")
                throw new Exception("You can only review completed bookings");

            // Check if review already exists
            var existingReview = await _unitOfWork.Reviews.GetReviewByBookingIdAsync(createReviewDto.BookingId);
            if (existingReview != null)
                throw new Exception("You have already reviewed this booking");

            // Create review
            var review = _mapper.Map<Review>(createReviewDto);
            review.UserId = userId;
            review.CarId = booking.CarId;

            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);
            if (review == null)
                return false;

            _unitOfWork.Reviews.Delete(review);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<double> GetAverageRatingByCarIdAsync(int carId)
        {
            return await _unitOfWork.Reviews.GetAverageRatingByCarIdAsync(carId);
        }
    }
}
