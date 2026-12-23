BEGIN TRANSACTION;
ALTER TABLE [RentalServices] DROP CONSTRAINT [CK_RentalServices_AdditionalChargesTotal];

ALTER TABLE [RentalServices] DROP CONSTRAINT [CK_RentalServices_Amount];

ALTER TABLE [RentalServices] ADD [DiscountsJson] nvarchar(max) NOT NULL DEFAULT N'[]';

ALTER TABLE [RentalServices] ADD [DiscountsTotal] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_AdditionalChargesTotal] CHECK ([AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total] + [DiscountsTotal]);

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_Amount] CHECK ([Total] >= 0);

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_DiscountsJson] CHECK (ISJSON([DiscountsJson]) = 1 AND LEFT(LTRIM([DiscountsJson]), 1) = '[');

ALTER TABLE [RentalServices] ADD CONSTRAINT [CK_RentalServices_DiscountsTotal] CHECK ([DiscountsTotal] >= 0);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261223043317_AddRentalDiscounts', N'10.0.15');

COMMIT;
GO

