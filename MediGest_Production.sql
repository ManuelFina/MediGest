IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106181523_InitialIdentity'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106181523_InitialIdentity', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [Patients] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] nvarchar(80) NOT NULL,
        [LastName] nvarchar(80) NOT NULL,
        [DocumentNumber] nvarchar(15) NOT NULL,
        [DateOfBirth] date NOT NULL,
        [PhoneNumber] nvarchar(25) NULL,
        [Email] nvarchar(150) NULL,
        [Address] nvarchar(200) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Patients] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [Professionals] (
        [Id] int NOT NULL IDENTITY,
        [ApplicationUserId] nvarchar(450) NOT NULL,
        [LicenseNumber] nvarchar(30) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Professionals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Professionals_AspNetUsers_ApplicationUserId] FOREIGN KEY ([ApplicationUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [Appointments] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [ProfessionalId] int NOT NULL,
        [AppointmentDate] date NOT NULL,
        [StartTime] time NOT NULL,
        [EndTime] time NOT NULL,
        [Status] int NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Appointments_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Appointments_Professionals_ProfessionalId] FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [ProfessionalSchedules] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [AppointmentDurationMinutes] int NOT NULL,
        [IsActive] bit NOT NULL,
        [ProfessionalId] int NOT NULL,
        CONSTRAINT [PK_ProfessionalSchedules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ProfessionalSchedules_Professionals_ProfessionalId] FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [ScheduleExceptions] (
        [Id] int NOT NULL IDENTITY,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [StartTime] time NULL,
        [EndTime] time NULL,
        [Reason] nvarchar(200) NOT NULL,
        [ProfessionalId] int NOT NULL,
        CONSTRAINT [PK_ScheduleExceptions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ScheduleExceptions_Professionals_ProfessionalId] FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [AppointmentHistories] (
        [Id] int NOT NULL IDENTITY,
        [AppointmentId] int NOT NULL,
        [Description] nvarchar(300) NOT NULL,
        [ChangedAt] datetime2 NOT NULL,
        [ChangedByUserId] nvarchar(450) NOT NULL,
        [AppointmentHistoryId] int NULL,
        CONSTRAINT [PK_AppointmentHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AppointmentHistories_AppointmentHistories_AppointmentHistoryId] FOREIGN KEY ([AppointmentHistoryId]) REFERENCES [AppointmentHistories] ([Id]),
        CONSTRAINT [FK_AppointmentHistories_Appointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointments] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AppointmentHistories_AspNetUsers_ChangedByUserId] FOREIGN KEY ([ChangedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE TABLE [ScheduleDays] (
        [Id] int NOT NULL IDENTITY,
        [DayOfWeek] int NOT NULL,
        [StartTime] time NOT NULL,
        [EndTime] time NOT NULL,
        [ProfessionalScheduleId] int NOT NULL,
        [ScheduleDayId] int NULL,
        CONSTRAINT [PK_ScheduleDays] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ScheduleDays_ProfessionalSchedules_ProfessionalScheduleId] FOREIGN KEY ([ProfessionalScheduleId]) REFERENCES [ProfessionalSchedules] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ScheduleDays_ScheduleDays_ScheduleDayId] FOREIGN KEY ([ScheduleDayId]) REFERENCES [ScheduleDays] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_AppointmentHistories_AppointmentHistoryId] ON [AppointmentHistories] ([AppointmentHistoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_AppointmentHistories_AppointmentId] ON [AppointmentHistories] ([AppointmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_AppointmentHistories_ChangedByUserId] ON [AppointmentHistories] ([ChangedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_Appointments_PatientId_AppointmentDate] ON [Appointments] ([PatientId], [AppointmentDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_Appointments_ProfessionalId_AppointmentDate_StartTime] ON [Appointments] ([ProfessionalId], [AppointmentDate], [StartTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Patients_DocumentNumber] ON [Patients] ([DocumentNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Professionals_ApplicationUserId] ON [Professionals] ([ApplicationUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Professionals_LicenseNumber] ON [Professionals] ([LicenseNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_ProfessionalSchedules_ProfessionalId_StartDate_EndDate] ON [ProfessionalSchedules] ([ProfessionalId], [StartDate], [EndDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_ScheduleDays_ProfessionalScheduleId_DayOfWeek_StartTime] ON [ScheduleDays] ([ProfessionalScheduleId], [DayOfWeek], [StartTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_ScheduleDays_ScheduleDayId] ON [ScheduleDays] ([ScheduleDayId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    CREATE INDEX [IX_ScheduleExceptions_ProfessionalId_StartDate_EndDate] ON [ScheduleExceptions] ([ProfessionalId], [StartDate], [EndDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261108162322_AddClinicManagementEntities'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261108162322_AddClinicManagementEntities', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    ALTER TABLE [Professionals] ADD [SpecialtyId] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    CREATE TABLE [Specialties] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(300) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Specialties] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    CREATE INDEX [IX_Professionals_SpecialtyId] ON [Professionals] ([SpecialtyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Specialties_Name] ON [Specialties] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    ALTER TABLE [Professionals] ADD CONSTRAINT [FK_Professionals_Specialties_SpecialtyId] FOREIGN KEY ([SpecialtyId]) REFERENCES [Specialties] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110161120_AddProfessionalSpecialty'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110161120_AddProfessionalSpecialty', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261116173947_AddAppointmentDateStoredProcedure'
)
BEGIN
    EXEC(N'
        CREATE OR ALTER PROCEDURE sp_GetAppointmentsByDate
            @AppointmentDate DATE
        AS
        BEGIN
            SET NOCOUNT ON;

            SELECT Id
            FROM Appointments
            WHERE AppointmentDate = @AppointmentDate
            ORDER BY StartTime;
        END;
    ');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261116173947_AddAppointmentDateStoredProcedure'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261116173947_AddAppointmentDateStoredProcedure', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121181901_AddHealthInsurancesAndPlans'
)
BEGIN
    CREATE TABLE [HealthInsurances] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [LegalName] nvarchar(200) NOT NULL,
        [CUIT] nvarchar(11) NOT NULL,
        [EntityType] int NOT NULL,
        [RegistrationNumber] nvarchar(30) NULL,
        [PhoneNumber] nvarchar(25) NULL,
        [Email] nvarchar(150) NULL,
        [Address] nvarchar(200) NULL,
        [Notes] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_HealthInsurances] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121181901_AddHealthInsurancesAndPlans'
)
BEGIN
    CREATE TABLE [HealthPlans] (
        [Id] int NOT NULL IDENTITY,
        [HealthInsuranceId] int NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(30) NULL,
        [Description] nvarchar(300) NULL,
        [RequiresAuthorization] bit NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_HealthPlans] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HealthPlans_HealthInsurances_HealthInsuranceId] FOREIGN KEY ([HealthInsuranceId]) REFERENCES [HealthInsurances] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121181901_AddHealthInsurancesAndPlans'
)
BEGIN
    CREATE UNIQUE INDEX [IX_HealthInsurances_CUIT] ON [HealthInsurances] ([CUIT]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121181901_AddHealthInsurancesAndPlans'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HealthPlans_HealthInsuranceId_Code] ON [HealthPlans] ([HealthInsuranceId], [Code]) WHERE [Code] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121181901_AddHealthInsurancesAndPlans'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121181901_AddHealthInsurancesAndPlans', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    ALTER TABLE [HealthPlans] ADD CONSTRAINT [AK_HealthPlans_HealthInsuranceId_Id] UNIQUE ([HealthInsuranceId], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE TABLE [PatientAffiliations] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [HealthInsuranceId] int NOT NULL,
        [HealthPlanId] int NOT NULL,
        [MembershipNumber] nvarchar(50) NOT NULL,
        [MemberType] int NOT NULL,
        [ValidFrom] date NOT NULL,
        [ValidTo] date NULL,
        [Status] int NOT NULL,
        [IsPrimary] bit NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_PatientAffiliations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientAffiliations_HealthInsurances_HealthInsuranceId] FOREIGN KEY ([HealthInsuranceId]) REFERENCES [HealthInsurances] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAffiliations_HealthPlans_HealthInsuranceId_HealthPlanId] FOREIGN KEY ([HealthInsuranceId], [HealthPlanId]) REFERENCES [HealthPlans] ([HealthInsuranceId], [Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAffiliations_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE INDEX [IX_PatientAffiliations_HealthInsuranceId] ON [PatientAffiliations] ([HealthInsuranceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE INDEX [IX_PatientAffiliations_HealthInsuranceId_HealthPlanId] ON [PatientAffiliations] ([HealthInsuranceId], [HealthPlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE INDEX [IX_PatientAffiliations_HealthInsuranceId_MembershipNumber] ON [PatientAffiliations] ([HealthInsuranceId], [MembershipNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE INDEX [IX_PatientAffiliations_HealthPlanId] ON [PatientAffiliations] ([HealthPlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    CREATE INDEX [IX_PatientAffiliations_PatientId] ON [PatientAffiliations] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121184358_AddPatientAffiliations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121184358_AddPatientAffiliations', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE TABLE [MedicalServices] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(30) NULL,
        [Name] nvarchar(150) NOT NULL,
        [Description] nvarchar(500) NULL,
        [SpecialtyId] int NULL,
        [PrivatePrice] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        CONSTRAINT [PK_MedicalServices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicalServices_Specialties_SpecialtyId] FOREIGN KEY ([SpecialtyId]) REFERENCES [Specialties] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE TABLE [HealthPlanTariffs] (
        [Id] int NOT NULL IDENTITY,
        [HealthPlanId] int NOT NULL,
        [MedicalServiceId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [ValidFrom] date NOT NULL,
        [ValidTo] date NULL,
        [RequiresAuthorization] bit NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_HealthPlanTariffs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HealthPlanTariffs_HealthPlans_HealthPlanId] FOREIGN KEY ([HealthPlanId]) REFERENCES [HealthPlans] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HealthPlanTariffs_MedicalServices_MedicalServiceId] FOREIGN KEY ([MedicalServiceId]) REFERENCES [MedicalServices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE INDEX [IX_HealthPlanTariffs_HealthPlanId_MedicalServiceId_ValidFrom] ON [HealthPlanTariffs] ([HealthPlanId], [MedicalServiceId], [ValidFrom]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE INDEX [IX_HealthPlanTariffs_MedicalServiceId] ON [HealthPlanTariffs] ([MedicalServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MedicalServices_Code] ON [MedicalServices] ([Code]) WHERE [Code] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE INDEX [IX_MedicalServices_Name] ON [MedicalServices] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    CREATE INDEX [IX_MedicalServices_SpecialtyId] ON [MedicalServices] ([SpecialtyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121194126_AddMedicalServicesAndHealthPlanTariffs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121194126_AddMedicalServicesAndHealthPlanTariffs', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE TABLE [Invoices] (
        [Id] int NOT NULL IDENTITY,
        [Number] nvarchar(30) NOT NULL,
        [PatientId] int NOT NULL,
        [PatientAffiliationId] int NULL,
        [IssueDate] date NOT NULL,
        [Subtotal] decimal(15,2) NOT NULL,
        [CoverageAmount] decimal(15,2) NOT NULL,
        [PatientAmount] decimal(15,2) NOT NULL,
        [Total] decimal(15,2) NOT NULL,
        [Status] int NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invoices_PatientAffiliations_PatientAffiliationId] FOREIGN KEY ([PatientAffiliationId]) REFERENCES [PatientAffiliations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE TABLE [InvoiceDetails] (
        [Id] int NOT NULL IDENTITY,
        [InvoiceId] int NOT NULL,
        [MedicalServiceId] int NOT NULL,
        [AppointmentId] int NULL,
        [Description] nvarchar(150) NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(15,2) NOT NULL,
        [UnitCoverageAmount] decimal(15,2) NOT NULL,
        [Subtotal] decimal(15,2) NOT NULL,
        [CoverageAmount] decimal(15,2) NOT NULL,
        [PatientAmount] decimal(15,2) NOT NULL,
        CONSTRAINT [PK_InvoiceDetails] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InvoiceDetails_Appointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InvoiceDetails_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [Invoices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InvoiceDetails_MedicalServices_MedicalServiceId] FOREIGN KEY ([MedicalServiceId]) REFERENCES [MedicalServices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [InvoiceId] int NOT NULL,
        [PaymentDate] datetime2 NOT NULL,
        [Amount] decimal(15,2) NOT NULL,
        [Method] int NOT NULL,
        [Reference] nvarchar(100) NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [Invoices] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_InvoiceDetails_AppointmentId] ON [InvoiceDetails] ([AppointmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_InvoiceDetails_InvoiceId] ON [InvoiceDetails] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_InvoiceDetails_MedicalServiceId] ON [InvoiceDetails] ([MedicalServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invoices_Number] ON [Invoices] ([Number]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_Invoices_PatientAffiliationId] ON [Invoices] ([PatientAffiliationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_Invoices_PatientId] ON [Invoices] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    CREATE INDEX [IX_Payments_InvoiceId] ON [Payments] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121201301_AddBillingModule'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121201301_AddBillingModule', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121204633_AddInvoiceDetailMissingColumns'
)
BEGIN
    ALTER TABLE [InvoiceDetails] ADD [AuthorizationNumber] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121204633_AddInvoiceDetailMissingColumns'
)
BEGIN
    ALTER TABLE [InvoiceDetails] ADD [ServiceDate] date NOT NULL DEFAULT '0001-01-01';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121204633_AddInvoiceDetailMissingColumns'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121204633_AddInvoiceDetailMissingColumns', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    DROP INDEX [IX_InvoiceDetails_AppointmentId] ON [InvoiceDetails];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    ALTER TABLE [Appointments] ADD [MedicalServiceId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_InvoiceDetails_AppointmentId] ON [InvoiceDetails] ([AppointmentId]) WHERE [AppointmentId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    CREATE INDEX [IX_Appointments_MedicalServiceId] ON [Appointments] ([MedicalServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    ALTER TABLE [Appointments] ADD CONSTRAINT [FK_Appointments_MedicalServices_MedicalServiceId] FOREIGN KEY ([MedicalServiceId]) REFERENCES [MedicalServices] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201164135_AddMedicalServiceToAppointment'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201164135_AddMedicalServiceToAppointment', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202174555_AddClinicalRecords'
)
BEGIN
    CREATE TABLE [ClinicalRecords] (
        [Id] int NOT NULL IDENTITY,
        [AppointmentId] int NOT NULL,
        [PatientId] int NOT NULL,
        [ProfessionalId] int NOT NULL,
        [ConsultationReason] nvarchar(500) NOT NULL,
        [Symptoms] nvarchar(2000) NOT NULL,
        [Diagnosis] nvarchar(2000) NOT NULL,
        [Treatment] nvarchar(2000) NOT NULL,
        [Observations] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_ClinicalRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ClinicalRecords_Appointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointments] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ClinicalRecords_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ClinicalRecords_Professionals_ProfessionalId] FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202174555_AddClinicalRecords'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ClinicalRecords_AppointmentId] ON [ClinicalRecords] ([AppointmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202174555_AddClinicalRecords'
)
BEGIN
    CREATE INDEX [IX_ClinicalRecords_PatientId] ON [ClinicalRecords] ([PatientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202174555_AddClinicalRecords'
)
BEGIN
    CREATE INDEX [IX_ClinicalRecords_ProfessionalId] ON [ClinicalRecords] ([ProfessionalId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202174555_AddClinicalRecords'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202174555_AddClinicalRecords', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202175910_MakeAppointmentHistoryUserOptional'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202175910_MakeAppointmentHistoryUserOptional', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202181224_FixAppointmentHistoryNullableUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202181224_FixAppointmentHistoryNullableUser', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202181436_AllowNullAppointmentHistoryUser'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AppointmentHistories]') AND [c].[name] = N'ChangedByUserId');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [AppointmentHistories] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [AppointmentHistories] ALTER COLUMN [ChangedByUserId] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202181436_AllowNullAppointmentHistoryUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202181436_AllowNullAppointmentHistoryUser', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202193917_AddProfessionalMedicalServices'
)
BEGIN
    CREATE TABLE [ProfessionalMedicalServices] (
        [ProfessionalId] int NOT NULL,
        [MedicalServiceId] int NOT NULL,
        CONSTRAINT [PK_ProfessionalMedicalServices] PRIMARY KEY ([ProfessionalId], [MedicalServiceId]),
        CONSTRAINT [FK_ProfessionalMedicalServices_MedicalServices_MedicalServiceId] FOREIGN KEY ([MedicalServiceId]) REFERENCES [MedicalServices] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProfessionalMedicalServices_Professionals_ProfessionalId] FOREIGN KEY ([ProfessionalId]) REFERENCES [Professionals] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202193917_AddProfessionalMedicalServices'
)
BEGIN
    CREATE INDEX [IX_ProfessionalMedicalServices_MedicalServiceId] ON [ProfessionalMedicalServices] ([MedicalServiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261202193917_AddProfessionalMedicalServices'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261202193917_AddProfessionalMedicalServices', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208155204_AddMedicalDocuments'
)
BEGIN
    CREATE TABLE [MedicalDocuments] (
        [Id] int NOT NULL IDENTITY,
        [ClinicalRecordId] int NOT NULL,
        [DocumentType] int NOT NULL,
        [Content] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_MedicalDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicalDocuments_ClinicalRecords_ClinicalRecordId] FOREIGN KEY ([ClinicalRecordId]) REFERENCES [ClinicalRecords] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208155204_AddMedicalDocuments'
)
BEGIN
    CREATE TABLE [MedicalPrescriptionItems] (
        [Id] int NOT NULL IDENTITY,
        [MedicalDocumentId] int NOT NULL,
        [Medication] nvarchar(200) NOT NULL,
        [Presentation] nvarchar(200) NULL,
        [Dosage] nvarchar(200) NOT NULL,
        [Frequency] nvarchar(200) NOT NULL,
        [Duration] nvarchar(200) NOT NULL,
        [Instructions] nvarchar(1000) NULL,
        CONSTRAINT [PK_MedicalPrescriptionItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicalPrescriptionItems_MedicalDocuments_MedicalDocumentId] FOREIGN KEY ([MedicalDocumentId]) REFERENCES [MedicalDocuments] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208155204_AddMedicalDocuments'
)
BEGIN
    CREATE INDEX [IX_MedicalDocuments_ClinicalRecordId] ON [MedicalDocuments] ([ClinicalRecordId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208155204_AddMedicalDocuments'
)
BEGIN
    CREATE INDEX [IX_MedicalPrescriptionItems_MedicalDocumentId] ON [MedicalPrescriptionItems] ([MedicalDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208155204_AddMedicalDocuments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208155204_AddMedicalDocuments', N'10.0.14');
END;

COMMIT;
GO

