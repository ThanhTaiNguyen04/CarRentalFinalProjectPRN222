using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IOwnerRepository Owners { get; }
        ICarRepository Cars { get; }
        ICarCategoryRepository CarCategories { get; }
        ICarImageRepository CarImages { get; }
        IBookingRepository Bookings { get; }
        IPaymentRepository Payments { get; }
        IReviewRepository Reviews { get; }
        INotificationRepository Notifications { get; }
        IMaintenanceRecordRepository MaintenanceRecords { get; }
        IDiscountCodeRepository DiscountCodes { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
