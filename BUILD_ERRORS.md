# Build Errors Summary - Car Rental System

## Main Issues Found:

### 1. DTOs Structure Mismatch:
- **CarDto** uses `Brand` + `Model` separately (không có `Name`, `ImageUrl`, `IsAvailable`, `TotalBookings`, `TotalReviews`)
- **BookingDto** uses `CarInfo` (không có `CarName`, `PickupLocation`, `ReturnLocation`, `TotalAmount`, `HasReview`)
- **LoginResponseDto** trả về nested `User` object (không có direct properties)

### 2. Service Method Names không match:
- `GetAllCarsAsync()` trả về `IEnumerable<CarListDto>` (không phải `List<CarDto>`)
- `SearchCarsAsync` không có overload nhận 4 parameters
- `IDashboardService` không có các methods: `GetAdminDashboardStatsAsync`, `GetTopRatedCarsAsync`, `GetRecentBookingsAsync`

### 3. Missing Properties in DTOs:
- **BookingDto** cần thêm: `CarName`, `PickupLocation`, `ReturnLocation`, `TotalAmount`, `HasReview`
- **CarDto/CarListDto** cần thêm: computed property `Name` (Brand + Model), `ImageUrl`, `IsAvailable`, properties cho stats
- **CreateBookingDto** cần thêm: `PickupLocation`, `ReturnLocation`

### 4. Dashboard Service Methods:
- Cần implement: `GetAdminDashboardStatsAsync()`, `GetTopRatedCarsAsync(int count)`, `GetRecentBookingsAsync(int count)`
- Hoặc sửa code để dùng method `GetDashboardStatsAsync()` hiện có

### 5. Other issues:
- `Context` không tồn tại trong Razor views (cần dùng `Model` hoặc inject `IHttpContextAccessor`)
- Type conversion issues: `IEnumerable` -> `List` cần `.ToList()`
- `RegisterDto` class name (có thể là `CreateUserDto`)

## Solution Strategy:

Có 2 cách:

### Option 1: Sửa PageModels + Views để match với DTOs hiện tại (RECOMMENDED)
- Update tất cả views sử dụng đúng property names từ DTOs
- Cast `IEnumerable` to `List` where needed
- Fix service method calls

### Option 2: Mở rộng DTOs để có thêm properties
- Thêm computed properties vào DTOs
- Extend DashboardService với các methods cần thiết

Tôi sẽ chọn Option 1 để giữ nguyên kiến trúc backend đã hoàn thiện.
