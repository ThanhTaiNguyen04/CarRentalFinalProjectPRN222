using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Services.DTOs;
using System.Text.Json;

namespace CarRentalSystem.Services
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<UpdateUserDto, User>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // Car mappings
            CreateMap<Car, CarDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.CarImages, opt => opt.MapFrom(src => src.CarImages))
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => DeserializeFeatures(src.Features)))
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore())
                .ForMember(dest => dest.ReviewCount, opt => opt.Ignore());

            CreateMap<Car, CarListDto>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.PrimaryImageUrl, opt => opt.MapFrom(src => 
                    src.CarImages.FirstOrDefault(img => img.IsPrimary) != null 
                    ? src.CarImages.FirstOrDefault(img => img.IsPrimary)!.ImageUrl 
                    : null))
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore());

            CreateMap<CreateCarDto, Car>()
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => SerializeFeatures(src.Features)))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateCarDto, Car>()
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => SerializeFeatures(src.Features)))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // CarImage mappings
            CreateMap<CarImage, CarImageDto>();
            CreateMap<CreateCarImageDto, CarImage>()
                .ForMember(dest => dest.UploadedAt, opt => opt.MapFrom(src => DateTime.Now));

            // CarCategory mappings
            CreateMap<CarCategory, CarCategoryDto>()
                .ForMember(dest => dest.CarCount, opt => opt.MapFrom(src => src.Cars.Count));
            CreateMap<CreateCarCategoryDto, CarCategory>();

            // Booking mappings
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.CarInfo, opt => opt.MapFrom(src => $"{src.Car.Brand} {src.Car.Model} ({src.Car.Year})"))
                .ForMember(dest => dest.RentalDays, opt => opt.MapFrom(src => (src.ReturnDate - src.PickupDate).Days))
                .ForMember(dest => dest.DiscountCode, opt => opt.MapFrom(src => src.DiscountCode != null ? src.DiscountCode.Code : null))
                .ForMember(dest => dest.DiscountAmount, opt => opt.Ignore())
                .ForMember(dest => dest.DailyRate, opt => opt.MapFrom(src => src.Car.DailyRate));

            CreateMap<CreateBookingDto, Booking>()
                .ForMember(dest => dest.BookingCode, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Pending"))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // Payment mappings
            CreateMap<Payment, PaymentDto>();
            CreateMap<CreatePaymentDto, Payment>()
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => "Pending"))
                .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => DateTime.Now));

            // Review mappings
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.CarInfo, opt => opt.MapFrom(src => $"{src.Car.Brand} {src.Car.Model}"));

            CreateMap<CreateReviewDto, Review>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // Notification mappings
            CreateMap<Notification, NotificationDto>();
            CreateMap<CreateNotificationDto, Notification>()
                .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // DiscountCode mappings
            CreateMap<DiscountCode, DiscountCodeDto>();
            CreateMap<CreateDiscountCodeDto, DiscountCode>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.UsedCount, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            // MaintenanceRecord mappings
            CreateMap<MaintenanceRecord, MaintenanceRecordDto>()
                .ForMember(dest => dest.CarInfo, opt => opt.MapFrom(src => $"{src.Car.Brand} {src.Car.Model} - {src.Car.LicensePlate}"));

            CreateMap<CreateMaintenanceRecordDto, MaintenanceRecord>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        }

        private static List<string> DeserializeFeatures(string? featuresJson)
        {
            if (string.IsNullOrEmpty(featuresJson))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(featuresJson) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        private static string SerializeFeatures(List<string> features)
        {
            return JsonSerializer.Serialize(features);
        }
    }
}
