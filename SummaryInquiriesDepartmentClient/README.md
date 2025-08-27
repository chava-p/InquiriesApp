# SummaryInquiriesDepartmentClient

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 19.2.15.

## 📌 Project Overview

אפליקציית Angular שמתקשרת מול API קיים.  
האפליקציה כוללת:

- טופס פניות עם שדות: שם, טלפון, אימייל, מחלקה, תיאור הפנייה וכפתור שליחה.
- דף דוחות המציג סיכום חודשי של פניות לכל מחלקה, בהתבסס על Stored Procedure מהשרת.
- ניווט בין שלבים (פניות ↔ דוחות) בעזרת פס התקדמות (`steps-bar`).
- עיצוב רספונסיבי מלא עם **Angular Material** כדי להתאים גם לניידים.

## 🏗 Components & Services

- **app.component** – אחראי על הניווט והצגת השלבים.
- **inquiries-form.component** – טופס פניות (שליחה ל־API, ולידציה, הודעות SnackBar).
- **reports.component** – מציג דוחות חודשיים לפי נתוני השרת.
- **Services**:
  - `InquiriesService` – ניהול פניות.
  - `DepartmentsService` – טעינת רשימת מחלקות.
  - `ReportsService` – קריאה ל־Stored Procedure.
  - `MasterService` – ניהול מצב כללי (שלב נוכחי).

## ⚙️ Challenges & Solutions

- **שמירת נתונים ל־API** – התמודדתי עם טיפול בשגיאות והצגתן למשתמש.
- **טעינת מחלקות דינמית** – שימוש ב־Observable ו־ChangeDetectorRef לעדכון ה־UI.
- **ממשק משתמש רספונסיבי** – שימוש ב־Angular Material ל־Forms, Cards, Selects, SnackBars.
- **בקרת שלבים (Steps Bar)** – עדכון ויזואלי ודינמי בין טופס לדוחות.

## 📦 Version Choice

- נבחרה **Angular 19** בזכות התמיכה ב־Standalone Components וכלי פיתוח עדכניים.
- **Angular Material** נבחר ל־UI עקב ספרייה מוכנה, נוחה ורספונסיבית.

## 🚀 Deployment

1. להריץ build:
   ```bash
   ng build --configuration production
   ```
2. קבצי ההפצה נמצאים תחת:
   dist/SummaryInquiriesDepartmentClient
3. ניתן לפרוס לשרת סטטי (IIS, Apache, Nginx, Firebase Hosting וכדו').

## 🧪 Testing

- להריץ טסטים יחידתיים:
  ng test
- להריץ טסטים מקצה לקצה (e2e):
  ng e2e

## 🔧 Development server

להריץ שרת פיתוח מקומי:
ng serve
ולגלוש ל־http://localhost:4200/.

## 📖 Angular CLI Resources

למידע נוסף: Angular CLI Overview and Command Reference
