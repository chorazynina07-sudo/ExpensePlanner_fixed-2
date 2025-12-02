using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensePlanner_fixed_2.Migrations
{
    public partial class FixNullableWarnings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration was neutralized because adding a non-constant default column (CURRENT_TIMESTAMP)
            // caused SQLite ALTER TABLE to fail. If you want to add CreatedAt to AspNetUsers, create
            // a proper migration that adds a nullable column and backfills values.
            // The real migration content was removed to avoid runtime failures.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // This migration was neutralized because adding a non-constant default column (CURRENT_TIMESTAMP)
            // caused SQLite ALTER TABLE to fail. If you want to add CreatedAt to AspNetUsers, create
            // a proper migration that adds a nullable column and backfills values.
            // The real migration content was removed to avoid runtime failures.
        }
    }
}
