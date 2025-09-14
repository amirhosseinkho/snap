ER Design (Core)

Entities
- Users (UserId PK)
  - Email (unique), Phone (unique), PasswordHash, PasswordSalt
  - Role: Admin/Rider/Driver
  - CreatedAt, LastLoginAt

- RiderProfiles (RiderId PK, FK Users)
  - DefaultPaymentMethod, RatingAverage

- DriverProfiles (DriverId PK, FK Users)
  - NationalId, LicenseNumber, OnlineStatus, RatingAverage
  - CurrentVehicleId (FK Vehicles, nullable)

- Vehicles (VehicleId PK)
  - DriverId (FK DriverProfiles), PlateNumber (unique), Brand, Model, Color, Type

- DriverLocations (DriverId PK/FK)
  - Lat, Lng, UpdatedAt

- Trips (TripId PK)
  - RiderId (FK Users), DriverId (FK Users, nullable until assigned)
  - Status: Requested/Assigned/Accepted/Started/Completed/Canceled
  - PickupLat/Lng/Address, DropoffLat/Lng/Address
  - DistanceKm, EstimatedPrice, FinalPrice
  - RequestedAt, AcceptedAt, StartedAt, CompletedAt, CanceledAt
  - PromoCodeId (nullable)

- TripWaypoints (TripWaypointId PK)
  - TripId (FK), Seq, Lat, Lng

- Payments (PaymentId PK)
  - TripId (FK), Amount, Currency, Status: Pending/Paid/Failed, Method

- Wallets (WalletId PK)
  - UserId (FK, unique), Balance

- WalletTransactions (TransactionId PK)
  - WalletId (FK), Type: Credit/Debit, Amount, Currency, Reference, CreatedAt

- Ratings (RatingId PK)
  - TripId (FK), FromUserId (FK), ToUserId (FK), Score (1-5), Comment, CreatedAt

- PromoCodes (PromoCodeId PK)
  - Code (unique), DiscountType, DiscountValue, MaxUses, ExpiresAt

Indexes
- Users(Email), Users(Phone)
- Trips(RiderId, RequestedAt DESC), Trips(DriverId, Status)
- DriverLocations(UpdatedAt DESC), include Lat/Lng
- Payments(TripId), Wallets(UserId unique)

Notes
- Enforce FK constraints and cascade behaviors thoughtfully (soft deletes recommended for production).
- Consider temporal tables for Trips and Payments history if required.

