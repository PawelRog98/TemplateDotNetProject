using FluentMigrator;

namespace TemplateDotNetProject.Migrator.Migrations;

/// <summary>
/// Baseline roles are part of the schema, not application seeding. This makes
/// registration work even when SEED_DATA is disabled.
/// </summary>
[Migration(202612011300)]
public class SeedDefaultRoles : Migration
{
    public override void Up()
    {
        Execute.Sql("""
            INSERT INTO "Roles" ("PublicId", "Name")
            SELECT gen_random_uuid(), 'Administrator'
            WHERE NOT EXISTS (SELECT 1 FROM "Roles" WHERE "Name" = 'Administrator');

            INSERT INTO "Roles" ("PublicId", "Name")
            SELECT gen_random_uuid(), 'User'
            WHERE NOT EXISTS (SELECT 1 FROM "Roles" WHERE "Name" = 'User');
            """);
    }

    public override void Down()
    {
        Execute.Sql("""
            DELETE FROM "Roles"
            WHERE "Name" IN ('Administrator', 'User')
              AND NOT EXISTS (
                  SELECT 1 FROM "Users" WHERE "Users"."RoleId" = "Roles"."Id"
              );
            """);
    }
}
