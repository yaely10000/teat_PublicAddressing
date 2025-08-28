using Microsoft.EntityFrameworkCore;

namespace PublicAddressingAPI.Models
{
    public class PublicAddressingDBContext : DbContext
    {
        public PublicAddressingDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<PublicAddressing> PublicAddressings { get; set; }
        public DbSet<Unit> Units { get; set; }

        public DbSet<UnitReportDto> UnitReport { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data – מיידי
            modelBuilder.Entity<Unit>().HasData(
                new Unit { UnitID = 1, Title = "אגף בכיר חירום, ביטחון, מידע וסייבר" },
                new Unit { UnitID = 2, Title = "אגף בכיר טכנולוגיות דיגיטליות ומידע" },
                new Unit { UnitID = 3, Title = "אגף בכיר שירות" },
                new Unit { UnitID = 4, Title = "אגף בכיר תקציבים, כלכלה, פיקוח ובקרה" },
                new Unit { UnitID = 5, Title = "אגף דוברות, הסברה ותקשורת" },
                new Unit { UnitID = 6, Title = "אגף הכספים" },
                new Unit { UnitID = 7, Title = "אגף שומת מקרקעין (השמאי הממשלתי)" },
                new Unit { UnitID = 8, Title = "ביקורת פנימית" },
                new Unit { UnitID = 9, Title = "בתי הדין הדתיים הדרוזיים בישראל" },
                new Unit { UnitID = 10, Title = "בתי הדין השרעיים" },
                new Unit { UnitID = 11, Title = "בתי הדין לאוכלוסין והגירה" },
                new Unit { UnitID = 12, Title = "האפוטרופוס הכללי והממונה על ענייני ירושה" },
                new Unit { UnitID = 13, Title = "היועצת המשפטית לממשלה" },
                new Unit { UnitID = 14, Title = "החטיבה החברתית" },
                new Unit { UnitID = 15, Title = "היחידה הממשלתית לחופש המידע" },
                new Unit { UnitID = 16, Title = "היחידה לאסדרת מקצוע הביקורת הפנימית" },
                new Unit { UnitID = 17, Title = "היחידה הממשלתית לתיאום המאבק בגזענות" },
                new Unit { UnitID = 18, Title = "היחידה לבירור תלונות נחקרים (מבת\"ן)" },
                new Unit { UnitID = 19, Title = "היחידה לקשרי חוץ" },
                new Unit { UnitID = 20, Title = "לשכת היועצת המשפטית למשרד המשפטים" },
                new Unit { UnitID = 21, Title = "המועצה להגנת הפרטיות" },
                new Unit { UnitID = 22, Title = "הממונה המשרדי למניעת גזענות" },
                new Unit { UnitID = 23, Title = "המכון להכשרה משפטית" },
                new Unit { UnitID = 24, Title = "היחידה להעמדת מידע לציבור (חופש המידע)" },
                new Unit { UnitID = 25, Title = "הממונה על הביקורת על מידע פלילי" },
                new Unit { UnitID = 26, Title = "הממונה על הליכי חדלות פירעון ושיקום כלכלי" },
                new Unit { UnitID = 27, Title = "המנהל הכללי" },
                new Unit { UnitID = 28, Title = "הסניגוריה הציבורית" },
                new Unit { UnitID = 29, Title = "הרשות לאיסור הלבנת הון ומימון טרור" },
                new Unit { UnitID = 30, Title = "הרשות להגנת הפרטיות" },
                new Unit { UnitID = 31, Title = "הרשות לרישום והסדר זכויות מקרקעין" },
                new Unit { UnitID = 32, Title = "ועדת עזבונות" },
                new Unit { UnitID = 33, Title = "ועדת ערר לענייני קורונה וחרבות ברזל – מסלול ארצי" },
                new Unit { UnitID = 34, Title = "חטיבת תכנון מדיניות ואסטרטגיה" },
                new Unit { UnitID = 35, Title = "חטיבת תפעול ולוגיסטיקה" },
                new Unit { UnitID = 36, Title = "ייעוץ וחקיקה" },
                new Unit { UnitID = 37, Title = "מחלקת חנינות" },
                new Unit { UnitID = 38, Title = "מחלקת תרגום אמנות בין-לאומיות" },
                new Unit { UnitID = 39, Title = "פניות הציבור" },
                new Unit { UnitID = 40, Title = "ועדה לעניין הגנה משפטית" },
                new Unit { UnitID = 41, Title = "גמלאים" },
                new Unit { UnitID = 42, Title = "רשם הזוגיות והיחידה לענייני עדות דתיות" },
                new Unit { UnitID = 43, Title = "הממונה על העזרה המשפטית" },
                new Unit { UnitID = 44, Title = "נציבות שוויון זכויות לאנשים עם מוגבלות" },
                new Unit { UnitID = 45, Title = "נציבות תלונות הציבור על מייצגי המדינה בערכאות (נת\"ם)" },
                new Unit { UnitID = 46, Title = "רשומות בערבית" },
                new Unit { UnitID = 47, Title = "תמיכות המדינה במוסדות ציבור" },
                new Unit { UnitID = 48, Title = "בית הדין לעניין שירות התעסוקה – קורונה" },
                new Unit { UnitID = 49, Title = "התביעה המשמעתית של בעלי מקצועות מורשים" },
                new Unit { UnitID = 50, Title = "הממונה על נותני שירות עסקי" },
                new Unit { UnitID = 51, Title = "חטיבת ההון האנושי" },
                new Unit { UnitID = 52, Title = "האגף לאסדרת מקצועות (מנהלת היחידות המקצועיות)" },
                new Unit { UnitID = 53, Title = "משפט עברי" },
                new Unit { UnitID = 54, Title = "נציבות תלונות הציבור על שופטים" },
                new Unit { UnitID = 55, Title = "סיוע משפטי" },
                new Unit { UnitID = 56, Title = "פרקליטות המדינה" },
                new Unit { UnitID = 57, Title = "רשומות" },
                new Unit { UnitID = 58, Title = "רשות הפטנטים" },
                new Unit { UnitID = 59, Title = "רשות התאגידים" },
                new Unit { UnitID = 60, Title = "שר המשפטים" }
            );

            modelBuilder.Entity<UnitReportDto>().HasNoKey();
        }
    }
}
