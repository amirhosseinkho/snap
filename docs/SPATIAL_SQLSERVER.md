SQL Server Spatial (geography) for Nearest Driver

Overview
- For production-grade nearest-driver queries, use SQL Server `geography` + spatial index.
- This doc adds a `geography` column to `DriverLocations`, builds a spatial index, and provides a stored procedure to fetch the nearest online driver within a radius.

Prerequisites
- SQL Server (Express/Developer/Standard) with Full-Text/Spatial features.
- Your app must use the SqlServer EF provider (Program.cs: UseSqlServer) and a proper connection string.

Schema Changes
1) Add `Geo` column and backfill from `Lat`/`Lng`:

```sql
ALTER TABLE dbo.DriverLocations
ADD Geo geography NULL;

UPDATE dbo.DriverLocations
SET Geo = geography::Point(Lat, Lng, 4326)
WHERE Geo IS NULL;

ALTER TABLE dbo.DriverLocations
ALTER COLUMN Geo geography NOT NULL;
```

2) Spatial Index on `Geo`:

```sql
CREATE SPATIAL INDEX SIDX_DriverLocations_Geo
ON dbo.DriverLocations(Geo);
```

Stored Procedure: Nearest Online Driver
```sql
CREATE OR ALTER PROCEDURE dbo.sp_FindNearestOnlineDriver
  @PickupLat float,
  @PickupLng float,
  @RadiusKm float = 5
AS
BEGIN
  SET NOCOUNT ON;

  DECLARE @pickup geography = geography::Point(@PickupLat, @PickupLng, 4326);
  DECLARE @radiusMeters float = @RadiusKm * 1000.0;

  SELECT TOP (1) u.UserId, d.DriverId, l.Lat, l.Lng,
         @pickup.STDistance(l.Geo) AS DistanceMeters
  FROM dbo.DriverProfiles d
  JOIN dbo.Users u ON u.UserId = d.DriverId
  JOIN dbo.DriverLocations l ON l.DriverId = d.DriverId
  WHERE d.IsOnline = 1
    AND l.Geo.STDistance(@pickup) <= @radiusMeters
  ORDER BY l.Geo.STDistance(@pickup) ASC;
END
```

Application Integration
- In code, when running with SQL Server, call `sp_FindNearestOnlineDriver` using ADO/EF raw SQL to get the nearest driver `UserId`.
- Fallback to in-app Haversine for providers without spatial.

Maintenance
- Keep `Geo` synchronized when updating `Lat`/`Lng`:
  - Either set `Geo` explicitly in app when updating location
  - Or add trigger to regenerate `Geo` from `Lat`/`Lng` upon updates

Optional Trigger
```sql
CREATE OR ALTER TRIGGER dbo.trg_DriverLocations_Geo_Update
ON dbo.DriverLocations
AFTER INSERT, UPDATE
AS
BEGIN
  SET NOCOUNT ON;
  UPDATE l
  SET Geo = geography::Point(l.Lat, l.Lng, 4326)
  FROM dbo.DriverLocations l
  JOIN inserted i ON i.DriverId = l.DriverId;
END
```

