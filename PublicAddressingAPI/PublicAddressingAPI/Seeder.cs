using Bogus;
using PublicAddressingAPI.Models;

public static class Seeder
{
    public static void SeedDatabase(PublicAddressingDBContext context, int numberOfRecords )
    {
        // אם כבר קיימות רשומות, לא מבצעים Seed
        if (context.PublicAddressings.Any())
        {
            Console.WriteLine("Database already seeded.");
            return;
        }

        var random = new Random();

        // רשימת שמות עבריים לדוגמה
        var hebrewNames = new[]
        {
             "דני כהן", "שרה לוי", "יוסי ישראלי", "רונית פרידמן", "משה מזרחי",
    "מיכל ברק", "אביגיל צור", "אבי רוזנברג", "נועה סגל", "אלי גולן",
    "יעל נוימן", "אורי רוזן", "דבורה ליכטמן", "גילי רייכמן", "חנה שטרן",
    "נעם לוי", "רועי פרידמן", "ליטל ישראלי", "טל ברק", "מרים כהן",
    "דוד מזרחי", "שירה פורת", "איתן לוי", "נעמה רוזנברג", "יונתן גולן",
    "ליאת שפר", "אריאל כץ", "רבקה רימון", "מאיה רוזן", "עידן לוי",
    "עדי פרידמן", "נבו ברק", "תמר שוורץ", "אלונה כהן", "עומר ישראלי",
    "מיקה ליכטמן", "גיא רוזנברג", "דנה שפר", "שי מזרחי", "רונה גולן",
    "ליאן פורת", "אלעד כהן", "נועה ישראלי", "דניאל ברק", "שרה רימון",
    "אורי לוי", "אביב פרידמן", "יואב גולן", "רות שוורץ", "ניקול ליכטמן"
        };

        // יצירת רשימת תאריכים רנדומליים בתוך 5 השנים האחרונות
        var startDate = DateTime.Now.AddYears(-5);
        var randomDates = new List<DateTime>();
        for (int i = 0; i < numberOfRecords; i++)
        {
            int range = (DateTime.Now - startDate).Days;
            var date = startDate.AddDays(random.Next(range))
                                .AddHours(random.Next(0, 24))
                                .AddMinutes(random.Next(0, 60));
            randomDates.Add(date);
        }
        randomDates.Sort((a, b) => a.CompareTo(b));

        // שימוש ב-Bogus ליתר השדות
        var faker = new Faker<PublicAddressing>()
            .RuleFor(p => p.AddresserPhone, f => $"05{f.Random.Number(0, 8)}{f.Random.Number(1000000, 9999999)}")
            .RuleFor(p => p.AddresserEmail, f => f.Internet.Email())
            .RuleFor(p => p.Description, f => "תיאור בקשה ממשרד " + f.Lorem.Word());

        var records = new List<PublicAddressing>();

        for (int i = 0; i < numberOfRecords; i++)
        {
            var record = faker.Generate();
            record.AddresserName = hebrewNames[random.Next(hebrewNames.Length)]; // שם בעברית
            record.CreateDate = randomDates[i]; // תאריך בסדר יורד
            record.UnitId = random.Next(1, 61); // יחידה 1-60

            records.Add(record);
        }

        context.PublicAddressings.AddRange(records);
        context.SaveChanges();
        Console.WriteLine($"{numberOfRecords} records added to the database.");
    }

}
