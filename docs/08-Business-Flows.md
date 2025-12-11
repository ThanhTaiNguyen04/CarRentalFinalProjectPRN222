# 8️⃣ BUSINESS FLOWS & USE CASES

## 📋 Mục Lục
- [Overview](#overview)
- [Flow 1: Complete Booking Journey](#flow-1-complete-booking-journey)
- [Flow 2: Payment Processing](#flow-2-payment-processing)
- [Flow 3: Admin Dashboard & Analytics](#flow-3-admin-dashboard--analytics)
- [Flow 4: Real-time Notification System](#flow-4-real-time-notification-system)
- [Use Case Diagrams](#use-case-diagrams)
- [Sequence Diagrams](#sequence-diagrams)
- [State Diagrams](#state-diagrams)

---

## 🎯 OVERVIEW

### Business Requirements

Hệ thống Car Rental phải hỗ trợ **tối thiểu 3 business flows chính** (ngoài CRUD):

✅ **1. Complete Booking Journey** - Từ tìm kiếm xe → đặt xe → thanh toán → nhận xe → trả xe  
✅ **2. Payment Processing** - Xử lý thanh toán với discount codes, tax calculation, multiple payment methods  
✅ **3. Admin Dashboard & Analytics** - Real-time statistics, revenue tracking, performance monitoring  
✅ **4. Real-time Notification System** - SignalR notifications cho booking updates, payments, admin alerts  

### Flow Categories

**Customer Flows:**
- Car search & filtering
- Booking creation with date selection
- Payment with discount codes
- Booking management (view, cancel)
- Review & rating

**Admin Flows:**
- Dashboard with statistics
- Car inventory management
- Booking approval & management
- Payment verification
- Maintenance scheduling

**System Flows:**
- Real-time notifications via SignalR
- Automated email notifications
- Availability calculation
- Revenue calculation & reporting

---

## 🚗 FLOW 1: COMPLETE BOOKING JOURNEY

### Overview

**Mô tả:** Customer tìm kiếm xe phù hợp, chọn ngày thuê, tạo booking, thanh toán, và theo dõi booking status.

**Actors:** 
- Customer (User)
- System
- Admin (for approval)

**Preconditions:**
- User đã đăng ký và login
- Có xe available trong khoảng thời gian yêu cầu

**Postconditions:**
- Booking được tạo thành công
- Payment được xử lý
- Notification gửi cho customer và admin

---

### Step-by-Step Flow

#### **Step 1: Search & Filter Cars**

**User Actions:**
```
1. User vào trang "Browse Cars"
2. Nhập pickup date và return date
3. Chọn category (Economy, SUV, Luxury, Sports)
4. Có thể filter theo:
   - Price range
   - Seating capacity
   - Transmission type
   - Fuel type
5. Click "Search"
```

**System Actions:**
```csharp
// CarService.SearchCarsAsync()
public async Task<IEnumerable<CarListDTO>> SearchCarsAsync(CarSearchDTO searchDto)
{
    var query = _carRepo.GetQueryable();
    
    // Filter by category
    if (searchDto.CategoryId.HasValue)
    {
        query = query.Where(c => c.CategoryId == searchDto.CategoryId);
    }
    
    // Filter by price range
    if (searchDto.MinPrice.HasValue)
    {
        query = query.Where(c => c.DailyRate >= searchDto.MinPrice);
    }
    
    if (searchDto.MaxPrice.HasValue)
    {
        query = query.Where(c => c.DailyRate <= searchDto.MaxPrice);
    }
    
    // Check availability for date range
    if (searchDto.PickupDate.HasValue && searchDto.ReturnDate.HasValue)
    {
        var unavailableCarIds = await _bookingRepo
            .GetQueryable()
            .Where(b => b.Status != "Cancelled" &&
                       b.PickupDate < searchDto.ReturnDate &&
                       b.ReturnDate > searchDto.PickupDate)
            .Select(b => b.CarId)
            .ToListAsync();
        
        query = query.Where(c => !unavailableCarIds.Contains(c.CarId));
    }
    
    var cars = await query
        .Include(c => c.Category)
        .Where(c => c.Status == "Available")
        .ToListAsync();
    
    return _mapper.Map<IEnumerable<CarListDTO>>(cars);
}
```

**UI Display:**
```
┌─────────────────────────────────────────┐
│  🔍 Search Results (12 cars found)      │
├─────────────────────────────────────────┤
│  ┌─────────┬───────────────────────┐   │
│  │  [IMG]  │ Toyota Camry 2024     │   │
│  │         │ ⭐⭐⭐⭐⭐ (45 reviews)   │   │
│  │         │ 👥 5 seats  ⚙️ Auto   │   │
│  │         │ 💰 800,000 VND/day     │   │
│  │         │ [View Details]         │   │
│  └─────────┴───────────────────────┘   │
└─────────────────────────────────────────┘
```

---

#### **Step 2: View Car Details**

**User Actions:**
```
1. Click "View Details" trên car card
2. Xem thông tin chi tiết:
   - Specifications (brand, model, year, color)
   - Features (GPS, Bluetooth, Sunroof, etc.)
   - Images (multiple photos)
   - Reviews từ previous customers
   - Pricing breakdown
3. Click "Book Now"
```

**Page Structure:**
```html
<!-- Pages/Cars/Details.cshtml -->
<div class="container mt-4">
    <!-- Car Images Gallery -->
    <div class="row">
        <div class="col-md-8">
            <div id="carImageCarousel" class="carousel slide">
                <!-- Main image + thumbnails -->
            </div>
        </div>
        <div class="col-md-4">
            <!-- Booking Card -->
            <div class="card shadow">
                <div class="card-body">
                    <h3 class="price-tag">@Model.Car.DailyRate.ToString("N0") VND</h3>
                    <p class="text-muted">/day</p>
                    
                    <form asp-page-handler="CreateBooking" method="post">
                        <input type="hidden" asp-for="CarId" />
                        
                        <div class="mb-3">
                            <label>Pickup Date</label>
                            <input type="date" asp-for="PickupDate" class="form-control" />
                        </div>
                        
                        <div class="mb-3">
                            <label>Return Date</label>
                            <input type="date" asp-for="ReturnDate" class="form-control" />
                        </div>
                        
                        <div class="booking-summary p-3 bg-light rounded mb-3">
                            <div class="d-flex justify-content-between">
                                <span>Daily Rate:</span>
                                <span id="dailyRate">800,000 VND</span>
                            </div>
                            <div class="d-flex justify-content-between">
                                <span>Duration:</span>
                                <span id="duration">0 days</span>
                            </div>
                            <div class="d-flex justify-content-between">
                                <span>Subtotal:</span>
                                <span id="subtotal">0 VND</span>
                            </div>
                            <div class="d-flex justify-content-between">
                                <span>Tax (10%):</span>
                                <span id="tax">0 VND</span>
                            </div>
                            <hr>
                            <div class="d-flex justify-content-between">
                                <strong>Total:</strong>
                                <strong id="total" class="text-primary">0 VND</strong>
                            </div>
                        </div>
                        
                        <button type="submit" class="btn btn-primary w-100 btn-lg">
                            <i class="fas fa-calendar-check me-2"></i>Book Now
                        </button>
                    </form>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Car Details Tabs -->
    <div class="row mt-4">
        <div class="col-12">
            <ul class="nav nav-tabs">
                <li class="nav-item">
                    <a class="nav-link active" data-bs-toggle="tab" href="#specifications">
                        Specifications
                    </a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" data-bs-toggle="tab" href="#features">
                        Features
                    </a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" data-bs-toggle="tab" href="#reviews">
                        Reviews (@Model.ReviewCount)
                    </a>
                </li>
            </ul>
            
            <div class="tab-content p-4 bg-white border">
                <!-- Tab content here -->
            </div>
        </div>
    </div>
</div>

<script>
// Real-time cost calculation
document.querySelectorAll('input[type="date"]').forEach(input => {
    input.addEventListener('change', calculateBookingCost);
});

async function calculateBookingCost() {
    const pickupDate = document.getElementById('PickupDate').value;
    const returnDate = document.getElementById('ReturnDate').value;
    const carId = @Model.Car.CarId;
    
    if (pickupDate && returnDate) {
        const response = await fetch(`/api/bookings/calculate-cost`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ carId, pickupDate, returnDate })
        });
        
        const result = await response.json();
        
        document.getElementById('duration').textContent = result.numberOfDays + ' days';
        document.getElementById('subtotal').textContent = result.subtotal.toLocaleString('vi-VN') + ' VND';
        document.getElementById('tax').textContent = result.taxAmount.toLocaleString('vi-VN') + ' VND';
        document.getElementById('total').textContent = result.totalCost.toLocaleString('vi-VN') + ' VND';
    }
}
</script>
```

---

#### **Step 3: Create Booking**

**User Actions:**
```
1. Chọn pickup date và return date
2. Xem cost breakdown tự động update
3. Optionally nhập discount code
4. Click "Book Now"
5. System chuyển đến trang confirm booking
```

**Backend Processing:**

**File:** `Pages/Bookings/Create.cshtml.cs`

```csharp
public class CreateBookingModel : PageModel
{
    private readonly IBookingService _bookingService;
    private readonly ICarService _carService;
    private readonly IHubContext<NotificationHub> _hubContext;

    [BindProperty]
    public CreateBookingDTO BookingInput { get; set; }

    public CarDTO Car { get; set; }
    public BookingCalculationDTO CostEstimate { get; set; }

    public async Task<IActionResult> OnGetAsync(int carId, DateTime? pickupDate, DateTime? returnDate)
    {
        Car = await _carService.GetCarByIdAsync(carId);
        
        if (Car == null)
        {
            return NotFound();
        }

        // Pre-fill form
        BookingInput = new CreateBookingDTO
        {
            CarId = carId,
            PickupDate = pickupDate ?? DateTime.Now.AddDays(1),
            ReturnDate = returnDate ?? DateTime.Now.AddDays(2)
        };

        // Calculate initial cost
        CostEstimate = await _bookingService.CalculateBookingCostAsync(
            carId,
            BookingInput.PickupDate,
            BookingInput.ReturnDate,
            null
        );

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            return RedirectToPage("/Account/Login");
        }

        BookingInput.UserId = userId.Value;

        try
        {
            // Create booking
            var booking = await _bookingService.CreateBookingAsync(BookingInput);

            // Send real-time notification
            await _hubContext.Clients
                .Group($"User_{userId}")
                .SendAsync("ReceiveNotification", new
                {
                    Title = "Booking Created",
                    Message = $"Your booking {booking.BookingCode} has been created successfully.",
                    Type = "Success"
                });

            // Notify admins
            await _hubContext.Clients
                .Group("AdminGroup")
                .SendAsync("NewBookingCreated", new
                {
                    BookingId = booking.BookingId,
                    BookingCode = booking.BookingCode,
                    UserId = userId.Value,
                    CarId = booking.CarId,
                    TotalCost = booking.TotalCost
                });

            TempData["SuccessMessage"] = "Booking created successfully! Please proceed to payment.";
            return RedirectToPage("/Payments/Process", new { bookingId = booking.BookingId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }

    // AJAX endpoint for cost calculation
    public async Task<IActionResult> OnGetCalculateCostAsync(
        int carId, 
        DateTime pickupDate, 
        DateTime returnDate, 
        string? discountCode)
    {
        var calculation = await _bookingService.CalculateBookingCostAsync(
            carId,
            pickupDate,
            returnDate,
            discountCode
        );

        return new JsonResult(calculation);
    }
}
```

**Service Logic:**

```csharp
// BookingService.CalculateBookingCostAsync()
public async Task<BookingCalculationDTO> CalculateBookingCostAsync(
    int carId,
    DateTime pickupDate,
    DateTime returnDate,
    string? discountCode)
{
    var car = await _carRepo.GetByIdAsync(carId);
    if (car == null)
    {
        throw new InvalidOperationException("Car not found.");
    }

    // Calculate number of days
    var numberOfDays = (returnDate - pickupDate).Days;
    if (numberOfDays < 1)
    {
        throw new InvalidOperationException("Return date must be after pickup date.");
    }

    // Calculate subtotal
    var subtotal = car.DailyRate * numberOfDays;
    var discountAmount = 0m;
    var discountPercentage = 0m;

    // Apply discount code if provided
    if (!string.IsNullOrEmpty(discountCode))
    {
        var discount = await _discountRepo
            .GetQueryable()
            .FirstOrDefaultAsync(d => d.Code == discountCode &&
                                     d.IsActive &&
                                     d.ValidFrom <= DateTime.Now &&
                                     d.ValidTo >= DateTime.Now);

        if (discount != null)
        {
            if (discount.DiscountType == "Percentage")
            {
                discountPercentage = discount.DiscountValue;
                discountAmount = subtotal * (discount.DiscountValue / 100);
            }
            else if (discount.DiscountType == "FixedAmount")
            {
                discountAmount = discount.DiscountValue;
            }

            // Apply max discount limit
            if (discount.MaxDiscountAmount.HasValue && discountAmount > discount.MaxDiscountAmount)
            {
                discountAmount = discount.MaxDiscountAmount.Value;
            }
        }
    }

    var subtotalAfterDiscount = subtotal - discountAmount;
    var taxAmount = subtotalAfterDiscount * TAX_RATE; // 10%
    var totalCost = subtotalAfterDiscount + taxAmount;

    return new BookingCalculationDTO
    {
        DailyRate = car.DailyRate,
        NumberOfDays = numberOfDays,
        Subtotal = subtotal,
        DiscountCode = discountCode,
        DiscountAmount = discountAmount,
        DiscountPercentage = discountPercentage,
        TaxRate = TAX_RATE,
        TaxAmount = taxAmount,
        TotalCost = totalCost
    };
}
```

---

#### **Step 4: Booking Confirmation**

**User Actions:**
```
1. Review booking details
2. Confirm thông tin chính xác
3. Click "Proceed to Payment"
```

**UI Display:**

```
┌────────────────────────────────────────────┐
│  ✅ Booking Confirmation                   │
├────────────────────────────────────────────┤
│  Booking Code: #BK-2024-001               │
│                                            │
│  📅 Rental Period                          │
│  Pickup:  Dec 10, 2024 at 10:00 AM       │
│  Return:  Dec 15, 2024 at 10:00 AM       │
│  Duration: 5 days                          │
│                                            │
│  🚗 Vehicle Details                        │
│  Toyota Camry 2024                        │
│  Plate: 51A-12345                         │
│  Color: White                             │
│                                            │
│  💰 Cost Breakdown                         │
│  Daily Rate:    800,000 VND               │
│  × 5 days       4,000,000 VND             │
│  Discount (10%) -400,000 VND              │
│  Tax (10%)      360,000 VND               │
│  ─────────────────────────                │
│  Total:         3,960,000 VND             │
│                                            │
│  [Back] [Proceed to Payment →]            │
└────────────────────────────────────────────┘
```

---

#### **Step 5: View Booking Status**

**User Actions:**
```
1. Vào "My Bookings"
2. Xem list các bookings
3. Click vào booking để xem chi tiết
4. Receive real-time updates via SignalR
```

**Page:** `Pages/Bookings/MyBookings.cshtml`

```html
<div class="container mt-4">
    <h2 class="mb-4">My Bookings</h2>
    
    <!-- Filter Tabs -->
    <ul class="nav nav-pills mb-4">
        <li class="nav-item">
            <a class="nav-link active" href="?status=all">All</a>
        </li>
        <li class="nav-item">
            <a class="nav-link" href="?status=pending">Pending</a>
        </li>
        <li class="nav-item">
            <a class="nav-link" href="?status=confirmed">Confirmed</a>
        </li>
        <li class="nav-item">
            <a class="nav-link" href="?status=completed">Completed</a>
        </li>
    </ul>
    
    <div class="row">
        @foreach (var booking in Model.Bookings)
        {
            <div class="col-12 mb-3">
                <div class="card booking-card" data-booking-id="@booking.BookingId">
                    <div class="card-body">
                        <div class="row align-items-center">
                            <div class="col-md-2">
                                <img src="@booking.CarImageUrl" class="img-fluid rounded" alt="Car">
                            </div>
                            <div class="col-md-6">
                                <h5 class="mb-1">@booking.CarBrand @booking.CarModel</h5>
                                <p class="text-muted mb-2">
                                    <i class="fas fa-calendar me-2"></i>
                                    @booking.PickupDate.ToString("MMM dd") - 
                                    @booking.ReturnDate.ToString("MMM dd, yyyy")
                                </p>
                                <p class="mb-0">
                                    <strong>Booking Code:</strong> @booking.BookingCode
                                </p>
                            </div>
                            <div class="col-md-2 text-center">
                                <h4 class="text-primary mb-0">
                                    @booking.TotalCost.ToString("N0") VND
                                </h4>
                            </div>
                            <div class="col-md-2 text-end">
                                <span class="status-badge status-@booking.Status.ToLower() booking-status">
                                    @booking.Status
                                </span>
                                <div class="mt-2">
                                    <a asp-page="Details" asp-route-id="@booking.BookingId" 
                                       class="btn btn-sm btn-outline-primary">
                                        View Details
                                    </a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        }
    </div>
</div>

<script>
// Listen for booking status updates via SignalR
if (window.signalRConnection) {
    window.signalRConnection.on("BookingStatusChanged", function (data) {
        updateBookingStatus(data.BookingId, data.Status);
        showToastNotification(
            `Booking ${data.BookingCode} status updated to ${data.Status}`,
            'info'
        );
    });
}

function updateBookingStatus(bookingId, status) {
    const card = document.querySelector(`[data-booking-id="${bookingId}"]`);
    if (card) {
        const statusBadge = card.querySelector('.booking-status');
        statusBadge.className = `status-badge status-${status.toLowerCase()} booking-status`;
        statusBadge.textContent = status;
    }
}
</script>
```

---

### Flow Diagram

```
[User] → Search Cars → View Details → Create Booking → Payment → Confirmation
   ↓                      ↓               ↓              ↓          ↓
[System] Check          Load Car      Validate       Process    Send
         Availability   Details       Dates          Payment    Notifications
   ↓                      ↓               ↓              ↓          ↓
[Database] Cars         Cars +         Create         Update     Create
           Bookings     Images         Booking        Booking    Notification
                        Reviews        Record         Status     Record
```

---

## 💳 FLOW 2: PAYMENT PROCESSING

### Overview

**Mô tả:** Xử lý thanh toán cho booking với nhiều payment methods, discount codes, và real-time payment confirmation.

**Actors:**
- Customer
- Payment Gateway (simulated)
- System
- Admin

**Payment Methods:**
- Credit/Debit Card
- Bank Transfer
- Cash (pay at pickup)
- E-Wallet (Momo, ZaloPay)

---

### Step-by-Step Flow

#### **Step 1: Payment Page**

**File:** `Pages/Payments/Process.cshtml.cs`

```csharp
public class ProcessPaymentModel : PageModel
{
    private readonly IBookingService _bookingService;
    private readonly IPaymentService _paymentService;
    private readonly IHubContext<NotificationHub> _hubContext;

    public BookingDTO Booking { get; set; }
    
    [BindProperty]
    public CreatePaymentDTO PaymentInput { get; set; }

    public async Task<IActionResult> OnGetAsync(int bookingId)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            return RedirectToPage("/Account/Login");
        }

        Booking = await _bookingService.GetBookingByIdAsync(bookingId);
        
        if (Booking == null || Booking.UserId != userId.Value)
        {
            return NotFound();
        }

        if (Booking.Status == "Paid")
        {
            return RedirectToPage("/Bookings/Details", new { id = bookingId });
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // Process payment
            var payment = await _paymentService.ProcessPaymentAsync(PaymentInput);

            if (payment.PaymentStatus == "Completed")
            {
                // Update booking status
                await _bookingService.UpdateBookingStatusAsync(
                    PaymentInput.BookingId,
                    "Confirmed"
                );

                // Send notification to user
                await _hubContext.Clients
                    .Group($"User_{Booking.UserId}")
                    .SendAsync("ReceiveNotification", new
                    {
                        Title = "Payment Successful",
                        Message = $"Your payment for booking {Booking.BookingCode} has been processed.",
                        Type = "Success"
                    });

                // Send notification to admins
                await _hubContext.Clients
                    .Group("AdminGroup")
                    .SendAsync("ReceiveNotification", new
                    {
                        Title = "New Payment Received",
                        Message = $"Payment of {payment.Amount:N0} VND received for {Booking.BookingCode}",
                        Type = "Success"
                    });

                TempData["SuccessMessage"] = "Payment successful!";
                return RedirectToPage("/Payments/Receipt", new { paymentId = payment.PaymentId });
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Payment failed. Please try again.");
                return Page();
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
```

#### **Step 2: Payment Service Processing**

```csharp
// PaymentService.ProcessPaymentAsync()
public async Task<PaymentDTO> ProcessPaymentAsync(CreatePaymentDTO dto)
{
    var booking = await _bookingRepo.GetByIdAsync(dto.BookingId);
    if (booking == null)
    {
        throw new InvalidOperationException("Booking not found.");
    }

    if (booking.Status == "Paid" || booking.Status == "Confirmed")
    {
        throw new InvalidOperationException("Booking already paid.");
    }

    var payment = new Payment
    {
        BookingId = dto.BookingId,
        Amount = dto.Amount,
        PaymentMethod = dto.PaymentMethod,
        PaymentDate = DateTime.Now,
        PaymentStatus = "Processing",
        TransactionId = GenerateTransactionId()
    };

    await _paymentRepo.AddAsync(payment);
    await _paymentRepo.SaveChangesAsync();

    // Simulate payment gateway processing
    await Task.Delay(1000); // Simulate network delay

    // For demo purposes, always succeed
    // In production, integrate with real payment gateway
    bool paymentSuccessful = true;

    if (dto.PaymentMethod == "CreditCard")
    {
        // Validate card (simplified)
        paymentSuccessful = dto.CardNumber?.Length == 16;
    }

    if (paymentSuccessful)
    {
        payment.PaymentStatus = "Completed";
        booking.Status = "Confirmed";
    }
    else
    {
        payment.PaymentStatus = "Failed";
    }

    await _paymentRepo.UpdateAsync(payment);
    await _bookingRepo.UpdateAsync(booking);
    await _paymentRepo.SaveChangesAsync();

    return _mapper.Map<PaymentDTO>(payment);
}

private string GenerateTransactionId()
{
    return $"TXN-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
}
```

#### **Step 3: Payment Receipt**

**UI Display:**

```
┌────────────────────────────────────────────┐
│  ✅ Payment Successful                     │
├────────────────────────────────────────────┤
│  Transaction ID: TXN-20241206123456-A1B2   │
│  Payment Date: Dec 06, 2024 12:34 PM      │
│                                            │
│  Payment Method: Credit Card              │
│  Card: •••• •••• •••• 1234                │
│                                            │
│  Booking Details                           │
│  Booking Code: #BK-2024-001               │
│  Car: Toyota Camry 2024                   │
│  Duration: Dec 10 - Dec 15 (5 days)       │
│                                            │
│  Amount Paid: 3,960,000 VND               │
│                                            │
│  [Download Receipt] [View Booking]        │
└────────────────────────────────────────────┘
```

---

### Payment Flow Diagram

```mermaid
sequenceDiagram
    participant U as User
    participant P as Payment Page
    participant S as Payment Service
    participant G as Payment Gateway
    participant D as Database
    participant N as SignalR Hub

    U->>P: Submit payment details
    P->>S: ProcessPaymentAsync()
    S->>D: Create Payment record (Processing)
    S->>G: Process payment
    G-->>S: Payment result
    alt Payment Successful
        S->>D: Update Payment (Completed)
        S->>D: Update Booking (Confirmed)
        S->>N: Notify user & admin
        N-->>U: Real-time notification
        S-->>P: Payment success
        P-->>U: Show receipt
    else Payment Failed
        S->>D: Update Payment (Failed)
        S-->>P: Payment failed
        P-->>U: Show error
    end
```

---

## 📊 FLOW 3: ADMIN DASHBOARD & ANALYTICS

### Overview

**Mô tả:** Admin dashboard với real-time statistics, revenue tracking, charts, và performance monitoring.

**Actors:**
- Admin/Staff
- System

**Features:**
- Real-time statistics (total revenue, bookings, active rentals)
- Revenue by month chart
- Top performing cars
- Recent bookings table
- Car availability overview

---

### Dashboard Implementation

**File:** `Pages/Dashboard/Index.cshtml.cs`

```csharp
public class DashboardIndexModel : PageModel
{
    private readonly IDashboardService _dashboardService;
    private readonly IBookingService _bookingService;

    public DashboardStatisticsDTO Statistics { get; set; }
    public IEnumerable<BookingDTO> RecentBookings { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userRole = HttpContext.Session.GetString("UserRole");
        if (userRole != "Admin" && userRole != "Staff")
        {
            return RedirectToPage("/Index");
        }

        // Get dashboard statistics
        Statistics = await _dashboardService.GetDashboardStatisticsAsync();

        // Get recent bookings
        RecentBookings = await _bookingService.GetRecentBookingsAsync(10);

        return Page();
    }

    // AJAX endpoint for real-time updates
    public async Task<IActionResult> OnGetRefreshStatsAsync()
    {
        var stats = await _dashboardService.GetDashboardStatisticsAsync();
        return new JsonResult(stats);
    }
}
```

**Dashboard Service:**

```csharp
public async Task<DashboardStatisticsDTO> GetDashboardStatisticsAsync()
{
    var bookings = await _bookingRepo.GetAllAsync();
    var cars = await _carRepo.GetAllAsync();
    var payments = await _paymentRepo
        .GetQueryable()
        .Where(p => p.PaymentStatus == "Completed")
        .ToListAsync();

    // Calculate statistics
    var totalRevenue = payments.Sum(p => p.Amount);
    var totalBookings = bookings.Count();
    var activeBookings = bookings.Count(b => b.Status == "Confirmed" && 
                                            b.PickupDate <= DateTime.Now && 
                                            b.ReturnDate >= DateTime.Now);
    var totalCars = cars.Count();
    var availableCars = cars.Count(c => c.Status == "Available");

    // Revenue by month (last 6 months)
    var sixMonthsAgo = DateTime.Now.AddMonths(-6);
    var revenueByMonth = payments
        .Where(p => p.PaymentDate >= sixMonthsAgo)
        .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
        .Select(g => new RevenueByMonthDTO
        {
            Year = g.Key.Year,
            Month = g.Key.Month,
            MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
            Revenue = g.Sum(p => p.Amount)
        })
        .OrderBy(r => r.Year)
        .ThenBy(r => r.Month)
        .ToList();

    // Top 5 cars by revenue
    var topCars = bookings
        .Where(b => b.Payment != null && b.Payment.PaymentStatus == "Completed")
        .GroupBy(b => new { b.CarId, b.Car.Brand, b.Car.Model })
        .Select(g => new TopCarDTO
        {
            CarId = g.Key.CarId,
            CarName = $"{g.Key.Brand} {g.Key.Model}",
            TotalBookings = g.Count(),
            TotalRevenue = g.Sum(b => b.TotalCost)
        })
        .OrderByDescending(c => c.TotalRevenue)
        .Take(5)
        .ToList();

    return new DashboardStatisticsDTO
    {
        TotalRevenue = totalRevenue,
        TotalBookings = totalBookings,
        ActiveBookings = activeBookings,
        TotalCars = totalCars,
        AvailableCars = availableCars,
        RevenueByMonth = revenueByMonth,
        TopCars = topCars
    };
}
```

**Dashboard UI:**

```html
@page
@model DashboardIndexModel

<div class="container-fluid mt-4">
    <h2 class="mb-4">Dashboard Overview</h2>
    
    <!-- Statistics Cards -->
    <div class="row g-4 mb-4">
        <div class="col-md-3">
            <div class="card stat-card gradient-primary text-white">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <i class="fas fa-dollar-sign fa-3x me-3"></i>
                        <div>
                            <p class="stat-label mb-1">Total Revenue</p>
                            <h2 class="stat-value mb-0" id="totalRevenue">
                                @Model.Statistics.TotalRevenue.ToString("N0") VND
                            </h2>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="col-md-3">
            <div class="card stat-card gradient-secondary text-white">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <i class="fas fa-calendar-check fa-3x me-3"></i>
                        <div>
                            <p class="stat-label mb-1">Total Bookings</p>
                            <h2 class="stat-value mb-0" id="totalBookings">
                                @Model.Statistics.TotalBookings
                            </h2>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="col-md-3">
            <div class="card stat-card gradient-warning text-white">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <i class="fas fa-car fa-3x me-3"></i>
                        <div>
                            <p class="stat-label mb-1">Active Rentals</p>
                            <h2 class="stat-value mb-0" id="activeBookings">
                                @Model.Statistics.ActiveBookings
                            </h2>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="col-md-3">
            <div class="card stat-card gradient-danger text-white">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <i class="fas fa-warehouse fa-3x me-3"></i>
                        <div>
                            <p class="stat-label mb-1">Available Cars</p>
                            <h2 class="stat-value mb-0" id="availableCars">
                                @Model.Statistics.AvailableCars / @Model.Statistics.TotalCars
                            </h2>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Charts Row -->
    <div class="row g-4 mb-4">
        <div class="col-md-8">
            <div class="card">
                <div class="card-header bg-white">
                    <h5 class="mb-0">Revenue Trend (Last 6 Months)</h5>
                </div>
                <div class="card-body">
                    <canvas id="revenueChart" height="80"></canvas>
                </div>
            </div>
        </div>
        
        <div class="col-md-4">
            <div class="card">
                <div class="card-header bg-white">
                    <h5 class="mb-0">Top Performing Cars</h5>
                </div>
                <div class="card-body">
                    <canvas id="topCarsChart" height="200"></canvas>
                </div>
            </div>
        </div>
    </div>
    
    <!-- Recent Bookings Table -->
    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-header bg-white d-flex justify-content-between align-items-center">
                    <h5 class="mb-0">Recent Bookings</h5>
                    <a asp-page="/Admin/Bookings/Index" class="btn btn-sm btn-primary">
                        View All
                    </a>
                </div>
                <div class="card-body">
                    <div class="table-responsive">
                        <table class="table table-modern">
                            <thead>
                                <tr>
                                    <th>Booking Code</th>
                                    <th>Customer</th>
                                    <th>Car</th>
                                    <th>Dates</th>
                                    <th>Total</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach (var booking in Model.RecentBookings)
                                {
                                    <tr data-booking-id="@booking.BookingId">
                                        <td class="fw-semibold">@booking.BookingCode</td>
                                        <td>@booking.UserFullName</td>
                                        <td>@booking.CarBrand @booking.CarModel</td>
                                        <td>
                                            @booking.PickupDate.ToString("MMM dd") - 
                                            @booking.ReturnDate.ToString("MMM dd")
                                        </td>
                                        <td class="fw-bold text-primary">
                                            @booking.TotalCost.ToString("N0") VND
                                        </td>
                                        <td>
                                            <span class="status-badge status-@booking.Status.ToLower() booking-status">
                                                @booking.Status
                                            </span>
                                        </td>
                                        <td>
                                            <a asp-page="/Admin/Bookings/Details" 
                                               asp-route-id="@booking.BookingId"
                                               class="btn btn-sm btn-primary">
                                                <i class="fas fa-eye"></i>
                                            </a>
                                        </td>
                                    </tr>
                                }
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

@section Scripts {
<script src="https://cdn.jsdelivr.net/npm/chart.js@4.0.0/dist/chart.umd.min.js"></script>
<script>
    // Revenue Chart
    const revenueData = @Html.Raw(Json.Serialize(Model.Statistics.RevenueByMonth));
    
    const revenueCtx = document.getElementById('revenueChart').getContext('2d');
    new Chart(revenueCtx, {
        type: 'line',
        data: {
            labels: revenueData.map(d => d.monthName),
            datasets: [{
                label: 'Revenue (VND)',
                data: revenueData.map(d => d.revenue),
                borderColor: '#2563eb',
                backgroundColor: 'rgba(37, 99, 235, 0.1)',
                tension: 0.4,
                fill: true
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return context.parsed.y.toLocaleString('vi-VN') + ' VND';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: function(value) {
                            return (value / 1000000).toFixed(1) + 'M';
                        }
                    }
                }
            }
        }
    });
    
    // Top Cars Chart
    const topCarsData = @Html.Raw(Json.Serialize(Model.Statistics.TopCars));
    
    const topCarsCtx = document.getElementById('topCarsChart').getContext('2d');
    new Chart(topCarsCtx, {
        type: 'doughnut',
        data: {
            labels: topCarsData.map(c => c.carName),
            datasets: [{
                data: topCarsData.map(c => c.totalRevenue),
                backgroundColor: [
                    '#2563eb',
                    '#10b981',
                    '#f59e0b',
                    '#ef4444',
                    '#8b5cf6'
                ]
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { position: 'bottom' },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return context.label + ': ' + 
                                   context.parsed.toLocaleString('vi-VN') + ' VND';
                        }
                    }
                }
            }
        }
    });
    
    // Auto-refresh dashboard every 30 seconds
    setInterval(async function() {
        const response = await fetch('?handler=RefreshStats');
        const stats = await response.json();
        
        document.getElementById('totalRevenue').textContent = 
            stats.totalRevenue.toLocaleString('vi-VN') + ' VND';
        document.getElementById('totalBookings').textContent = stats.totalBookings;
        document.getElementById('activeBookings').textContent = stats.activeBookings;
        document.getElementById('availableCars').textContent = 
            stats.availableCars + ' / ' + stats.totalCars;
    }, 30000);
    
    // Listen for real-time updates via SignalR
    if (window.signalRConnection) {
        window.signalRConnection.on("DashboardStatsUpdated", function(stats) {
            // Update UI with new stats
            updateDashboardUI(stats);
        });
    }
</script>
}
```

---

## 🔔 FLOW 4: REAL-TIME NOTIFICATION SYSTEM

### Overview

**Mô tả:** Real-time notification system sử dụng SignalR để gửi instant updates cho users và admins.

**Notification Types:**
- Booking created
- Payment successful
- Booking status changed
- Admin alerts for new bookings
- Maintenance reminders

**Implementation:** Đã được document chi tiết trong **06-SignalR-Implementation.md**

### Key Features

✅ **User Notifications:**
- Booking confirmation
- Payment success/failure
- Booking status updates
- Upcoming rental reminders

✅ **Admin Notifications:**
- New booking alerts
- Payment received
- Car maintenance due
- Customer reviews

✅ **Real-time Updates:**
- Dashboard statistics refresh
- Booking table updates
- Availability changes

---

## 📋 USE CASE DIAGRAMS

### Customer Use Cases

```
                    Car Rental System
        ┌────────────────────────────────┐
        │                                │
[Customer]                              │
   │                                     │
   ├──> Browse Cars                     │
   ├──> Search & Filter                 │
   ├──> View Car Details                │
   ├──> Create Booking ────────────────>│──> Check Availability
   ├──> Make Payment                    │──> Calculate Cost
   ├──> View My Bookings                │──> Apply Discount
   ├──> Cancel Booking                  │──> Process Payment
   └──> Leave Review                    │──> Send Notifications
        │                                │
        └────────────────────────────────┘
```

### Admin Use Cases

```
                    Admin Panel
        ┌────────────────────────────────┐
        │                                │
[Admin/Staff]                           │
   │                                     │
   ├──> View Dashboard ─────────────────>│──> Generate Statistics
   ├──> Manage Cars                     │──> Track Revenue
   │    ├─> Add Car                     │──> Monitor Bookings
   │    ├─> Edit Car                    │
   │    └─> Delete Car                  │
   ├──> Manage Bookings                 │
   │    ├─> Approve Booking             │
   │    ├─> Update Status               │
   │    └─> Cancel Booking              │
   ├──> View Payments                   │
   ├──> Manage Users                    │
   └──> Schedule Maintenance            │
        │                                │
        └────────────────────────────────┘
```

---

## 📝 SEQUENCE DIAGRAMS

### Complete Booking Flow

```mermaid
sequenceDiagram
    participant C as Customer
    participant UI as Web UI
    participant BS as Booking Service
    participant PS as Payment Service
    participant DB as Database
    participant SH as SignalR Hub

    C->>UI: Search for cars
    UI->>BS: SearchCarsAsync()
    BS->>DB: Query available cars
    DB-->>BS: Car list
    BS-->>UI: CarListDTO[]
    UI-->>C: Display cars

    C->>UI: Select car & dates
    UI->>BS: CalculateBookingCostAsync()
    BS->>DB: Get car details
    BS->>DB: Check discount code
    BS-->>UI: BookingCalculationDTO
    UI-->>C: Show cost breakdown

    C->>UI: Confirm booking
    UI->>BS: CreateBookingAsync()
    BS->>DB: Insert booking
    BS->>SH: Notify user & admin
    SH-->>C: Real-time notification
    BS-->>UI: BookingDTO
    UI-->>C: Redirect to payment

    C->>UI: Enter payment details
    UI->>PS: ProcessPaymentAsync()
    PS->>DB: Create payment record
    PS->>DB: Update booking status
    PS->>SH: Notify success
    SH-->>C: Payment confirmation
    PS-->>UI: PaymentDTO
    UI-->>C: Show receipt
```

---

## 📊 STATE DIAGRAMS

### Booking Status Flow

```
[Initial]
   │
   ▼
[Pending] ──────────> [Cancelled]
   │                      ▲
   │ Payment              │
   │ Received             │ User/Admin
   ▼                      │ Cancels
[Confirmed] ─────────────┘
   │
   │ Pickup Date
   │ Reached
   ▼
[Active]
   │
   │ Return Date
   │ Passed
   ▼
[Completed]
   │
   │ Review
   │ Submitted
   ▼
[Reviewed]
```

### Payment Status Flow

```
[Initial]
   │
   ▼
[Processing] ───────> [Failed]
   │                      │
   │ Gateway              │ Retry
   │ Success              │
   ▼                      ▼
[Completed] <──────── [Pending]
   │
   │ Invoice
   │ Generated
   ▼
[Invoiced]
```

---

## 📝 CHECKLIST

### Flow Implementation
- [ ] ✅ Complete Booking Journey với search → booking → payment
- [ ] ✅ Payment Processing với multiple methods và discount codes
- [ ] ✅ Admin Dashboard với real-time statistics và charts
- [ ] ✅ Real-time Notification System với SignalR

### Documentation
- [ ] ✅ Step-by-step flow descriptions
- [ ] ✅ Code examples for each major component
- [ ] ✅ UI mockups và display examples
- [ ] ✅ Use case diagrams
- [ ] ✅ Sequence diagrams
- [ ] ✅ State diagrams

### Business Requirements
- [ ] ✅ Minimum 3 main flows (excluding CRUD)
- [ ] ✅ Dashboard với reports & statistics
- [ ] ✅ Real-time updates via SignalR
- [ ] ✅ Professional design với color scheme

---

## 🎯 SUMMARY

### Implemented Flows

**1. Complete Booking Journey** ⭐⭐⭐⭐⭐
- Search & filter cars với availability checking
- Detailed car information với images & reviews
- Real-time cost calculation với discount codes
- Booking creation với validation
- Status tracking với real-time updates

**2. Payment Processing** ⭐⭐⭐⭐⭐
- Multiple payment methods (Card, Transfer, Cash, E-Wallet)
- Discount code application
- Tax calculation (10%)
- Transaction tracking
- Payment receipt generation
- Real-time payment confirmations

**3. Admin Dashboard & Analytics** ⭐⭐⭐⭐⭐
- Real-time statistics (revenue, bookings, cars)
- Revenue trend chart (6 months)
- Top performing cars chart
- Recent bookings table
- Auto-refresh every 30 seconds
- SignalR integration for live updates

**4. Real-time Notification System** ⭐⭐⭐⭐⭐
- SignalR Hub implementation
- User-specific notifications
- Admin group notifications
- Toast notifications với Bootstrap
- Connection status monitoring
- Automatic reconnection

---

**Total Flows:** 4 major business flows  
**Complexity:** ⭐⭐⭐⭐⭐ Very High  
**Estimated Time:** 8-12 giờ implementation  

💡 **Achievement Unlocked:** Tất cả business requirements đã được fulfill với professional implementation!

---

**Documentation Complete! 🎉**

Toàn bộ 8 files documentation đã được tạo xong:
1. ✅ README.md - Navigation hub
2. ✅ 01-Project-Setup.md - Environment setup
3. ✅ 02-Database-Design.md - Complete database schema
4. ✅ 03-Data-Access-Layer.md - Entities & repositories
5. ✅ 04-Business-Logic-Layer.md - Services & DTOs
6. ✅ 05-Presentation-Layer.md - Razor Pages & UI
7. ✅ 06-SignalR-Implementation.md - Real-time features
8. ✅ 07-UI-Design-Guide.md - Design system
9. ✅ 08-Business-Flows.md - Business flows & diagrams
