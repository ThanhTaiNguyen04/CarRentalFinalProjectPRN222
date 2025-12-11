using CarRentalSystem.Services.DTOs;

namespace CarRentalSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<UserDto?> UpdateUserAsync(int userId, UserDto userDto);
        Task<bool> DeleteUserAsync(int userId);
        Task<IEnumerable<BookingDto>> GetUserBookingsAsync(int userId);
    }
}
