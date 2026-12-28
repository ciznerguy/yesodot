using System;

namespace Yesodot
{
    // פרק 11א: מחלקות ועצמים, מבוא
    // כדי להריץ דוגמה מהקובץ הזה:
    // בקובץ הראשי יש להסיר את סימן ההערה מהשורה של הקובץ הזה,
    // ובפעולת ההרצה שלמטה יש להסיר את סימן ההערה מהדוגמה הרצויה.
    // כל הדוגמאות משתמשות במחלקה נקודה, שנמצאת בקובץ נפרד באותה תיקייה.
    internal static class Chapter11
    {
        // פעולת ההרצה של הקובץ
        public static void Run()
        {
            // יש להסיר את סימן ההערה מהדוגמה שרוצים להריץ

            // פרק 11א: מחלקות ועצמים, מבוא
            // example122();
            // example123();
            // example124();
            // example125();
            // example126();
        }

        // ==========================================================
        // פרק 11א: מחלקות ועצמים, מבוא
        // ==========================================================

        // דוגמה 122: בניית נקודות והדפסה
        // המחלקה היא התבנית, וכל נקודה שבונים ממנה היא עצם נפרד עם ערכים משלו.
        // כשמדפיסים נקודה, מודפסים הערכים שלה בתוך סוגריים.
        public static void example122()
        {
            Point p1 = new Point(3, 4);
            Point p2 = new Point(6, 2);
            Point p3 = new Point(1.5, -2);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
            Console.WriteLine("p3: " + p3);
        }

        // דוגמה 123: השמה של נקודה לנקודה
        // ההשמה מעתיקה רק את ההפניה, ולכן שני המשתנים מפנים לאותו עצם.
        // שינוי דרך המשתנה השני נראה גם דרך המשתנה הראשון.
        public static void example123()
        {
            Point p1 = new Point(3, 4);
            Point p2 = p1;

            p2.SetX(10);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 124: העתקה של נקודה בעזרת פעולה בונה מעתיקה
        // נבנה עצם חדש עם אותם ערכים, ולכן יש שני עצמים נפרדים.
        // שינוי של ההעתק לא משפיע על המקור.
        // כדאי להשוות את הפלט לפלט של הדוגמה הקודמת.
        public static void example124()
        {
            Point p1 = new Point(3, 4);
            Point p2 = new Point(p1);

            p2.SetX(10);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 125: המרחק בין שתי נקודות
        // נקודה אחת מפעילה את הפעולה, והנקודה השנייה נשלחת כפרמטר.
        // המרחק זהה גם כשמחליפים ביניהן.
        public static void example125()
        {
            Point p1 = new Point(1, 1);
            Point p2 = new Point(4, 5);

            double d = p1.Distance(p2);

            Console.WriteLine("p1 to p2: " + d);
            Console.WriteLine("p2 to p1: " + p2.Distance(p1));
        }

        // דוגמה 126: אמצע הקטע בין שתי נקודות
        // הפעולה מחזירה נקודה חדשה, ולכן שומרים אותה במשתנה מסוג נקודה.
        // שתי הנקודות המקוריות לא משתנות.
        public static void example126()
        {
            Point p1 = new Point(2, 2);
            Point p2 = new Point(6, 4);

            Point middle = p1.Middle(p2);

            Console.WriteLine("Middle: " + middle);
            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }
    }
}
