using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReservationSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAvailableResourcesProcedure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE GetAvailableResources
    @StartTime DATETIME2,
    @EndTime   DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.Id AS ResourceId,
        r.Name,
        rt.Name AS ResourceType,
        r.MaxConcurrentUsage
    FROM Resources r
    INNER JOIN ResourceTypes rt ON r.ResourceTypeId = rt.Id
    WHERE NOT EXISTS (
        SELECT 1
        FROM Reservations rv
        WHERE rv.ResourceId = r.Id
          AND rv.Status = 1   -- Active
          AND rv.StartTime < @EndTime
          AND @StartTime < rv.EndTime
    );
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS GetAvailableResources");
        }

    }
}
