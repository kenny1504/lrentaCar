BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    ALTER TABLE [Reservations] ADD [CancelledAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    ALTER TABLE [Reservations] ADD [ReviewedAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE TABLE [Customers] (
        [Id] uniqueidentifier NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [MobilePhone] nvarchar(40) NOT NULL,
        [Address] nvarchar(500) NOT NULL,
        [City] nvarchar(120) NOT NULL,
        [IdentityDocumentType] nvarchar(20) NOT NULL,
        [IdentityDocumentNumber] nvarchar(80) NOT NULL,
        [NormalizedIdentityDocument] nvarchar(110) NULL,
        [LicenseNumber] nvarchar(80) NOT NULL,
        [LicenseCountry] nvarchar(120) NOT NULL,
        [LicenseExpiresOn] date NULL,
        [BirthDate] date NULL,
        [EmergencyContactName] nvarchar(200) NOT NULL,
        [EmergencyContactPhone] nvarchar(40) NOT NULL,
        [Notes] nvarchar(2000) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE TABLE [CustomerDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [Kind] nvarchar(30) NOT NULL,
        [StorageKey] nvarchar(1024) NOT NULL,
        [ContentType] nvarchar(100) NOT NULL,
        [Length] bigint NOT NULL,
        [UploadedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_CustomerDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CustomerDocuments_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE TABLE [RentalServices] (
        [Id] uniqueidentifier NOT NULL,
        [SubmissionId] uniqueidentifier NOT NULL,
        [SubmissionFingerprint] nvarchar(64) NOT NULL,
        [Number] nvarchar(40) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [ReservationId] bigint NULL,
        [CustomerId] uniqueidentifier NOT NULL,
        [VehicleId] uniqueidentifier NOT NULL,
        [VehicleName] nvarchar(140) NOT NULL,
        [CustomerName] nvarchar(201) NOT NULL,
        [PickupAt] datetime2 NOT NULL,
        [ReturnAt] datetime2 NOT NULL,
        [Currency] nvarchar(3) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [QuoteSnapshotJson] nvarchar(max) NOT NULL,
        [CustomerSnapshotJson] nvarchar(max) NOT NULL,
        [DocumentsSnapshotJson] nvarchar(max) NOT NULL,
        [Notes] nvarchar(2000) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_RentalServices] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_RentalServices_Amount] CHECK ([Total] > 0),
        CONSTRAINT [CK_RentalServices_Dates] CHECK ([ReturnAt] > [PickupAt]),
        CONSTRAINT [CK_RentalServices_Status] CHECK ([Status] IN ('Confirmed', 'Completed', 'Cancelled')),
        CONSTRAINT [FK_RentalServices_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RentalServices_Reservations_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [Reservations] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE INDEX [IX_CustomerDocuments_CustomerId_Kind_UploadedAtUtc] ON [CustomerDocuments] ([CustomerId], [Kind], [UploadedAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Customers_NormalizedIdentityDocument] ON [Customers] ([NormalizedIdentityDocument]) WHERE [NormalizedIdentityDocument] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE INDEX [IX_RentalServices_CustomerId] ON [RentalServices] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RentalServices_Number] ON [RentalServices] ([Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_RentalServices_ReservationId] ON [RentalServices] ([ReservationId]) WHERE [ReservationId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RentalServices_SubmissionId] ON [RentalServices] ([SubmissionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    CREATE INDEX [IX_RentalServices_VehicleId_Status_PickupAt_ReturnAt] ON [RentalServices] ([VehicleId], [Status], [PickupAt], [ReturnAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215190429_AddCustomersAndRentalServices'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215190429_AddCustomersAndRentalServices', N'10.0.15');
END;

COMMIT;
GO

