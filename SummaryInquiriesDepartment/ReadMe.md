# SummaryInquiriesDepartment API

## תיאור כללי

פרויקט זה הוא API לניהול פניות ציבור ודוחות מחלקות, מבוסס על **.NET Core**.  
המערכת מאפשרת ניהול פניות, הפקת דוחות חודשיים והשוואות מול חודשים קודמים ושנה שעברה.

---

## מבנה הפרויקט

├── SummaryInquiriesDepartmentData
│ ├── AppDbContext.cs # קונטקסט Entity Framework
│ ├── Models/ # ישויות בסיס נתונים (Inquiry, Department)
│ └── DTO/ # אובייקטים להעברת נתונים (DepartmentReportDto)
│
├── SummaryInquiriesDepartmentService
│ ├── InquiryService.cs # לוגיקה לניהול פניות
│ ├── DepartmentService.cs # לוגיקה לניהול מחלקות
│ └── ReportService.cs # לוגיקה להפקת דוחות
│
└── SummaryInquiriesDepartmentServer
│├── Controllers/ # חשיפת API (Inquiries, Departments, Reports)
│├── Program.cs # Bootstrap וקונפיגורציה
│├── appsettings.json # הגדרות סביבה וקונפיגורציה
│└── SummaryInquiriesDepartmentServer.sIn
└── ReadMe.md

---

## ארכיטקטורה ושיטת בנייה

הפרויקט בנוי בשכבות (Layered Architecture):

- **Data** – ORM באמצעות Entity Framework Core, ישויות ו־DTOs.
- **Services** – שכבת לוגיקה עסקית, אחראית על ניהול נתונים ודוחות.
- **API** – חשיפה כ־REST API, כולל Controllers, Routing, Swagger.

**יתרונות:**

- הפרדה ברורה בין שכבות.
- אפשרות לבדיקות יחידה ולתחזוקה פשוטה.
- ניתן להחליף בסיס נתונים או שכבת שירותים בלי לשנות את ה־API.

**חסרונות:**

- קוד מעט ארוך יותר בפרויקטים קטנים.
- נדרשת הגדרת תלות (DI) בין השכבות.

---

## אבטחה

- שימוש ב־HTTPS כברירת מחדל.
- Authentication & Authorization (JWT / Identity) – ניתן להוסיף לפי הצורך.
- אחסון סודות (מחרוזות חיבור) באמצעות **User Secrets** או **Azure Key Vault**.
- שימוש ב־LINQ ב־Entity Framework למניעת SQL Injection.
- הגדרת CORS להרשאת דומיינים ספציפיים בלבד.

---

## טיפול בשגיאות

- שימוש ב־Middleware ל־Global Exception Handling.
- החזרת Response אחיד עם Status + Message.
- רישום לוגים עם `ILogger` / Serilog.

---

## מנגנוני קישור (Dependency Injection)

- שימוש ב־DI Container המובנה ב־.NET Core.
- הזרקה ב־Program.cs:

  builder.Services.AddScoped<InquiryService>();
  builder.Services.AddScoped<DepartmentService>();
  builder.Services.AddScoped<ReportService>();
  קרוס דומיין (CORS)
  הגדרת CORS ב־Program.cs:

builder.Services.AddCors(options =>
{
options.AddPolicy("AllowAngular",
policy => policy
.AllowAnyOrigin()  
 .AllowAnyHeader()
.AllowAnyMethod());
});
שימוש במדיניות:

app.UseCors("AllowSpecificOrigins");
הוראות התקנה והפעלה
דרישות מוקדמות
.NET 7 SDK (או גרסה עדכנית).

SQL Server.

התקנה
bash
Copy code
git clone https://github.com/chava-p/InquiriesApp.git
cd PublicRequests
dotnet restore
dotnet build
הפעלת מיגרציות
bash
Copy code
cd PublicRequests.Api
dotnet ef database update
הרצת השרת
bash
Copy code
dotnet run --project SummaryInquiriesDepartmentServer
גישה ל־API
ברירת מחדל – https://localhost:4471/swagger

כלי עזר
Swagger/OpenAPI – תיעוד אוטומטי ל־API.

Health Checks – בדיקת מצב שירות.

Docker – ניתן להוסיף Dockerfile לפריסה מהירה.
