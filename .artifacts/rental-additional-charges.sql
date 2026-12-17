BEGIN TRANSACTION;
ALTER TABLE [RentalServices] ADD [AdditionalChargesJson] nvarchar(max) NOT NULL DEFAULT N'[]';

ALTER TABLE [RentalServices] ADD [AdditionalChargesTotal] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_AdditionalChargesJson] CHECK (ISJSON([AdditionalChargesJson]) = 1 AND LEFT(LTRIM([AdditionalChargesJson]), 1) = '[');

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_AdditionalChargesTotal] CHECK ([AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261215193243_AddRentalAdditionalCharges', N'10.0.15');

COMMIT;
GO

