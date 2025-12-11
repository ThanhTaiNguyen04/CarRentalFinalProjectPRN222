using CarRentalSystem.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading.Tasks;

namespace CarRentalSystem.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly CarRentalDbContext _context;
        private IDbContextTransaction? _transaction;

        private IUserRepository? _users;
        private IOwnerRepository? _owners;
        private ICarRepository? _cars;
        private ICarCategoryRepository? _carCategories;
        private ICarImageRepository? _carImages;
        private IBookingRepository? _bookings;
        private IPaymentRepository? _payments;
        private IReviewRepository? _reviews;
        private INotificationRepository? _notifications;
        private IMaintenanceRecordRepository? _maintenanceRecords;
        private IDiscountCodeRepository? _discountCodes;

        public UnitOfWork(CarRentalDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IOwnerRepository Owners => _owners ??= new OwnerRepository(_context);
        public ICarRepository Cars => _cars ??= new CarRepository(_context);
        public ICarCategoryRepository CarCategories => _carCategories ??= new CarCategoryRepository(_context);
        public ICarImageRepository CarImages => _carImages ??= new CarImageRepository(_context);
        public IBookingRepository Bookings => _bookings ??= new BookingRepository(_context);
        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
        public INotificationRepository Notifications => _notifications ??= new NotificationRepository(_context);
        public IMaintenanceRecordRepository MaintenanceRecords => _maintenanceRecords ??= new MaintenanceRecordRepository(_context);
        public IDiscountCodeRepository DiscountCodes => _discountCodes ??= new DiscountCodeRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            try
            {
                await SaveChangesAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
