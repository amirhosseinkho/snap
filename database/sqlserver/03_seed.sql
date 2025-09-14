-- Minimal seed (Admin user cannot be seeded safely without hash/salt here)
-- Use application seeding (DbInitializer) to create admin user.

INSERT INTO [PromoCodes] ([PromoCodeId],[Code],[DiscountType],[DiscountValue],[MaxUses],[Uses],[ExpiresAt]) VALUES
(NEWID(),'WELCOME',2,10,100,0,DATEADD(day,90,SYSUTCDATETIME()));

