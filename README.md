> Persian version: [README.fa.md](README.fa.md)

# Ride-hailing system (Snapp-style clone): .NET + HTML/CSS/JS

## Summary

- A complete project with rider, driver and admin modules, focusing on careful database design, queries, and how the API works.
- Back end: ASP.NET Core (.NET 8) Minimal APIs with Entity Framework Core (SQL Server).
- Front end: static HTML/CSS/JS (fetch API) with a clean, responsive, user-friendly design.
- Admin: a management page with login, table browsing, and CRUD on the main entities.

## Running locally

1. Prerequisites: .NET 8 SDK and SQL Server (LocalDB or a regular instance).
2. Set the connection string and the JWT settings in `src/RideShare.Api/appsettings.json`.
3. Run:
   - `dotnet restore`
   - `dotnet run --project src/RideShare.Api`
4. Open `http://localhost:5000` (or the port shown in the output).

- Initial admin (seed): email `admin@example.com`, password `Admin@123`. Change it as soon as possible.

## Project structure

- `src/RideShare.Api/Program.cs`: service configuration, JWT, static files, and endpoint mapping
- Domain model:
  - `src/RideShare.Api/Domain/Entities/*.cs`: `User`, `RiderProfile`, `DriverProfile`, `Vehicle`, `DriverLocation`, `Trip`, `TripWaypoint`, `Payment`, `Wallet`, `WalletTransaction`, `Rating`, `PromoCode`
  - `src/RideShare.Api/Domain/Enums/*.cs`: `UserRole`, `TripStatus`, `PaymentStatus`, `VehicleType`, `WalletTransactionType`, `DiscountType`
- Infrastructure:
  - `src/RideShare.Api/Infrastructure/Data/AppDbContext.cs`: DbSets, keys, relationships, indexes and field precision
  - `src/RideShare.Api/Infrastructure/Data/DbInitializer.cs`: initial seed (admin user)
- Application services:
  - `AuthService`: password hashing/verification (PBKDF2) and JWT issuing
  - `PricingService`: Haversine distance and price calculation (base + per km + surge)
  - `MatchingService`: finds the nearest online driver to the current location
  - `PaymentService`: records payments and updates a trip's payment status
- API endpoints:
  - `src/RideShare.Api/API/AuthEndpoints.cs`: sign-up, login, user profile
  - `src/RideShare.Api/API/RiderEndpoints.cs`: request/cancel a trip, list the rider's trips
  - `src/RideShare.Api/API/DriverEndpoints.cs`: online/offline, location updates, accept/start/complete a trip
  - `src/RideShare.Api/API/AdminEndpoints.cs`: table browsing and generic CRUD for the admin page
  - `src/RideShare.Api/API/CommonEndpoints.cs`: shared endpoints (trip details)
- Front end:
  - `src/RideShare.Api/wwwroot/index.html`: home page
  - `src/RideShare.Api/wwwroot/rider.html`: rider panel (sample UI)
  - `src/RideShare.Api/wwwroot/driver.html`: driver panel
  - `src/RideShare.Api/wwwroot/admin.html`: admin panel (CRUD)
  - `src/RideShare.Api/wwwroot/css/styles.css`, `src/RideShare.Api/wwwroot/js/app.js`
- Documentation:
  - `docs/ARCHITECTURE.md`, `docs/ERD.md`
- SQL scripts:
  - `database/sqlserver/01_schema.sql`, `02_indexes.sql`, `03_seed.sql`

## Database design

- Normalization: tables are in third normal form (3NF), with clear keys and relationships and no redundant data.
- `Users`: unique email and phone, role (Admin/Rider/Driver), password hash and salt, creation and last-login dates.
- `RiderProfiles` and `DriverProfiles`: one-to-one with `User` (the primary key is also the foreign key). Drivers have `IsOnline`, `NationalId`, `LicenseNumber` and `CurrentVehicleId`.
- `Vehicles`: a driver can have several vehicles; `PlateNumber` is unique; `VehicleType` categorizes the services.
- `DriverLocations`: the driver's latest position (lat/lng + `UpdatedAt`), keyed by `DriverId` for fast updates.
- `Trips`: trip status (Requested/Assigned/Accepted/Started/Completed/Canceled), origin and destination coordinates, estimated and final price, timestamps, and `PromoCodeId`.
- `TripWaypoints`: multi-stop routes, with a unique index on `(TripId, Seq)`.
- `Payments`: one payment per trip; `decimal(18,2)` for `Amount`; payment status.
- `Wallets` / `WalletTransactions`: one wallet per user (unique `UserId`) plus credit/debit transactions.
- `Ratings`: two-way ratings linked to a trip and to users (`FromUserId`/`ToUserId`).
- `PromoCodes`: discount codes (amount or percentage) with usage limits and expiry dates.

### Relationships and delete behavior

- The key tables have foreign keys with `Cascade`, `Restrict` and `SetNull` behavior:
  - deleting a `User` deletes the rider/driver profile and the wallet (`Cascade`)
  - `Trip` → rider/driver: `Restrict` (keeps the history)
  - `DriverProfile` → current vehicle: `SetNull` (if the vehicle is deleted)
- Precision and indexes are set deliberately:
  - prices and amounts: `decimal(18,2)`
  - indexes: `Users(Email)`, `Users(Phone)`, `Trips(RiderId, RequestedAt DESC)`, `Trips(DriverId, Status)`, `DriverLocations(UpdatedAt)`, `WalletTransactions(WalletId, CreatedAt)`

## Queries and access patterns (SQL and EF)

- A rider's latest trips (paged):
  - SQL: `SELECT TOP 50 * FROM Trips WHERE RiderId=@id ORDER BY RequestedAt DESC`
  - EF: `db.Trips.Where(t => t.RiderId == id).OrderByDescending(t => t.RequestedAt).Take(50)`
- A driver's assigned trips (for the queue):
  - SQL: `SELECT * FROM Trips WHERE DriverId=@id AND Status IN (2,3) ORDER BY RequestedAt`
  - EF: `db.Trips.Where(t => t.DriverId==id && (t.Status==Assigned || t.Status==Accepted)).OrderBy(t=>t.RequestedAt)`
- Nearest online driver (Haversine in the application):
  - current approach: load the online drivers with their positions and pick the closest one in the application (`MatchingService`).
  - scaling: use SQL Server's `geography` type with a spatial index for nearest-point queries (planned for a later version).
- Wallet transactions in time order:
  - SQL: `SELECT * FROM WalletTransactions WHERE WalletId=@id ORDER BY CreatedAt DESC OFFSET @off ROWS FETCH NEXT @ps ROWS ONLY`
- Trip and revenue reports:
  - SQL: `SELECT DriverId, COUNT(*) Trips, SUM(ISNULL(FinalPrice, EstimatedPrice)) Revenue FROM Trips WHERE CompletedAt BETWEEN @s AND @e GROUP BY DriverId`

## How the API works

- Authentication: JWT bearer tokens with roles (Admin/Rider/Driver). Header: `Authorization: Bearer <token>`
- Token lifetime: 7 days (configurable in `AuthService`).
- Sign-up (`/api/auth/register`):
  - Rider: body `{ email, phone, password, role: 2 }`
  - Driver: body `{ email, phone, password, role: 3, nationalId, licenseNumber, vehiclePlate? ... }`
- Login (`/api/auth/login`): `{ email, password }` → response `{ token, role, userId }`
- Rider:
  - GET `/api/rider/trips` (Rider): latest trips
  - POST `/api/rider/request-trip` (Rider): create a trip and try to assign a nearby driver
  - POST `/api/rider/cancel-trip/{tripId}` (Rider): cancel before the trip starts
- Driver:
  - POST `/api/driver/online` (Driver): switch between online and offline
  - POST `/api/driver/location` (Driver): update lat/lng
  - GET `/api/driver/assigned-trips` (Driver): trips waiting for acceptance or already accepted
  - POST `/api/driver/accept/{tripId}` → `/start/{tripId}` → `/complete/{tripId}`
- Shared:
  - GET `/api/trips/{tripId}`: trip details for the trip's driver or rider
- Admin:
  - GET `/api/admin/tables`: names of the manageable tables
  - GET `/api/admin/{entity}?page=&pageSize=`: list items
  - POST `/api/admin/{entity}`: create an item (JSON body)
  - PUT `/api/admin/{entity}/{id}`: update an item (Guid key)
  - DELETE `/api/admin/{entity}/{id}`: delete an item

## Core logic

- Pricing (`PricingService`): estimates the distance with the Haversine formula and reads prices from `appsettings.json` (`Pricing:BaseFare`, `PerKm`, `SurgeMultiplier`).
- Matching (`MatchingService`): checks the online drivers that have coordinates and picks the nearest one within the default radius (5 km).
- Payment (`PaymentService`): when a trip is completed, the final price is recorded as a payment. The wallet and transaction tables are ready for more complex payment features.

## Security and production

- Change the JWT key in `src/RideShare.Api/appsettings.json`.
- Enable HTTPS, restricted CORS, input validation, rate limiting and structured logging.
- Password storage: PBKDF2 with 100k iterations (in `AuthService`).
- Transactions and concurrency: use database transactions for sensitive operations such as payments and balances.

## Planned improvements

- A spatial index with the `geography` type and nearest-point queries in SQL Server (for scale).
- SignalR for real-time driver and trip updates.
- A separate dispatch engine (queue + worker) for high load.
- EF Core migrations (currently `EnsureCreated` is used):
  - add: `dotnet add package Microsoft.EntityFrameworkCore.Design`
  - create: `dotnet ef migrations add Init`
  - apply: `dotnet ef database update`

## Front-end call examples (fetch)

- Login:
  - `fetch('/api/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password})})`
- Request a trip:
  - `fetch('/api/rider/request-trip',{method:'POST',headers:{'Content-Type':'application/json','Authorization':'Bearer '+token},body:JSON.stringify({...})})`

## Authorization

- Riders can access only `/api/rider/*`, drivers only `/api/driver/*`, and admins only `/api/admin/*`.
- The only public routes are authentication (`/api/auth/*`) and health (`/api/health`).
