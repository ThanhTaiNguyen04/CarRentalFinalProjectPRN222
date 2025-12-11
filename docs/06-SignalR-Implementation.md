# 6️⃣ SIGNALR REAL-TIME IMPLEMENTATION

## 📋 Mục Lục
- [Overview](#overview)
- [SignalR Hub Setup](#signalr-hub-setup)
- [Notification System](#notification-system)
- [Real-time Booking Updates](#real-time-booking-updates)
- [Client-Side Integration](#client-side-integration)
- [Testing SignalR](#testing-signalr)

---

## 🎯 OVERVIEW

### What is SignalR?
SignalR là thư viện của ASP.NET Core cho phép real-time communication giữa server và client. Trong hệ thống Car Rental, chúng ta sử dụng SignalR để:

✅ **Real-time Notifications** - Thông báo booking status, payment confirmation  
✅ **Live Dashboard Updates** - Cập nhật thống kê real-time  
✅ **Admin Alerts** - Thông báo khi có booking mới  
✅ **User Activity Tracking** - Hiển thị online users  

### Architecture Flow

```
Client Browser (JavaScript)
    ↓ WebSocket Connection
SignalR Hub (Server)
    ↓ Broadcast/Send
All Connected Clients / Specific User
```

---

## 🔧 SIGNALR HUB SETUP

### Install SignalR Package

Thêm vào `CarRentalSystem.Web.csproj`:

```xml
<PackageReference Include="Microsoft.AspNetCore.SignalR.Client" Version="8.0.0" />
```

### Create Notification Hub

**File:** `src/CarRentalSystem.Web/Hubs/NotificationHub.cs`

```csharp
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CarRentalSystem.Web.Hubs
{
    public class NotificationHub : Hub
    {
        // Connection Management
        public override async Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Session.GetInt32("UserId");
            
            if (userId.HasValue)
            {
                // Add user to their personal group
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
                
                var userRole = Context.GetHttpContext()?.Session.GetString("UserRole");
                
                // Add admin/staff to admin group
                if (userRole == "Admin" || userRole == "Staff")
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "AdminGroup");
                }
                
                // Notify others that user is online
                await Clients.Others.SendAsync("UserConnected", userId);
            }
            
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.GetHttpContext()?.Session.GetInt32("UserId");
            
            if (userId.HasValue)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"User_{userId}");
                await Clients.Others.SendAsync("UserDisconnected", userId);
            }
            
            await base.OnDisconnectedAsync(exception);
        }

        // Send notification to specific user
        public async Task SendNotificationToUser(int userId, string message, string type)
        {
            await Clients.Group($"User_{userId}").SendAsync("ReceiveNotification", new
            {
                Message = message,
                Type = type,
                Timestamp = DateTime.Now
            });
        }

        // Send notification to all admins
        public async Task SendNotificationToAdmins(string message, string type)
        {
            await Clients.Group("AdminGroup").SendAsync("ReceiveNotification", new
            {
                Message = message,
                Type = type,
                Timestamp = DateTime.Now
            });
        }

        // Broadcast to all connected clients
        public async Task BroadcastMessage(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message, DateTime.Now);
        }

        // Update dashboard statistics in real-time
        public async Task UpdateDashboardStats(object stats)
        {
            await Clients.Group("AdminGroup").SendAsync("DashboardStatsUpdated", stats);
        }

        // Booking status update
        public async Task NotifyBookingStatusChange(int userId, int bookingId, string status)
        {
            await Clients.Group($"User_{userId}").SendAsync("BookingStatusChanged", new
            {
                BookingId = bookingId,
                Status = status,
                Timestamp = DateTime.Now
            });
        }
    }
}
```

### Register SignalR in Program.cs

**File:** `src/CarRentalSystem.Web/Program.cs`

```csharp
using CarRentalSystem.Web.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorPages();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add SignalR
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});

// ... other services registration

var app = builder.Build();

// Configure middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapRazorPages();

// Map SignalR Hub
app.MapHub<NotificationHub>("/notificationHub");

app.Run();
```

---

## 🔔 NOTIFICATION SYSTEM

### Notification Service Interface

**File:** `src/CarRentalSystem.Services/Interfaces/INotificationService.cs`

```csharp
using CarRentalSystem.Services.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDTO>> GetUserNotificationsAsync(int userId);
        Task<NotificationDTO> CreateNotificationAsync(CreateNotificationDTO dto);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadAsync(int userId);
        Task DeleteNotificationAsync(int notificationId);
        Task<int> GetUnreadCountAsync(int userId);
    }
}
```

### Notification Service Implementation

**File:** `src/CarRentalSystem.Services/Services/NotificationService.cs`

```csharp
using AutoMapper;
using CarRentalSystem.Data.Entities;
using CarRentalSystem.Data.Repositories.Interfaces;
using CarRentalSystem.Services.DTOs;
using CarRentalSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRentalSystem.Services.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRepository<Notification> _notificationRepo;
        private readonly IMapper _mapper;

        public NotificationService(
            IRepository<Notification> notificationRepo,
            IMapper mapper)
        {
            _notificationRepo = notificationRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NotificationDTO>> GetUserNotificationsAsync(int userId)
        {
            var notifications = await _notificationRepo
                .GetQueryable()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

            return _mapper.Map<IEnumerable<NotificationDTO>>(notifications);
        }

        public async Task<NotificationDTO> CreateNotificationAsync(CreateNotificationDTO dto)
        {
            var notification = _mapper.Map<Notification>(dto);
            notification.CreatedAt = DateTime.Now;
            notification.IsRead = false;

            await _notificationRepo.AddAsync(notification);
            await _notificationRepo.SaveChangesAsync();

            return _mapper.Map<NotificationDTO>(notification);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _notificationRepo.GetByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                await _notificationRepo.UpdateAsync(notification);
                await _notificationRepo.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var notifications = await _notificationRepo
                .GetQueryable()
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
            }

            await _notificationRepo.SaveChangesAsync();
        }

        public async Task DeleteNotificationAsync(int notificationId)
        {
            await _notificationRepo.DeleteAsync(notificationId);
            await _notificationRepo.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _notificationRepo
                .GetQueryable()
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }
    }
}
```

### Notification DTOs

**File:** `src/CarRentalSystem.Services/DTOs/NotificationDTO.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Services.DTOs
{
    public class NotificationDTO
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "Info"; // Info, Success, Warning, Error
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class CreateNotificationDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Type { get; set; } = "Info";
    }
}
```

---

## 📊 REAL-TIME BOOKING UPDATES

### Enhanced Booking Service with SignalR

**File:** `src/CarRentalSystem.Services/Services/BookingService.cs` (Update)

```csharp
using Microsoft.AspNetCore.SignalR;
using CarRentalSystem.Web.Hubs;

public class BookingService : IBookingService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly INotificationService _notificationService;
    // ... other dependencies

    public BookingService(
        IBookingRepository bookingRepo,
        IRepository<Car> carRepo,
        IRepository<DiscountCode> discountRepo,
        IMapper mapper,
        IHubContext<NotificationHub> hubContext,
        INotificationService notificationService)
    {
        _bookingRepo = bookingRepo;
        _carRepo = carRepo;
        _discountRepo = discountRepo;
        _mapper = mapper;
        _hubContext = hubContext;
        _notificationService = notificationService;
    }

    public async Task<BookingDTO> CreateBookingAsync(CreateBookingDTO dto)
    {
        // ... existing booking creation logic

        var booking = new Booking
        {
            UserId = dto.UserId,
            CarId = dto.CarId,
            PickupDate = dto.PickupDate,
            ReturnDate = dto.ReturnDate,
            TotalCost = calculation.TotalCost,
            Status = "Pending",
            BookingCode = GenerateBookingCode(),
            CreatedAt = DateTime.Now
        };

        await _bookingRepo.AddAsync(booking);
        await _bookingRepo.SaveChangesAsync();

        // Send notification to user
        await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
        {
            UserId = dto.UserId,
            Title = "Booking Created",
            Message = $"Your booking {booking.BookingCode} has been created successfully.",
            Type = "Success"
        });

        // Send real-time notification via SignalR
        await _hubContext.Clients
            .Group($"User_{dto.UserId}")
            .SendAsync("ReceiveNotification", new
            {
                Title = "Booking Created",
                Message = $"Your booking {booking.BookingCode} has been created successfully.",
                Type = "Success",
                Timestamp = DateTime.Now
            });

        // Notify admins about new booking
        await _hubContext.Clients
            .Group("AdminGroup")
            .SendAsync("NewBookingCreated", new
            {
                BookingId = booking.BookingId,
                BookingCode = booking.BookingCode,
                UserId = dto.UserId,
                CarId = dto.CarId,
                TotalCost = booking.TotalCost,
                Timestamp = DateTime.Now
            });

        return _mapper.Map<BookingDTO>(booking);
    }

    public async Task<bool> UpdateBookingStatusAsync(int bookingId, string status)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId);
        if (booking == null) return false;

        booking.Status = status;
        await _bookingRepo.UpdateAsync(booking);
        await _bookingRepo.SaveChangesAsync();

        // Create notification
        await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
        {
            UserId = booking.UserId,
            Title = "Booking Status Updated",
            Message = $"Your booking {booking.BookingCode} status has been updated to {status}.",
            Type = status == "Confirmed" ? "Success" : "Info"
        });

        // Send real-time update
        await _hubContext.Clients
            .Group($"User_{booking.UserId}")
            .SendAsync("BookingStatusChanged", new
            {
                BookingId = bookingId,
                BookingCode = booking.BookingCode,
                Status = status,
                Timestamp = DateTime.Now
            });

        return true;
    }

    // ... other methods
}
```

---

## 🖥️ CLIENT-SIDE INTEGRATION

### SignalR JavaScript Client

**File:** `src/CarRentalSystem.Web/wwwroot/js/signalr-client.js`

```javascript
// SignalR Connection Setup
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .configureLogging(signalR.LogLevel.Information)
    .build();

// Connection state handlers
connection.onreconnecting((error) => {
    console.log("Connection lost. Reconnecting...", error);
    showConnectionStatus("Reconnecting...", "warning");
});

connection.onreconnected((connectionId) => {
    console.log("Reconnected with ID:", connectionId);
    showConnectionStatus("Connected", "success");
    setTimeout(() => hideConnectionStatus(), 2000);
});

connection.onclose((error) => {
    console.log("Connection closed:", error);
    showConnectionStatus("Disconnected", "danger");
});

// Start connection
async function startSignalRConnection() {
    try {
        await connection.start();
        console.log("SignalR Connected");
        showConnectionStatus("Connected", "success");
        setTimeout(() => hideConnectionStatus(), 2000);
    } catch (err) {
        console.error("SignalR Connection Error:", err);
        setTimeout(startSignalRConnection, 5000);
    }
}

// Initialize connection when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    startSignalRConnection();
});

// ===== NOTIFICATION HANDLERS =====

// Receive general notification
connection.on("ReceiveNotification", function (notification) {
    console.log("Notification received:", notification);
    
    // Show toast notification
    showToastNotification(notification.Title || notification.Message, notification.Type);
    
    // Update notification badge
    updateNotificationBadge();
    
    // Play notification sound
    playNotificationSound();
});

// Booking status changed
connection.on("BookingStatusChanged", function (data) {
    console.log("Booking status changed:", data);
    
    showToastNotification(
        `Booking ${data.BookingCode} is now ${data.Status}`,
        "info"
    );
    
    // Update booking table if on bookings page
    if (window.location.pathname.includes('/Bookings/MyBookings')) {
        updateBookingRow(data.BookingId, data.Status);
    }
});

// New booking created (Admin only)
connection.on("NewBookingCreated", function (data) {
    console.log("New booking created:", data);
    
    showToastNotification(
        `New booking received: ${data.BookingCode}`,
        "success"
    );
    
    // Update dashboard if on dashboard page
    if (window.location.pathname.includes('/Dashboard')) {
        refreshDashboardStats();
    }
});

// Dashboard stats updated (Admin only)
connection.on("DashboardStatsUpdated", function (stats) {
    console.log("Dashboard stats updated:", stats);
    updateDashboardUI(stats);
});

// User connected/disconnected
connection.on("UserConnected", function (userId) {
    console.log("User connected:", userId);
});

connection.on("UserDisconnected", function (userId) {
    console.log("User disconnected:", userId);
});

// ===== HELPER FUNCTIONS =====

// Show toast notification
function showToastNotification(message, type) {
    const toastContainer = document.getElementById('toastContainer') || createToastContainer();
    
    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-white bg-${getBootstrapColor(type)} border-0`;
    toast.setAttribute('role', 'alert');
    toast.setAttribute('aria-live', 'assertive');
    toast.setAttribute('aria-atomic', 'true');
    
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <i class="fas fa-${getIcon(type)} me-2"></i>${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
    `;
    
    toastContainer.appendChild(toast);
    
    const bsToast = new bootstrap.Toast(toast, {
        autohide: true,
        delay: 5000
    });
    bsToast.show();
    
    toast.addEventListener('hidden.bs.toast', function () {
        toast.remove();
    });
}

function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toastContainer';
    container.className = 'toast-container position-fixed top-0 end-0 p-3';
    container.style.zIndex = '9999';
    document.body.appendChild(container);
    return container;
}

function getBootstrapColor(type) {
    const colors = {
        'success': 'success',
        'error': 'danger',
        'warning': 'warning',
        'info': 'info',
        'Info': 'info',
        'Success': 'success',
        'Warning': 'warning',
        'Error': 'danger'
    };
    return colors[type] || 'primary';
}

function getIcon(type) {
    const icons = {
        'success': 'check-circle',
        'error': 'exclamation-circle',
        'warning': 'exclamation-triangle',
        'info': 'info-circle',
        'Info': 'info-circle',
        'Success': 'check-circle',
        'Warning': 'exclamation-triangle',
        'Error': 'exclamation-circle'
    };
    return icons[type] || 'bell';
}

// Update notification badge
async function updateNotificationBadge() {
    try {
        const response = await fetch('/api/notifications/unread-count');
        const count = await response.json();
        
        const badge = document.getElementById('notificationBadge');
        if (badge) {
            badge.textContent = count;
            badge.style.display = count > 0 ? 'inline-block' : 'none';
        }
    } catch (error) {
        console.error('Error updating notification badge:', error);
    }
}

// Play notification sound
function playNotificationSound() {
    const audio = new Audio('/sounds/notification.mp3');
    audio.volume = 0.3;
    audio.play().catch(e => console.log('Cannot play sound:', e));
}

// Show connection status
function showConnectionStatus(message, type) {
    let statusDiv = document.getElementById('connectionStatus');
    
    if (!statusDiv) {
        statusDiv = document.createElement('div');
        statusDiv.id = 'connectionStatus';
        statusDiv.className = 'position-fixed bottom-0 start-0 m-3';
        statusDiv.style.zIndex = '9998';
        document.body.appendChild(statusDiv);
    }
    
    statusDiv.innerHTML = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            <i class="fas fa-wifi me-2"></i>${message}
        </div>
    `;
}

function hideConnectionStatus() {
    const statusDiv = document.getElementById('connectionStatus');
    if (statusDiv) {
        statusDiv.remove();
    }
}

// Update booking row in table
function updateBookingRow(bookingId, status) {
    const row = document.querySelector(`tr[data-booking-id="${bookingId}"]`);
    if (row) {
        const statusCell = row.querySelector('.booking-status');
        if (statusCell) {
            statusCell.className = `booking-status status-badge status-${status.toLowerCase()}`;
            statusCell.textContent = status;
        }
    }
}

// Refresh dashboard statistics
async function refreshDashboardStats() {
    try {
        const response = await fetch('/api/dashboard/stats');
        const stats = await response.json();
        updateDashboardUI(stats);
    } catch (error) {
        console.error('Error refreshing dashboard:', error);
    }
}

// Update dashboard UI
function updateDashboardUI(stats) {
    if (stats.totalRevenue) {
        const revenueEl = document.getElementById('totalRevenue');
        if (revenueEl) {
            revenueEl.textContent = stats.totalRevenue.toLocaleString('vi-VN');
        }
    }
    
    if (stats.totalBookings) {
        const bookingsEl = document.getElementById('totalBookings');
        if (bookingsEl) {
            bookingsEl.textContent = stats.totalBookings;
        }
    }
    
    if (stats.activeBookings) {
        const activeEl = document.getElementById('activeBookings');
        if (activeEl) {
            activeEl.textContent = stats.activeBookings;
        }
    }
}

// Export connection for use in other scripts
window.signalRConnection = connection;
```

### Add SignalR Client to Layout

**File:** `src/CarRentalSystem.Web/Pages/Shared/_Layout.cshtml` (Update)

```html
<!-- Add before closing </body> tag -->
<script src="~/lib/signalr/dist/browser/signalr.min.js"></script>
<script src="~/js/signalr-client.js" asp-append-version="true"></script>
```

### Notification Bell in Navigation

**File:** `src/CarRentalSystem.Web/Pages/Shared/_Layout.cshtml` (Update navbar)

```html
@if (userId.HasValue)
{
    <!-- Notification Bell -->
    <li class="nav-item dropdown">
        <a class="nav-link position-relative" href="#" id="notificationDropdown" 
           role="button" data-bs-toggle="dropdown" aria-expanded="false">
            <i class="fas fa-bell fa-lg"></i>
            <span id="notificationBadge" 
                  class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger"
                  style="display: none;">
                0
            </span>
        </a>
        <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="notificationDropdown" 
            style="width: 350px; max-height: 400px; overflow-y: auto;">
            <li class="dropdown-header d-flex justify-content-between align-items-center">
                <span class="fw-bold">Notifications</span>
                <button class="btn btn-sm btn-link text-decoration-none" 
                        onclick="markAllAsRead()">
                    Mark all as read
                </button>
            </li>
            <li><hr class="dropdown-divider"></li>
            <div id="notificationList">
                <li class="text-center py-3">
                    <span class="text-muted">No notifications</span>
                </li>
            </div>
        </ul>
    </li>
    
    <!-- Rest of nav items -->
}
```

---

## 🧪 TESTING SIGNALR

### Test Page for SignalR

**File:** `src/CarRentalSystem.Web/Pages/SignalRTest.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalSystem.Web.Pages
{
    public class SignalRTestModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
```

**File:** `src/CarRentalSystem.Web/Pages/SignalRTest.cshtml`

```html
@page
@model SignalRTestModel
@{
    ViewData["Title"] = "SignalR Test";
}

<div class="container mt-5">
    <h2>SignalR Test Page</h2>
    
    <div class="card mt-4">
        <div class="card-body">
            <h5>Connection Status</h5>
            <p>Status: <span id="connectionStatus" class="badge bg-secondary">Disconnected</span></p>
            <button class="btn btn-primary" onclick="testConnection()">Test Connection</button>
        </div>
    </div>
    
    <div class="card mt-4">
        <div class="card-body">
            <h5>Send Test Notification</h5>
            <div class="mb-3">
                <label class="form-label">Message</label>
                <input type="text" id="testMessage" class="form-control" value="Test notification">
            </div>
            <div class="mb-3">
                <label class="form-label">Type</label>
                <select id="testType" class="form-select">
                    <option value="info">Info</option>
                    <option value="success">Success</option>
                    <option value="warning">Warning</option>
                    <option value="error">Error</option>
                </select>
            </div>
            <button class="btn btn-success" onclick="sendTestNotification()">Send Notification</button>
        </div>
    </div>
    
    <div class="card mt-4">
        <div class="card-body">
            <h5>Message Log</h5>
            <div id="messageLog" class="border p-3" style="height: 300px; overflow-y: auto;">
                <!-- Messages will appear here -->
            </div>
        </div>
    </div>
</div>

@section Scripts {
<script>
    // Update connection status display
    if (window.signalRConnection) {
        window.signalRConnection.onreconnecting(() => {
            document.getElementById('connectionStatus').textContent = 'Reconnecting...';
            document.getElementById('connectionStatus').className = 'badge bg-warning';
        });
        
        window.signalRConnection.onreconnected(() => {
            document.getElementById('connectionStatus').textContent = 'Connected';
            document.getElementById('connectionStatus').className = 'badge bg-success';
        });
        
        window.signalRConnection.onclose(() => {
            document.getElementById('connectionStatus').textContent = 'Disconnected';
            document.getElementById('connectionStatus').className = 'badge bg-danger';
        });
        
        // Check initial state
        if (window.signalRConnection.state === signalR.HubConnectionState.Connected) {
            document.getElementById('connectionStatus').textContent = 'Connected';
            document.getElementById('connectionStatus').className = 'badge bg-success';
        }
    }
    
    function testConnection() {
        const status = document.getElementById('connectionStatus');
        logMessage('Testing connection...');
        
        if (window.signalRConnection && window.signalRConnection.state === signalR.HubConnectionState.Connected) {
            logMessage('✓ Connection is active!', 'success');
        } else {
            logMessage('✗ Connection is not active', 'danger');
        }
    }
    
    function sendTestNotification() {
        const message = document.getElementById('testMessage').value;
        const type = document.getElementById('testType').value;
        
        showToastNotification(message, type);
        logMessage(`Sent test notification: ${message} (${type})`, 'info');
    }
    
    function logMessage(message, type = 'primary') {
        const log = document.getElementById('messageLog');
        const time = new Date().toLocaleTimeString();
        const entry = document.createElement('div');
        entry.className = `alert alert-${type} py-2 mb-2`;
        entry.innerHTML = `<small>${time}</small> - ${message}`;
        log.appendChild(entry);
        log.scrollTop = log.scrollHeight;
    }
    
    // Listen to all SignalR events
    if (window.signalRConnection) {
        window.signalRConnection.on("ReceiveNotification", (notification) => {
            logMessage(`Received: ${notification.Message}`, 'info');
        });
        
        window.signalRConnection.on("BookingStatusChanged", (data) => {
            logMessage(`Booking ${data.BookingCode} status: ${data.Status}`, 'info');
        });
        
        window.signalRConnection.on("NewBookingCreated", (data) => {
            logMessage(`New booking: ${data.BookingCode}`, 'success');
        });
    }
</script>
}
```

---

## 📝 CHECKLIST

### Backend Setup
- [ ] ✅ NotificationHub created with connection management
- [ ] ✅ SignalR registered in Program.cs
- [ ] ✅ NotificationService implemented
- [ ] ✅ BookingService integrated with SignalR

### Client-Side Integration
- [ ] ✅ SignalR JavaScript client configured
- [ ] ✅ Connection handlers implemented
- [ ] ✅ Toast notifications working
- [ ] ✅ Notification bell added to navbar
- [ ] ✅ Real-time booking updates
- [ ] ✅ Admin notifications

### Testing
- [ ] ✅ Test page created
- [ ] ✅ Connection monitoring
- [ ] ✅ Message logging

---

## 🎯 KEY FEATURES IMPLEMENTED

✅ **Real-time Notifications** - Instant alerts to users and admins  
✅ **Booking Status Updates** - Live updates when booking status changes  
✅ **Admin Dashboard** - Real-time statistics updates  
✅ **Connection Management** - Automatic reconnection handling  
✅ **User Groups** - Separate channels for users and admins  
✅ **Toast Notifications** - Beautiful UI notifications with Bootstrap  

---

## 🚀 USAGE EXAMPLES

### Send Notification from Controller

```csharp
private readonly IHubContext<NotificationHub> _hubContext;

// In action method
await _hubContext.Clients
    .Group($"User_{userId}")
    .SendAsync("ReceiveNotification", new
    {
        Title = "Payment Successful",
        Message = "Your payment has been processed.",
        Type = "Success",
        Timestamp = DateTime.Now
    });
```

### Broadcast to All Admins

```csharp
await _hubContext.Clients
    .Group("AdminGroup")
    .SendAsync("NewBookingCreated", bookingData);
```

---

**Estimated Time:** 3-4 giờ  
**Difficulty:** ⭐⭐⭐⭐⭐ Very Hard

💡 **Tip:** Test SignalR connection trên multiple browsers để verify real-time updates!
