using FluentMigrator;

namespace TemplateDotNetProject.Migrator.Migrations;

[Migration(202612011100)]
public class CreateAuthSchema : Migration
{
    public override void Up()
    {
        IfDatabase("postgresql")
            .Execute.Sql("CREATE EXTENSION IF NOT EXISTS \"pgcrypto\";");

        IfDatabase("postgresql")
            .Execute.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");

        if (!Schema.Table("Roles").Exists())
        {
            Create.Table("Roles")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()
                .WithColumn("PublicId").AsGuid().WithDefault(SystemMethods.NewGuid).NotNullable()
                .WithColumn("Name").AsString(512).NotNullable();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_Roles_Name")
                .OnTable("Roles")
                .OnColumn("Name").Ascending()
                .WithOptions().Unique();
        }

        if (!Schema.Table("Users").Exists())
        {
            Create.Table("Users")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()
                .WithColumn("PublicId").AsGuid().WithDefault(SystemMethods.NewGuid).NotNullable()
                .WithColumn("Email").AsString(512).NotNullable()
                .WithColumn("PublicNick").AsString(512).NotNullable()
                .WithColumn("FirstName").AsString(512).NotNullable()
                .WithColumn("LastName").AsString(512).NotNullable()
                .WithColumn("PasswordHash").AsString(4096).NotNullable()
                .WithColumn("IsEmailConfirmed").AsBoolean().NotNullable()
                .WithColumn("RoleId").AsInt64().NotNullable()
                .WithColumn("CreatedAtUtc").AsDateTime2().NotNullable()
                .WithColumn("ModifiedAtUtc").AsDateTime2().Nullable();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_Users_Email")
                .OnTable("Users")
                .OnColumn("Email").Ascending()
                .WithOptions().Unique();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_Users_PublicNick")
                .OnTable("Users")
                .OnColumn("PublicNick").Ascending()
                .WithOptions().Unique();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_Users_PublicId")
                .OnTable("Users")
                .OnColumn("PublicId").Ascending()
                .WithOptions().Unique();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.ForeignKey("FK_Users_RoleId")
                .FromTable("Users").ForeignColumn("RoleId")
                .ToTable("Roles").PrimaryColumn("Id")
                .OnDelete(System.Data.Rule.None);
        }

        if (!Schema.Table("RefreshTokens").Exists())
        {
            Create.Table("RefreshTokens")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()
                .WithColumn("PublicId").AsGuid().WithDefault(SystemMethods.NewGuid).NotNullable()
                .WithColumn("UserId").AsInt64().NotNullable()
                .WithColumn("TokenHash").AsString(64).NotNullable()
                .WithColumn("ExpiresAtUtc").AsDateTime2().NotNullable()
                .WithColumn("CreatedAtUtc").AsDateTime2().NotNullable()
                .WithColumn("RevokedAtUtc").AsDateTime2().Nullable()
                .WithColumn("ReplacedByTokenHash").AsString(64).Nullable()
                .WithColumn("CreatedByIp").AsString(64).Nullable()
                .WithColumn("UserAgent").AsString(512).Nullable();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_RefreshTokens_TokenHash")
                .OnTable("RefreshTokens")
                .OnColumn("TokenHash").Ascending()
                .WithOptions().Unique();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_RefreshTokens_UserId_RevokedAtUtc")
                .OnTable("RefreshTokens")
                .OnColumn("UserId").Ascending()
                .OnColumn("RevokedAtUtc").Ascending();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_RefreshTokens_ExpiresAtUtc")
                .OnTable("RefreshTokens")
                .OnColumn("ExpiresAtUtc").Ascending();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.ForeignKey("FK_RefreshTokens_UserId")
                .FromTable("RefreshTokens").ForeignColumn("UserId")
                .ToTable("Users").PrimaryColumn("Id")
                .OnDelete(System.Data.Rule.Cascade);
        }

        if (!Schema.Table("AuthTokens").Exists())
        {
            Create.Table("AuthTokens")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()
                .WithColumn("PublicId").AsGuid().WithDefault(SystemMethods.NewGuid).NotNullable()
                .WithColumn("UserId").AsInt64().NotNullable()
                .WithColumn("TokenHash").AsString(64).NotNullable()
                .WithColumn("Type").AsString(32).NotNullable()
                .WithColumn("ExpiresAtUtc").AsDateTime2().NotNullable()
                .WithColumn("CreatedAtUtc").AsDateTime2().NotNullable()
                .WithColumn("ConsumedAtUtc").AsDateTime2().Nullable();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_AuthTokens_TokenHash")
                .OnTable("AuthTokens")
                .OnColumn("TokenHash").Ascending()
                .WithOptions().Unique();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_AuthTokens_UserId_Type_ConsumedAtUtc")
                .OnTable("AuthTokens")
                .OnColumn("UserId").Ascending()
                .OnColumn("Type").Ascending()
                .OnColumn("ConsumedAtUtc").Ascending();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.Index("IX_AuthTokens_ExpiresAtUtc")
                .OnTable("AuthTokens")
                .OnColumn("ExpiresAtUtc").Ascending();

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Create.ForeignKey("FK_AuthTokens_UserId")
                .FromTable("AuthTokens").ForeignColumn("UserId")
                .ToTable("Users").PrimaryColumn("Id")
                .OnDelete(System.Data.Rule.Cascade);
        }
    }

    public override void Down()
    {
        if (Schema.Table("AuthTokens").Exists())
        {
            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_AuthTokens_TokenHash").OnTable("AuthTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_AuthTokens_UserId_Type_ConsumedAtUtc").OnTable("AuthTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_AuthTokens_ExpiresAtUtc").OnTable("AuthTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.ForeignKey("FK_AuthTokens_UserId").OnTable("AuthTokens");

            Delete.Table("AuthTokens");
        }

        if (Schema.Table("RefreshTokens").Exists())
        {
            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_RefreshTokens_TokenHash").OnTable("RefreshTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_RefreshTokens_UserId_RevokedAtUtc").OnTable("RefreshTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_RefreshTokens_ExpiresAtUtc").OnTable("RefreshTokens");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.ForeignKey("FK_RefreshTokens_UserId").OnTable("RefreshTokens");

            Delete.Table("RefreshTokens");
        }

        if (Schema.Table("Users").Exists())
        {
            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_Users_Email").OnTable("Users");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_Users_PublicNick").OnTable("Users");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_Users_PublicId").OnTable("Users");

            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.ForeignKey("FK_Users_RoleId").OnTable("Users");

            Delete.Table("Users");
        }

        if (Schema.Table("Roles").Exists())
        {
            IfDatabase("sqlserver", "postgresql", "mysql", "oracle")
                .Delete.Index("IX_Roles_Name").OnTable("Roles");

            Delete.Table("Roles");
        }
    }
}
