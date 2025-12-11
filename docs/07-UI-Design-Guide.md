# 7️⃣ UI DESIGN GUIDE & COMPONENTS

## 📋 Mục Lục
- [Design System Overview](#design-system-overview)
- [Color Palette](#color-palette)
- [Typography](#typography)
- [Component Library](#component-library)
- [Icons & Images](#icons--images)
- [Responsive Design](#responsive-design)
- [Animations](#animations)

---

## 🎨 DESIGN SYSTEM OVERVIEW

### Design Principles

✅ **Clean & Modern** - Minimalist interface với focus vào content  
✅ **Professional** - Business-ready appearance cho car rental service  
✅ **User-Friendly** - Intuitive navigation và clear call-to-actions  
✅ **Responsive** - Mobile-first design approach  
✅ **Accessible** - WCAG 2.1 compliant color contrast  

### Technology Stack

- **CSS Framework:** Bootstrap 5.3.0
- **Icons:** Font Awesome 6.4.0
- **Fonts:** Google Fonts (Inter, Poppins)
- **Animations:** CSS Transitions & Keyframes
- **Charts:** Chart.js 4.0 (for Dashboard)

---

## 🎨 COLOR PALETTE

### Primary Colors

```css
:root {
    /* Primary Blue - Main brand color */
    --primary-main: #2563eb;      /* Blue 600 */
    --primary-light: #3b82f6;     /* Blue 500 */
    --primary-dark: #1e40af;      /* Blue 700 */
    --primary-50: #eff6ff;
    --primary-100: #dbeafe;
    
    /* Secondary Green - Success states */
    --secondary-main: #10b981;    /* Green 500 */
    --secondary-light: #34d399;   /* Green 400 */
    --secondary-dark: #059669;    /* Green 600 */
    --secondary-50: #ecfdf5;
    --secondary-100: #d1fae5;
}
```

### Semantic Colors

```css
:root {
    /* Status Colors */
    --success: #10b981;           /* Green */
    --warning: #f59e0b;           /* Amber */
    --danger: #ef4444;            /* Red */
    --info: #3b82f6;              /* Blue */
    
    /* Neutral Colors */
    --gray-50: #f9fafb;
    --gray-100: #f3f4f6;
    --gray-200: #e5e7eb;
    --gray-300: #d1d5db;
    --gray-400: #9ca3af;
    --gray-500: #6b7280;
    --gray-600: #4b5563;
    --gray-700: #374151;
    --gray-800: #1f2937;
    --gray-900: #111827;
    
    /* Background Colors */
    --bg-light: #f9fafb;
    --bg-white: #ffffff;
    --bg-dark: #111827;
    
    /* Text Colors */
    --text-primary: #1f2937;
    --text-secondary: #6b7280;
    --text-muted: #9ca3af;
    --text-white: #ffffff;
}
```

### Color Usage Guidelines

**Primary Blue (#2563eb)**
- Main navigation bar
- Primary buttons & CTA
- Links & interactive elements
- Active states

**Secondary Green (#10b981)**
- Success messages
- "Available" status badges
- Positive actions (Confirm, Complete)
- Revenue indicators

**Warning Amber (#f59e0b)**
- Pending status
- Important notices
- Required fields

**Danger Red (#ef4444)**
- Error messages
- Delete actions
- Maintenance status
- Cancelled bookings

### Color Combinations

```css
/* Card with Primary Gradient */
.gradient-primary {
    background: linear-gradient(135deg, #2563eb 0%, #1e40af 100%);
}

/* Card with Secondary Gradient */
.gradient-secondary {
    background: linear-gradient(135deg, #10b981 0%, #059669 100%);
}

/* Card with Danger Gradient */
.gradient-danger {
    background: linear-gradient(135deg, #ef4444 0%, #dc2626 100%);
}

/* Card with Warning Gradient */
.gradient-warning {
    background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
}
```

---

## ✍️ TYPOGRAPHY

### Font Families

```css
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&family=Poppins:wght@400;500;600;700;800&display=swap');

:root {
    /* Font Families */
    --font-body: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    --font-heading: 'Poppins', 'Inter', sans-serif;
    --font-mono: 'Courier New', monospace;
}

body {
    font-family: var(--font-body);
    font-size: 16px;
    line-height: 1.6;
    color: var(--text-primary);
}

h1, h2, h3, h4, h5, h6 {
    font-family: var(--font-heading);
    font-weight: 600;
    line-height: 1.2;
    color: var(--text-primary);
}
```

### Font Scale

```css
/* Heading Sizes */
.display-1 { font-size: 6rem; font-weight: 800; }     /* 96px */
.display-2 { font-size: 5.5rem; font-weight: 800; }   /* 88px */
.display-3 { font-size: 4.5rem; font-weight: 800; }   /* 72px */
.display-4 { font-size: 3.5rem; font-weight: 700; }   /* 56px */
.display-5 { font-size: 3rem; font-weight: 700; }     /* 48px */
.display-6 { font-size: 2.5rem; font-weight: 700; }   /* 40px */

h1 { font-size: 2.5rem; }    /* 40px */
h2 { font-size: 2rem; }      /* 32px */
h3 { font-size: 1.75rem; }   /* 28px */
h4 { font-size: 1.5rem; }    /* 24px */
h5 { font-size: 1.25rem; }   /* 20px */
h6 { font-size: 1rem; }      /* 16px */

/* Body Text */
.text-lg { font-size: 1.125rem; }    /* 18px */
.text-base { font-size: 1rem; }      /* 16px */
.text-sm { font-size: 0.875rem; }    /* 14px */
.text-xs { font-size: 0.75rem; }     /* 12px */

/* Font Weights */
.fw-light { font-weight: 300; }
.fw-normal { font-weight: 400; }
.fw-medium { font-weight: 500; }
.fw-semibold { font-weight: 600; }
.fw-bold { font-weight: 700; }
.fw-extrabold { font-weight: 800; }
```

### Text Utilities

```css
/* Text Colors */
.text-primary { color: var(--primary-main); }
.text-secondary { color: var(--secondary-main); }
.text-muted { color: var(--text-muted); }
.text-success { color: var(--success); }
.text-warning { color: var(--warning); }
.text-danger { color: var(--danger); }

/* Line Height */
.leading-tight { line-height: 1.25; }
.leading-normal { line-height: 1.5; }
.leading-relaxed { line-height: 1.75; }
.leading-loose { line-height: 2; }

/* Letter Spacing */
.tracking-tight { letter-spacing: -0.025em; }
.tracking-normal { letter-spacing: 0; }
.tracking-wide { letter-spacing: 0.025em; }
.tracking-wider { letter-spacing: 0.05em; }
```

---

## 🧩 COMPONENT LIBRARY

### Buttons

```html
<!-- Primary Button -->
<button class="btn btn-primary">
    <i class="fas fa-search me-2"></i>Search Cars
</button>

<!-- Secondary Button -->
<button class="btn btn-secondary">
    <i class="fas fa-check me-2"></i>Confirm
</button>

<!-- Outline Button -->
<button class="btn btn-outline-primary">
    View Details
</button>

<!-- Icon Button -->
<button class="btn btn-icon btn-primary">
    <i class="fas fa-plus"></i>
</button>

<!-- Button Sizes -->
<button class="btn btn-primary btn-sm">Small</button>
<button class="btn btn-primary">Medium</button>
<button class="btn btn-primary btn-lg">Large</button>
```

**Button CSS:**

```css
.btn {
    padding: 0.625rem 1.5rem;
    font-weight: 500;
    font-size: 1rem;
    border-radius: 0.5rem;
    border: none;
    transition: all 0.3s ease;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
}

.btn-primary {
    background-color: var(--primary-main);
    color: white;
}

.btn-primary:hover {
    background-color: var(--primary-dark);
    transform: translateY(-2px);
    box-shadow: 0 4px 12px rgba(37, 99, 235, 0.4);
}

.btn-secondary {
    background-color: var(--secondary-main);
    color: white;
}

.btn-secondary:hover {
    background-color: var(--secondary-dark);
    transform: translateY(-2px);
    box-shadow: 0 4px 12px rgba(16, 185, 129, 0.4);
}

.btn-outline-primary {
    background-color: transparent;
    border: 2px solid var(--primary-main);
    color: var(--primary-main);
}

.btn-outline-primary:hover {
    background-color: var(--primary-main);
    color: white;
}

.btn-icon {
    width: 40px;
    height: 40px;
    padding: 0;
    border-radius: 50%;
}

.btn-sm {
    padding: 0.375rem 1rem;
    font-size: 0.875rem;
}

.btn-lg {
    padding: 0.875rem 2rem;
    font-size: 1.125rem;
}
```

### Cards

```html
<!-- Basic Card -->
<div class="card shadow-sm">
    <div class="card-body">
        <h5 class="card-title">Card Title</h5>
        <p class="card-text">Card content goes here.</p>
    </div>
</div>

<!-- Car Card -->
<div class="card car-card shadow-sm">
    <div class="position-relative">
        <img src="car-image.jpg" class="car-card-image" alt="Car">
        <span class="car-card-badge">SUV</span>
    </div>
    <div class="card-body">
        <h5 class="card-title fw-bold">Toyota Fortuner</h5>
        <p class="text-muted small mb-3">2024</p>
        
        <div class="car-features mb-3">
            <span class="feature-item">
                <i class="fas fa-users"></i> 7 seats
            </span>
            <span class="feature-item">
                <i class="fas fa-cog"></i> Automatic
            </span>
        </div>

        <div class="d-flex justify-content-between align-items-center">
            <div>
                <span class="price-tag">1,200,000 VND</span>
                <p class="text-muted small mb-0">/day</p>
            </div>
            <a href="#" class="btn btn-primary">View Details</a>
        </div>
    </div>
</div>

<!-- Stat Card -->
<div class="card stat-card text-white">
    <div class="card-body">
        <div class="d-flex align-items-center mb-3">
            <i class="fas fa-car fa-2x me-3"></i>
            <div>
                <p class="stat-label mb-0">Total Cars</p>
                <h2 class="stat-value mb-0">150</h2>
            </div>
        </div>
    </div>
</div>
```

**Card CSS:**

```css
.card {
    border: none;
    border-radius: 1rem;
    overflow: hidden;
    transition: all 0.3s ease;
}

.card:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 25px rgba(0,0,0,0.1);
}

.shadow-sm {
    box-shadow: 0 2px 8px rgba(0,0,0,0.08);
}

.shadow {
    box-shadow: 0 4px 16px rgba(0,0,0,0.1);
}

.shadow-lg {
    box-shadow: 0 8px 24px rgba(0,0,0,0.15);
}

/* Car Card */
.car-card-image {
    width: 100%;
    height: 220px;
    object-fit: cover;
}

.car-card-badge {
    position: absolute;
    top: 1rem;
    right: 1rem;
    background: var(--primary-main);
    color: white;
    padding: 0.25rem 0.75rem;
    border-radius: 2rem;
    font-size: 0.875rem;
    font-weight: 600;
}

.car-features {
    display: flex;
    gap: 1rem;
    flex-wrap: wrap;
}

.feature-item {
    display: flex;
    align-items: center;
    gap: 0.5rem;
    color: var(--text-secondary);
    font-size: 0.875rem;
}

.price-tag {
    font-size: 1.75rem;
    font-weight: 700;
    color: var(--primary-main);
}

/* Stat Card */
.stat-card {
    background: linear-gradient(135deg, var(--primary-main) 0%, var(--primary-dark) 100%);
    padding: 2rem;
    border-radius: 1rem;
}

.stat-value {
    font-size: 2.5rem;
    font-weight: 700;
}

.stat-label {
    font-size: 0.875rem;
    opacity: 0.9;
}
```

### Badges & Status

```html
<!-- Status Badges -->
<span class="status-badge status-available">Available</span>
<span class="status-badge status-rented">Rented</span>
<span class="status-badge status-maintenance">Maintenance</span>

<!-- Booking Status -->
<span class="status-badge status-pending">Pending</span>
<span class="status-badge status-confirmed">Confirmed</span>
<span class="status-badge status-completed">Completed</span>
<span class="status-badge status-cancelled">Cancelled</span>

<!-- Bootstrap Badges -->
<span class="badge bg-primary">Primary</span>
<span class="badge bg-success">Success</span>
<span class="badge bg-warning">Warning</span>
<span class="badge bg-danger">Danger</span>
```

**Badge CSS:**

```css
.status-badge {
    display: inline-block;
    padding: 0.375rem 0.75rem;
    border-radius: 1rem;
    font-size: 0.875rem;
    font-weight: 500;
    text-align: center;
}

/* Car Status */
.status-available {
    background-color: var(--secondary-100);
    color: var(--secondary-dark);
}

.status-rented {
    background-color: #fef3c7;
    color: #92400e;
}

.status-maintenance {
    background-color: #fee2e2;
    color: #991b1b;
}

/* Booking Status */
.status-pending {
    background-color: var(--primary-100);
    color: var(--primary-dark);
}

.status-confirmed {
    background-color: var(--secondary-100);
    color: var(--secondary-dark);
}

.status-completed {
    background-color: #e0e7ff;
    color: #3730a3;
}

.status-cancelled {
    background-color: #fee2e2;
    color: #991b1b;
}
```

### Forms

```html
<!-- Login Form -->
<form class="form-modern">
    <div class="mb-3">
        <label for="email" class="form-label fw-semibold">Email Address</label>
        <div class="input-group input-group-modern">
            <span class="input-group-text">
                <i class="fas fa-envelope"></i>
            </span>
            <input type="email" class="form-control" id="email" placeholder="your@email.com">
        </div>
        <span class="text-danger small">Error message here</span>
    </div>

    <div class="mb-3">
        <label for="password" class="form-label fw-semibold">Password</label>
        <div class="input-group input-group-modern">
            <span class="input-group-text">
                <i class="fas fa-lock"></i>
            </span>
            <input type="password" class="form-control" id="password" placeholder="••••••••">
        </div>
    </div>

    <div class="mb-3 form-check">
        <input type="checkbox" class="form-check-input" id="remember">
        <label class="form-check-label" for="remember">Remember me</label>
    </div>

    <button type="submit" class="btn btn-primary w-100">
        <i class="fas fa-sign-in-alt me-2"></i>Sign In
    </button>
</form>
```

**Form CSS:**

```css
.form-control,
.form-select {
    padding: 0.75rem 1rem;
    border: 1px solid var(--gray-300);
    border-radius: 0.5rem;
    font-size: 1rem;
    transition: all 0.3s ease;
}

.form-control:focus,
.form-select:focus {
    border-color: var(--primary-main);
    box-shadow: 0 0 0 0.2rem rgba(37, 99, 235, 0.25);
    outline: none;
}

.form-label {
    margin-bottom: 0.5rem;
    font-weight: 500;
    color: var(--text-primary);
}

.input-group-text {
    background-color: var(--gray-100);
    border: 1px solid var(--gray-300);
    color: var(--text-secondary);
}

.form-check-input:checked {
    background-color: var(--primary-main);
    border-color: var(--primary-main);
}
```

### Tables

```html
<!-- Modern Table -->
<div class="table-responsive">
    <table class="table table-modern">
        <thead>
            <tr>
                <th>Booking Code</th>
                <th>Car</th>
                <th>Dates</th>
                <th>Total</th>
                <th>Status</th>
                <th>Actions</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td class="fw-semibold">#BK-2024-001</td>
                <td>
                    <div class="d-flex align-items-center">
                        <img src="car-thumb.jpg" class="table-thumb me-2" alt="Car">
                        <span>Toyota Camry</span>
                    </div>
                </td>
                <td>Dec 10 - Dec 15</td>
                <td class="fw-bold text-primary">5,000,000 VND</td>
                <td>
                    <span class="status-badge status-confirmed">Confirmed</span>
                </td>
                <td>
                    <button class="btn btn-sm btn-primary">
                        <i class="fas fa-eye"></i>
                    </button>
                </td>
            </tr>
        </tbody>
    </table>
</div>
```

**Table CSS:**

```css
.table-modern {
    border-collapse: separate;
    border-spacing: 0;
}

.table-modern thead {
    background-color: var(--gray-100);
}

.table-modern thead th {
    padding: 1rem;
    font-weight: 600;
    color: var(--text-primary);
    border-bottom: 2px solid var(--gray-300);
}

.table-modern tbody tr {
    transition: all 0.3s ease;
}

.table-modern tbody tr:hover {
    background-color: var(--gray-50);
}

.table-modern tbody td {
    padding: 1rem;
    vertical-align: middle;
    border-bottom: 1px solid var(--gray-200);
}

.table-thumb {
    width: 50px;
    height: 35px;
    object-fit: cover;
    border-radius: 0.375rem;
}
```

### Alerts & Toasts

```html
<!-- Alert Messages -->
<div class="alert alert-success alert-dismissible fade show" role="alert">
    <i class="fas fa-check-circle me-2"></i>
    <strong>Success!</strong> Your booking has been confirmed.
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
</div>

<div class="alert alert-warning alert-dismissible fade show" role="alert">
    <i class="fas fa-exclamation-triangle me-2"></i>
    <strong>Warning!</strong> Please verify your payment details.
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
</div>

<!-- Toast Notification (created via JavaScript) -->
<div class="toast-container position-fixed top-0 end-0 p-3">
    <div class="toast align-items-center text-white bg-success border-0" role="alert">
        <div class="d-flex">
            <div class="toast-body">
                <i class="fas fa-check-circle me-2"></i>Booking created successfully!
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" 
                    data-bs-dismiss="toast"></button>
        </div>
    </div>
</div>
```

### Modals

```html
<!-- Confirmation Modal -->
<div class="modal fade" id="confirmModal" tabindex="-1">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header border-0">
                <h5 class="modal-title fw-bold">Confirm Booking</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                <div class="text-center mb-4">
                    <i class="fas fa-question-circle fa-4x text-warning mb-3"></i>
                    <p class="lead">Are you sure you want to confirm this booking?</p>
                </div>
                
                <div class="booking-summary p-3 bg-light rounded">
                    <div class="d-flex justify-content-between mb-2">
                        <span>Car:</span>
                        <span class="fw-semibold">Toyota Camry</span>
                    </div>
                    <div class="d-flex justify-content-between mb-2">
                        <span>Duration:</span>
                        <span class="fw-semibold">5 days</span>
                    </div>
                    <hr>
                    <div class="d-flex justify-content-between">
                        <span class="fw-bold">Total:</span>
                        <span class="fw-bold text-primary">5,000,000 VND</span>
                    </div>
                </div>
            </div>
            <div class="modal-footer border-0">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                    Cancel
                </button>
                <button type="button" class="btn btn-primary">
                    <i class="fas fa-check me-2"></i>Confirm
                </button>
            </div>
        </div>
    </div>
</div>
```

---

## 🖼️ ICONS & IMAGES

### Icon Usage (Font Awesome)

```html
<!-- Navigation Icons -->
<i class="fas fa-home"></i> Home
<i class="fas fa-car"></i> Cars
<i class="fas fa-calendar-check"></i> Bookings
<i class="fas fa-chart-line"></i> Dashboard

<!-- Action Icons -->
<i class="fas fa-search"></i> Search
<i class="fas fa-filter"></i> Filter
<i class="fas fa-edit"></i> Edit
<i class="fas fa-trash"></i> Delete
<i class="fas fa-plus"></i> Add
<i class="fas fa-download"></i> Download

<!-- Status Icons -->
<i class="fas fa-check-circle"></i> Success
<i class="fas fa-exclamation-circle"></i> Warning
<i class="fas fa-times-circle"></i> Error
<i class="fas fa-info-circle"></i> Info

<!-- Car Features -->
<i class="fas fa-users"></i> Seating
<i class="fas fa-cog"></i> Transmission
<i class="fas fa-gas-pump"></i> Fuel
<i class="fas fa-tachometer-alt"></i> Mileage
```

### Image Guidelines

**Placeholder Images:**
- Car images: 800x600px (4:3 ratio)
- Thumbnails: 200x150px
- User avatars: 100x100px (square)
- Hero images: 1920x1080px (16:9 ratio)

**Image Sources:**
- Unsplash: https://unsplash.com/s/photos/car
- Pexels: https://www.pexels.com/search/luxury-car/
- Placeholder: https://via.placeholder.com/800x600

```html
<!-- Responsive Image -->
<img src="/images/car.jpg" 
     srcset="/images/car-400.jpg 400w,
             /images/car-800.jpg 800w,
             /images/car-1200.jpg 1200w"
     sizes="(max-width: 600px) 400px,
            (max-width: 1200px) 800px,
            1200px"
     alt="Car"
     class="img-fluid">
```

---

## 📱 RESPONSIVE DESIGN

### Breakpoints

```css
/* Bootstrap 5 Breakpoints */
/* xs: <576px (mobile) */
/* sm: ≥576px (mobile landscape) */
/* md: ≥768px (tablet) */
/* lg: ≥992px (desktop) */
/* xl: ≥1200px (large desktop) */
/* xxl: ≥1400px (extra large) */

/* Custom Media Queries */
@media (max-width: 576px) {
    /* Mobile styles */
    .car-card-image {
        height: 180px;
    }
    
    .price-tag {
        font-size: 1.5rem;
    }
    
    .stat-value {
        font-size: 2rem;
    }
}

@media (max-width: 768px) {
    /* Tablet styles */
    .navbar-brand {
        font-size: 1.25rem;
    }
    
    .display-3 {
        font-size: 3rem;
    }
}

@media (min-width: 992px) {
    /* Desktop styles */
    .container {
        max-width: 960px;
    }
}
```

### Mobile-First Approach

```css
/* Base styles (mobile) */
.hero-section {
    padding: 2rem 0;
}

.hero-section h1 {
    font-size: 2rem;
}

/* Tablet and up */
@media (min-width: 768px) {
    .hero-section {
        padding: 4rem 0;
    }
    
    .hero-section h1 {
        font-size: 3rem;
    }
}

/* Desktop and up */
@media (min-width: 992px) {
    .hero-section {
        padding: 6rem 0;
    }
    
    .hero-section h1 {
        font-size: 4rem;
    }
}
```

---

## ✨ ANIMATIONS

### Transition Effects

```css
/* Smooth transitions */
.smooth-transition {
    transition: all 0.3s ease;
}

/* Hover effects */
.hover-lift:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 25px rgba(0,0,0,0.15);
}

.hover-scale:hover {
    transform: scale(1.05);
}

.hover-glow:hover {
    box-shadow: 0 0 20px rgba(37, 99, 235, 0.5);
}
```

### Keyframe Animations

```css
/* Fade In */
@keyframes fadeIn {
    from {
        opacity: 0;
        transform: translateY(20px);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.fade-in {
    animation: fadeIn 0.5s ease-in;
}

/* Slide In */
@keyframes slideInLeft {
    from {
        opacity: 0;
        transform: translateX(-50px);
    }
    to {
        opacity: 1;
        transform: translateX(0);
    }
}

.slide-in-left {
    animation: slideInLeft 0.5s ease-out;
}

/* Pulse */
@keyframes pulse {
    0%, 100% {
        transform: scale(1);
    }
    50% {
        transform: scale(1.05);
    }
}

.pulse {
    animation: pulse 2s infinite;
}

/* Spin (for loading) */
@keyframes spin {
    from {
        transform: rotate(0deg);
    }
    to {
        transform: rotate(360deg);
    }
}

.spin {
    animation: spin 1s linear infinite;
}
```

### Loading Spinners

```html
<!-- Bootstrap Spinner -->
<div class="spinner-border text-primary" role="status">
    <span class="visually-hidden">Loading...</span>
</div>

<!-- Custom Spinner -->
<div class="custom-spinner">
    <i class="fas fa-circle-notch fa-spin fa-3x text-primary"></i>
</div>
```

---

## 📝 COMPLETE CSS FILE

**File:** `src/CarRentalSystem.Web/wwwroot/css/site.css` (Enhanced Version)

```css
/* Import Google Fonts */
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&family=Poppins:wght@400;500;600;700;800&display=swap');

/* ===== CSS VARIABLES ===== */
:root {
    /* Colors */
    --primary-main: #2563eb;
    --primary-light: #3b82f6;
    --primary-dark: #1e40af;
    --secondary-main: #10b981;
    --secondary-dark: #059669;
    --danger: #ef4444;
    --warning: #f59e0b;
    --success: #10b981;
    --info: #3b82f6;
    
    /* Grays */
    --gray-50: #f9fafb;
    --gray-100: #f3f4f6;
    --gray-200: #e5e7eb;
    --gray-300: #d1d5db;
    --gray-500: #6b7280;
    --gray-700: #374151;
    --gray-900: #111827;
    
    /* Text */
    --text-primary: #1f2937;
    --text-secondary: #6b7280;
    --text-muted: #9ca3af;
    
    /* Fonts */
    --font-body: 'Inter', sans-serif;
    --font-heading: 'Poppins', sans-serif;
    
    /* Spacing */
    --spacing-xs: 0.25rem;
    --spacing-sm: 0.5rem;
    --spacing-md: 1rem;
    --spacing-lg: 1.5rem;
    --spacing-xl: 2rem;
    
    /* Border Radius */
    --radius-sm: 0.375rem;
    --radius-md: 0.5rem;
    --radius-lg: 1rem;
    --radius-full: 9999px;
    
    /* Shadows */
    --shadow-sm: 0 2px 8px rgba(0,0,0,0.08);
    --shadow-md: 0 4px 16px rgba(0,0,0,0.1);
    --shadow-lg: 0 8px 24px rgba(0,0,0,0.15);
}

/* ===== GLOBAL STYLES ===== */
* {
    box-sizing: border-box;
}

body {
    font-family: var(--font-body);
    font-size: 16px;
    line-height: 1.6;
    color: var(--text-primary);
    background-color: var(--gray-50);
}

h1, h2, h3, h4, h5, h6 {
    font-family: var(--font-heading);
    font-weight: 600;
    line-height: 1.2;
    color: var(--text-primary);
}

a {
    text-decoration: none;
    color: var(--primary-main);
    transition: color 0.3s ease;
}

a:hover {
    color: var(--primary-dark);
}

/* ===== LAYOUT ===== */
.container {
    max-width: 1200px;
    margin: 0 auto;
    padding: 0 var(--spacing-md);
}

/* ===== NAVBAR ===== */
.navbar {
    padding: var(--spacing-md) 0;
    box-shadow: var(--shadow-sm);
}

.navbar-brand {
    font-family: var(--font-heading);
    font-size: 1.5rem;
    font-weight: 700;
}

.nav-link {
    font-weight: 500;
    transition: all 0.3s ease;
    padding: 0.5rem 1rem;
}

.nav-link:hover {
    transform: translateY(-2px);
}

/* Continued in actual implementation... */
```

---

## 📝 CHECKLIST

### Design System
- [ ] ✅ Color palette defined với primary/secondary colors
- [ ] ✅ Typography system với Inter & Poppins fonts
- [ ] ✅ CSS variables cho consistent theming

### Components
- [ ] ✅ Button styles (primary, secondary, outline, icon)
- [ ] ✅ Card components (basic, car card, stat card)
- [ ] ✅ Status badges cho car & booking status
- [ ] ✅ Form controls với modern styling
- [ ] ✅ Tables với hover effects
- [ ] ✅ Alerts & toast notifications
- [ ] ✅ Modals với centered design

### Responsive & Animation
- [ ] ✅ Mobile-first responsive breakpoints
- [ ] ✅ Smooth transitions & hover effects
- [ ] ✅ Keyframe animations (fadeIn, slideIn, pulse)
- [ ] ✅ Loading spinners

---

## 🎯 DESIGN PRINCIPLES SUMMARY

✅ **Consistency** - Sử dụng design tokens (CSS variables)  
✅ **Accessibility** - WCAG compliant color contrast ratios  
✅ **Performance** - Optimized CSS với minimal selectors  
✅ **Scalability** - Component-based architecture  
✅ **Maintainability** - Organized CSS với clear naming conventions  

---

**Estimated Time:** 4-5 giờ  
**Difficulty:** ⭐⭐⭐ Medium

💡 **Tip:** Tạo style guide page để showcase tất cả components cho team members!
