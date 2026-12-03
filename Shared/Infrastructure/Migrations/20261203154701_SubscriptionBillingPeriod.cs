using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrioTrack.Api.Shared.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SubscriptionBillingPeriod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "period",
                table: "subscription_orders",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "month");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "period",
                table: "subscription_orders");
        }
    }
}
