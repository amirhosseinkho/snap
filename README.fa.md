> English version: [README.md](README.md)

سامانه درخواست خودرو (Clone سبک اسنپ) – .NET + HTML/CSS/JS

خلاصه
- پروژه کامل با ماژول‌های مسافر، راننده و ادمین، با تمرکز ویژه روی طراحی دیتابیس حرفه‌ای، کوئری‌ها و نحوه کارکرد API.
- بک‌اند: ASP.NET Core (.NET 8) Minimal APIs + Entity Framework Core (SQL Server).
- فرانت‌اند: HTML/CSS/JS استاتیک (fetch API) با طراحی تمیز، واکنش‌گرا و کاربرپسند.
- ادمین: صفحه مدیریت با لاگین، مشاهده جداول و انجام CRUD روی موجودیت‌های اصلی.

اجرا (محلی)
1) پیش‌نیازها: .NET 8 SDK، SQL Server (localdb یا اینستنس معمولی)
2) کانکشن‌استرینگ و JWT را در `src/RideShare.Api/appsettings.json` تنظیم کنید.
3) اجرا:
   - `dotnet restore`
   - `dotnet run --project src/RideShare.Api`
4) نشانی: `http://localhost:5000` (یا پورتی که در خروجی نمایش داده می‌شود)
- ادمین اولیه (Seed): ایمیل `admin@example.com` – رمز `Admin@123` (در اولین فرصت تغییر دهید)

ساختار پروژه
- `src/RideShare.Api/Program.cs`: پیکربندی سرویس‌ها، JWT، استاتیک‌فایل‌ها و مپ‌کردن اندپوینت‌ها
- Domain (مدل دامنه):
  - `src/RideShare.Api/Domain/Entities/*.cs`: `User`, `RiderProfile`, `DriverProfile`, `Vehicle`, `DriverLocation`, `Trip`, `TripWaypoint`, `Payment`, `Wallet`, `WalletTransaction`, `Rating`, `PromoCode`
  - `src/RideShare.Api/Domain/Enums/*.cs`: `UserRole`, `TripStatus`, `PaymentStatus`, `VehicleType`, `WalletTransactionType`, `DiscountType`
- Infrastructure:
  - `src/RideShare.Api/Infrastructure/Data/AppDbContext.cs`: تعریف DbSetها، کلیدها، روابط، ایندکس‌ها و precision فیلدها
  - `src/RideShare.Api/Infrastructure/Data/DbInitializer.cs`: Seed اولیه (کاربر ادمین)
- Application (سرویس‌ها):
  - `AuthService`: هش/اعتبارسنجی پسورد (PBKDF2)، صدور JWT
  - `PricingService`: محاسبه فاصله Haversine و قیمت (Base + PerKm + Surge)
  - `MatchingService`: یافتن نزدیک‌ترین راننده آنلاین با توجه به موقعیت فعلی
  - `PaymentService`: ثبت پرداخت و به‌روزرسانی وضعیت پرداخت سفر
- API (اندپوینت‌ها):
  - `src/RideShare.Api/API/AuthEndpoints.cs`: ثبت‌نام، ورود، دریافت پروفایل کاربر
  - `src/RideShare.Api/API/RiderEndpoints.cs`: درخواست/لغو سفر، لیست سفرهای مسافر
  - `src/RideShare.Api/API/DriverEndpoints.cs`: آنلاین/آفلاین، به‌روزرسانی موقعیت، پذیرش/شروع/اتمام سفر
  - `src/RideShare.Api/API/AdminEndpoints.cs`: مشاهده جدول‌ها و CRUD عمومی با صفحه ادمین
  - `src/RideShare.Api/API/CommonEndpoints.cs`: اندپوینت‌های مشترک (نمایش سفر)
- Frontend:
  - `src/RideShare.Api/wwwroot/index.html`: صفحه اصلی
  - `src/RideShare.Api/wwwroot/rider.html`: پنل مسافر (نمونه UI)
  - `src/RideShare.Api/wwwroot/driver.html`: پنل راننده
  - `src/RideShare.Api/wwwroot/admin.html`: پنل ادمین (CRUD)
  - `src/RideShare.Api/wwwroot/css/styles.css`, `src/RideShare.Api/wwwroot/js/app.js`
- اسناد:
  - `docs/ARCHITECTURE.md`, `docs/ERD.md`
- اسکریپت SQL:
  - `database/sqlserver/01_schema.sql`, `02_indexes.sql`, `03_seed.sql`

طراحی دیتابیس (حرفه‌ای و توسعه‌پذیر)
- نرمال‌سازی: جداول در سطح 3NF طراحی شده‌اند. کلیدها و روابط واضح، بدون افزونگی داده.
- Users: ایمیل و تلفن یونیک، Role (Admin/Rider/Driver)، Hash/Salt پسورد، تاریخ‌های ساخت/آخرین ورود.
- RiderProfiles و DriverProfiles: رابطه ۱-به-۱ با User (PK=FK). درایور: `IsOnline`, `NationalId`, `LicenseNumber`, `CurrentVehicleId`.
- Vehicles: هر راننده می‌تواند چند خودرو داشته باشد؛ `PlateNumber` یونیک؛ `VehicleType` برای دسته‌بندی سرویس‌ها.
- DriverLocations: آخرین موقعیت راننده (lat/lng + UpdatedAt) با PK=DriverId برای به‌روزرسانی سریع.
- Trips: وضعیت سفر (Requested/Assigned/Accepted/Started/Completed/Canceled)، مختصات مبدا/مقصد، قیمت تخمینی/نهایی، زمان‌بندی، `PromoCodeId`.
- TripWaypoints: مسیر مرحله‌ای با اندکس یونیک `(TripId, Seq)`.
- Payments: هر Trip یک Payment دارد؛ `decimal(18,2)` برای Amount؛ وضعیت پرداخت.
- Wallets/WalletTransactions: کیف پول هر کاربر (Unique UserId) + تراکنش‌های اعتباری/برداشت.
- Ratings: امتیازدهی دوطرفه مرتبط با Trip و کاربران (From/ToUserId).
- PromoCodes: کد تخفیف (Amount/Percentage) با محدودیت استفاده و تاریخ انقضا.

روابط و رفتار حذف/مراجع
- روی جداول کلیدی FKهای منطقی با رفتارهای `Cascade`، `Restrict` و `SetNull` تعریف شده است.
  - حذف User → حذف Rider/Driver/Wallet (Cascade)
  - Trip به Rider/Driver: `Restrict` (حفظ تاریخچه)
  - DriverProfile به CurrentVehicle: `SetNull` (در صورت حذف خودرو)
- Precision و ایندکس‌ها به‌شکل هدفمند تنظیم شده‌اند:
  - قیمت‌ها و مبالغ: `decimal(18,2)`
  - ایندکس‌ها: `Users(Email)`, `Users(Phone)`, `Trips(RiderId, RequestedAt DESC)`, `Trips(DriverId, Status)`, `DriverLocations(UpdatedAt)`, `WalletTransactions(WalletId, CreatedAt)`

کوئری‌ها و الگوهای دسترسی (SQL و EF)
- آخرین سفرهای مسافر (صفحه‌گذاری):
  - SQL: `SELECT TOP 50 * FROM Trips WHERE RiderId=@id ORDER BY RequestedAt DESC`
  - EF: `db.Trips.Where(t => t.RiderId == id).OrderByDescending(t => t.RequestedAt).Take(50)`
- سفرهای تخصیص‌یافته راننده (برای صف):
  - SQL: `SELECT * FROM Trips WHERE DriverId=@id AND Status IN (2,3) ORDER BY RequestedAt`
  - EF: `db.Trips.Where(t => t.DriverId==id && (t.Status==Assigned || t.Status==Accepted)).OrderBy(t=>t.RequestedAt)`
- نزدیک‌ترین راننده آنلاین (Haversine در اپلیکیشن):
  - راهکار فعلی: گرفتن لیست راننده‌های آنلاین با موقعیت و انتخاب کم‌ترین فاصله در اپلیکیشن (Service: `MatchingService`).
  - مقیاس‌پذیری: پیشنهاد استفاده از نوع `geography` در SQL Server و ایندکس spatial برای Near Query (در نسخه بعدی).
- تراکنش‌های کیف پول با مرتب‌سازی زمانی:
  - SQL: `SELECT * FROM WalletTransactions WHERE WalletId=@id ORDER BY CreatedAt DESC OFFSET @off ROWS FETCH NEXT @ps ROWS ONLY`
- گزارش‌گیری سفر/درآمد:
  - SQL: `SELECT DriverId, COUNT(*) Trips, SUM(ISNULL(FinalPrice, EstimatedPrice)) Revenue FROM Trips WHERE CompletedAt BETWEEN @s AND @e GROUP BY DriverId`

نحوه کارکرد API
- احراز هویت: JWT Bearer با نقش‌ها (Admin/Rider/Driver). هدر: `Authorization: Bearer <token>`
- طول عمر توکن: ۷ روز (قابل تنظیم در `AuthService`).
- ثبت‌نام (`/api/auth/register`):
  - Rider: بدنه `{ email, phone, password, role: 2 }`
  - Driver: بدنه `{ email, phone, password, role: 3, nationalId, licenseNumber, vehiclePlate? ... }`
- ورود (`/api/auth/login`): `{ email, password }` → پاسخ `{ token, role, userId }`
- مسافر:
  - GET `/api/rider/trips` (Rider): لیست آخرین سفرها
  - POST `/api/rider/request-trip` (Rider): ایجاد سفر جدید و تلاش برای تخصیص راننده نزدیک
  - POST `/api/rider/cancel-trip/{tripId}` (Rider): لغو قبل از شروع
- راننده:
  - POST `/api/driver/online` (Driver): تغییر وضعیت آنلاین/آفلاین
  - POST `/api/driver/location` (Driver): به‌روزرسانی lat/lng
  - GET `/api/driver/assigned-trips` (Driver): سفرهای منتظر پذیرش/پذیرفته‌شده
  - POST `/api/driver/accept/{tripId}` → `/start/{tripId}` → `/complete/{tripId}`
- مشترک:
  - GET `/api/trips/{tripId}`: مشاهده جزئیات سفر برای صاحب سفر (راننده/مسافر)
- ادمین:
  - GET `/api/admin/tables`: نام جدول‌های قابل مدیریت
  - GET `/api/admin/{entity}?page=&pageSize=`: واکشی آیتم‌ها
  - POST `/api/admin/{entity}`: ایجاد آیتم جدید (بدنه JSON)
  - PUT `/api/admin/{entity}/{id}`: ویرایش آیتم (کلید Guid)
  - DELETE `/api/admin/{entity}/{id}`: حذف آیتم

منطق‌های کلیدی
- قیمت‌گذاری (`PricingService`): با Haversine فاصله تخمینی محاسبه و قیمت از `appsettings.json` خوانده می‌شود (`Pricing:BaseFare`, `PerKm`, `SurgeMultiplier`).
- مچینگ (`MatchingService`): راننده‌های آنلاین با مختصات تعریف‌شده را بررسی و نزدیک‌ترین را تا شعاع پیش‌فرض (۵km) انتخاب می‌کند.
- پرداخت (`PaymentService`): در اتمام سفر مبلغ نهایی به‌عنوان پرداخت ثبت می‌شود. ساختار کیف پول و تراکنش‌ها برای توسعه پرداخت‌های پیچیده‌تر آماده است.

امنیت و تولید
- کلید JWT را در `src/RideShare.Api/appsettings.json` عوض کنید.
- HTTPS، CORS محدود، Validation ورودی، Rate Limiting و لاگ ساختاریافته را فعال کنید.
- نگهداری رمزها: PBKDF2 با 100k iteration (در `AuthService`).
- تراکنش‌ها/هم‌زمانی: برای عملیات حساس (مثلا پرداخت و موجودی) از تراکنش‌های DB استفاده کنید.

بهبودهای پیشنهادی (نسخه‌های بعد)
- Spatial Index با نوع `geography` و Query نزدیک‌ترین نقاط در SQL Server (مقیاس بالا).
- SignalR برای آپدیت‌های لحظه‌ای راننده/سفر.
- موتور Dispatch جدا (Queue + Worker) برای بار بالا.
- Migrationهای EF Core (فعلا `EnsureCreated` فعال است):
  - افزودن: `dotnet add package Microsoft.EntityFrameworkCore.Design`
  - ایجاد: `dotnet ef migrations add Init`
  - اعمال: `dotnet ef database update`

نمونه فراخوانی فرانت (fetch)
- ورود:
  - `fetch('/api/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password})})`
- درخواست سفر:
  - `fetch('/api/rider/request-trip',{method:'POST',headers:{'Content-Type':'application/json','Authorization':'Bearer '+token},body:JSON.stringify({...})})`

مجوزها
- Rider فقط به مسیرهای `/api/rider/*` دسترسی دارد؛ Driver فقط `/api/driver/*`؛ Admin فقط `/api/admin/*`.
- مسیرهای عمومی فقط Auth (`/api/auth/*`) و Health (`/api/health`) هستند.
