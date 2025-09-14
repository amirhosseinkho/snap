-- Helpful indexes
CREATE INDEX IX_Trips_Rider_RequestedAt ON [Trips]([RiderId],[RequestedAt] DESC);
CREATE INDEX IX_Trips_Driver_Status ON [Trips]([DriverId],[Status]);
CREATE INDEX IX_DriverLocations_UpdatedAt ON [DriverLocations]([UpdatedAt]);
CREATE INDEX IX_WalletTransactions_Wallet_CreatedAt ON [WalletTransactions]([WalletId],[CreatedAt]);

