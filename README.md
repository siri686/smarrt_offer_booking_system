# Smart Offer Booking System

A full-stack web application for managing and booking promotional offers using React, ASP.NET Core Web API, and PostgreSQL.

---

# Features

## User Features
- View available offers
- Book offers online
- Responsive UI
- Offer details page

## Admin Features
- Admin dashboard
- Create offers
- View bookings
- Delete offers

## Backend Features
- REST APIs
- Swagger API documentation
- PostgreSQL database integration
- Entity Framework Core

---

# Tech Stack

## Frontend
- React
- TypeScript
- Tailwind CSS
- React Router DOM
- Axios

## Backend
- ASP.NET Core Web API
- Entity Framework Core
- Swagger

## Database
- PostgreSQL

---

# Project Structure

```bash
smart-offer-booking-system/
│
├── frontend/
│   └── offer-booking-frontend/
│
├── backend/
│   └── OfferBookingAPI/
│
└── README.md
```

---

# API Endpoints

## Offers
- GET `/api/Offer`
- POST `/api/Offer`
- DELETE `/api/Offer/{id}`

## Bookings
- GET `/api/Booking`
- POST `/api/Booking`

## Business
- GET `/api/Business`
- POST `/api/Business`

---

# Screenshots

## Home Page
(Add screenshot here)

## Offers Page
(Add screenshot here)

## Dashboard
(Add screenshot here)

## Bookings Page
(Add screenshot here)

## Swagger API
(Add screenshot here)

---

# Installation & Setup

## Clone Repository

```bash
git clone https://github.com/siri686/smarrt_offer_booking_system.git
```

---

# Backend Setup

## Navigate to backend

```bash
cd backend/OfferBookingAPI
```

## Install Packages

```bash
dotnet restore
```

## Run Migrations

```bash
dotnet ef database update
```

## Start Backend

```bash
dotnet run
```

Backend runs on:

```bash
http://localhost:5018
```

Swagger:

```bash
http://localhost:5018/swagger
```

---

# Frontend Setup

## Navigate to frontend

```bash
cd frontend/offer-booking-frontend
```

## Install Dependencies

```bash
npm install
```

## Start Frontend

```bash
npm run dev
```

Frontend runs on:

```bash
http://localhost:5173
```

---

# Database Configuration

Update PostgreSQL connection string inside:

```bash
backend/OfferBookingAPI/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=OfferBookingDB;Username=postgres;Password=yourpassword"
}
```

---

# Future Improvements

- Authentication & Authorization
- JWT Security
- Payment Integration
- Real-time booking updates
- Email notifications
- Deployment

---

# Author

K Siri

GitHub:
https://github.com/siri686

---

# Project Status

Completed ✅
