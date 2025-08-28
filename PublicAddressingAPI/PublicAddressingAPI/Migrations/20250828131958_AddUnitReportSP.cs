using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PublicAddressingAPI.Migrations
{
    public partial class AddUnitReportSP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sp = @"
                CREATE PROCEDURE dbo.GetUnitReport
                AS
                BEGIN
                    SET NOCOUNT ON;

                    DECLARE @CurrentMonthStart DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
                    DECLARE @PrevMonthStart DATE = DATEADD(MONTH, -1, @CurrentMonthStart);
                    DECLARE @PrevYearSameMonthStart DATE = DATEADD(YEAR, -1, @CurrentMonthStart);

                    DECLARE @NextMonthStart DATE = DATEADD(MONTH, 1, @CurrentMonthStart);

                    SELECT
                        UnitID,
                        SUM(CASE WHEN CreateDate >= @CurrentMonthStart AND CreateDate < @NextMonthStart THEN 1 ELSE 0 END) AS CurrentMonthCount,
                        SUM(CASE WHEN CreateDate >= @PrevMonthStart AND CreateDate < @CurrentMonthStart THEN 1 ELSE 0 END) AS PreviousMonthCount,
                        SUM(CASE WHEN CreateDate >= @PrevYearSameMonthStart AND CreateDate < DATEADD(MONTH, 1, @PrevYearSameMonthStart) THEN 1 ELSE 0 END) AS SameMonthLastYearCount
                    FROM PublicAddressings
                    GROUP BY UnitID
                    ORDER BY UnitID;
                END";

            migrationBuilder.Sql(sp);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.GetUnitReport");
        }
    }
}
