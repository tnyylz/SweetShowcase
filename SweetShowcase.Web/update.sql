BEGIN TRANSACTION;
ALTER TABLE [HeroSections] ADD [MobileBackgroundImageUrl] nvarchar(max) NULL;

UPDATE [HeroSections] SET [MobileBackgroundImageUrl] = NULL
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260923123426_AddMobileHeroImage', N'9.0.0');

ALTER TABLE [Sweets] ADD [Slug] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260923124802_AddSweetSlug', N'9.0.0');

ALTER TABLE [Sweets] ADD [ViewCount] int NOT NULL DEFAULT 0;

CREATE TABLE [DailyVisits] (
    [Id] int NOT NULL IDENTITY,
    [Date] date NOT NULL,
    [VisitCount] int NOT NULL,
    CONSTRAINT [PK_DailyVisits] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260923134706_AddAnalytics', N'9.0.0');

COMMIT;
GO

