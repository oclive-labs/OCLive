using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OCLive.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase().Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "users",
                    columns: table => new
                    {
                        id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                        username = table.Column<string>(
                            type: "varchar(64)",
                            maxLength: 64,
                            nullable: false
                        ),
                        email = table.Column<string>(
                            type: "varchar(254)",
                            maxLength: 254,
                            nullable: true
                        ),
                        email_verified_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: true
                        ),
                        status = table.Column<byte>(
                            type: "tinyint unsigned",
                            nullable: false,
                            defaultValue: (byte)0
                        ),
                        last_login_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: true
                        ),
                        created_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: false,
                            defaultValueSql: "CURRENT_TIMESTAMP(6)"
                        ),
                        updated_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: false,
                            defaultValueSql: "CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)"
                        ),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_users", x => x.id);
                    }
                )
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "password_credentials",
                    columns: table => new
                    {
                        id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                        user_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                        password_hash = table.Column<string>(
                            type: "varchar(512)",
                            maxLength: 512,
                            nullable: false
                        ),
                        password_changed_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: false,
                            defaultValueSql: "CURRENT_TIMESTAMP(6)"
                        ),
                        must_change_password = table.Column<bool>(
                            type: "boolean(1)",
                            nullable: false,
                            defaultValue: false
                        ),
                        is_current = table.Column<bool>(
                            type: "boolean(1)",
                            nullable: false,
                            defaultValue: true
                        ),
                        created_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: false,
                            defaultValueSql: "CURRENT_TIMESTAMP(6)"
                        ),
                        updated_at = table.Column<DateTime>(
                            type: "datetime(6)",
                            precision: 6,
                            nullable: false,
                            defaultValueSql: "CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)"
                        ),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_password_credentials", x => x.id);
                        table.ForeignKey(
                            name: "FK_password_credentials_user",
                            column: x => x.user_id,
                            principalTable: "users",
                            principalColumn: "id",
                            onDelete: ReferentialAction.Cascade
                        );
                    }
                )
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_password_credentials_user_current",
                table: "password_credentials",
                columns: new[] { "user_id", "is_current" }
            );

            migrationBuilder.CreateIndex(name: "ix_users_status", table: "users", column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_users_email",
                table: "users",
                column: "email",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ux_users_username",
                table: "users",
                column: "username",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "password_credentials");

            migrationBuilder.DropTable(name: "users");
        }
    }
}
