using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261201072141_InitDb4 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Name",
            table: "SecurityDevices",
            newName: "DeviceName");

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "DateTimeActed",
            table: "AuditEvents",
            type: "datetimeoffset",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<Guid>(
            name: "ActionId",
            table: "AuditEvents",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(300)",
            oldMaxLength: 300);

        migrationBuilder.AlterColumn<Guid>(
            name: "ActedDeviceId",
            table: "AuditEvents",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(300)",
            oldMaxLength: 300);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DeviceName",
            table: "SecurityDevices",
            newName: "Name");

        migrationBuilder.AlterColumn<string>(
            name: "DateTimeActed",
            table: "AuditEvents",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(DateTimeOffset),
            oldType: "datetimeoffset");

        migrationBuilder.AlterColumn<string>(
            name: "ActionId",
            table: "AuditEvents",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AlterColumn<string>(
            name: "ActedDeviceId",
            table: "AuditEvents",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");
    }
}
