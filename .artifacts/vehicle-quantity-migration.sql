BEGIN TRANSACTION;
ALTER TABLE [Vehicles] ADD [Quantity] int NOT NULL DEFAULT 1;

ALTER TABLE [Vehicles] ADD CONSTRAINT [CK_Vehicles_Quantity] CHECK ([Quantity] >= 1);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261215195318_AddVehicleQuantity', N'10.0.15');

COMMIT;
GO

