using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PublicAddressingAPI.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    UnitID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.UnitID);
                });

            migrationBuilder.CreateTable(
                name: "PublicAddressings",
                columns: table => new
                {
                    PublicAddressingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AddresserName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    AddresserPhone = table.Column<string>(type: "varchar(10)", nullable: false),
                    AddresserEmail = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicAddressings", x => x.PublicAddressingId);
                    table.ForeignKey(
                        name: "FK_PublicAddressings_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "UnitID", "Title" },
                values: new object[,]
                {
                    { 1, "אגף בכיר חירום, ביטחון, מידע וסייבר" },
                    { 2, "אגף בכיר טכנולוגיות דיגיטליות ומידע" },
                    { 3, "אגף בכיר שירות" },
                    { 4, "אגף בכיר תקציבים, כלכלה, פיקוח ובקרה" },
                    { 5, "אגף דוברות, הסברה ותקשורת" },
                    { 6, "אגף הכספים" },
                    { 7, "אגף שומת מקרקעין (השמאי הממשלתי)" },
                    { 8, "ביקורת פנימית" },
                    { 9, "בתי הדין הדתיים הדרוזיים בישראל" },
                    { 10, "בתי הדין השרעיים" },
                    { 11, "בתי הדין לאוכלוסין והגירה" },
                    { 12, "האפוטרופוס הכללי והממונה על ענייני ירושה" },
                    { 13, "היועצת המשפטית לממשלה" },
                    { 14, "החטיבה החברתית" },
                    { 15, "היחידה הממשלתית לחופש המידע" },
                    { 16, "היחידה לאסדרת מקצוע הביקורת הפנימית" },
                    { 17, "היחידה הממשלתית לתיאום המאבק בגזענות" },
                    { 18, "היחידה לבירור תלונות נחקרים (מבת\"ן)" },
                    { 19, "היחידה לקשרי חוץ" },
                    { 20, "לשכת היועצת המשפטית למשרד המשפטים" },
                    { 21, "המועצה להגנת הפרטיות" },
                    { 22, "הממונה המשרדי למניעת גזענות" },
                    { 23, "המכון להכשרה משפטית" },
                    { 24, "היחידה להעמדת מידע לציבור (חופש המידע)" },
                    { 25, "הממונה על הביקורת על מידע פלילי" },
                    { 26, "הממונה על הליכי חדלות פירעון ושיקום כלכלי" },
                    { 27, "המנהל הכללי" },
                    { 28, "הסניגוריה הציבורית" },
                    { 29, "הרשות לאיסור הלבנת הון ומימון טרור" },
                    { 30, "הרשות להגנת הפרטיות" },
                    { 31, "הרשות לרישום והסדר זכויות מקרקעין" },
                    { 32, "ועדת עזבונות" },
                    { 33, "ועדת ערר לענייני קורונה וחרבות ברזל – מסלול ארצי" },
                    { 34, "חטיבת תכנון מדיניות ואסטרטגיה" },
                    { 35, "חטיבת תפעול ולוגיסטיקה" },
                    { 36, "ייעוץ וחקיקה" },
                    { 37, "מחלקת חנינות" },
                    { 38, "מחלקת תרגום אמנות בין-לאומיות" },
                    { 39, "פניות הציבור" },
                    { 40, "ועדה לעניין הגנה משפטית" },
                    { 41, "גמלאים" },
                    { 42, "רשם הזוגיות והיחידה לענייני עדות דתיות" }
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "UnitID", "Title" },
                values: new object[,]
                {
                    { 43, "הממונה על העזרה המשפטית" },
                    { 44, "נציבות שוויון זכויות לאנשים עם מוגבלות" },
                    { 45, "נציבות תלונות הציבור על מייצגי המדינה בערכאות (נת\"ם)" },
                    { 46, "רשומות בערבית" },
                    { 47, "תמיכות המדינה במוסדות ציבור" },
                    { 48, "בית הדין לעניין שירות התעסוקה – קורונה" },
                    { 49, "התביעה המשמעתית של בעלי מקצועות מורשים" },
                    { 50, "הממונה על נותני שירות עסקי" },
                    { 51, "חטיבת ההון האנושי" },
                    { 52, "האגף לאסדרת מקצועות (מנהלת היחידות המקצועיות)" },
                    { 53, "משפט עברי" },
                    { 54, "נציבות תלונות הציבור על שופטים" },
                    { 55, "סיוע משפטי" },
                    { 56, "פרקליטות המדינה" },
                    { 57, "רשומות" },
                    { 58, "רשות הפטנטים" },
                    { 59, "רשות התאגידים" },
                    { 60, "שר המשפטים" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublicAddressings_UnitId",
                table: "PublicAddressings",
                column: "UnitId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PublicAddressings");

            migrationBuilder.DropTable(
                name: "Units");
        }
    }
}
