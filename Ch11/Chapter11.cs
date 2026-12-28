using System;

namespace Yesodot
{
    // פרק 11: מחלקות, מבוא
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

            // פרק 11: מחלקות, מבוא
            // example122();
            // example123();
            // example124();
            // example125();
            // example126();
            // example127();
            // example128();
            // example129();
        }

        // ==========================================================
        // פרק 11: מחלקות, מבוא
        // ==========================================================

        // דוגמה 122: בניית נקודות והדפסה
        // המחלקה היא התבנית, וכל נקודה שבונים ממנה היא עצם נפרד עם ערכים משלו.
        // הפעולה הבונה בלי פרמטרים יוצרת את ראשית הצירים.
        // כשמדפיסים נקודה, מודפסים הערכים שלה בתוך סוגריים.
        public static void example122()
        {
            Point p1 = new Point();
            Point p2 = new Point(3, 4);
            Point p3 = new Point(1.5, -2);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
            Console.WriteLine("p3: " + p3);
        }

        // דוגמה 123: קבלת הערכים של נקודה
        // התכונות של הנקודה פרטיות, ולכן אי אפשר לפנות אליהן ישירות מכאן.
        // כדי לקבל את הערכים משתמשים בפעולות שמחזירות אותם.
        public static void example123()
        {
            Point p = new Point(6, 2);

            double x = p.GetX();
            double y = p.GetY();

            Console.WriteLine("x = " + x);
            Console.WriteLine("y = " + y);
            Console.WriteLine("Sum: " + (x + y));
        }

        // דוגמה 124: שינוי הערכים של נקודה
        // הפעולות משנות את העצם הקיים, ולא נבנה עצם חדש.
        // בשינוי השני לוקחים את הערך הנוכחי, מוסיפים לו ושומרים בחזרה.
        public static void example124()
        {
            Point p = new Point(1, 2);
            Console.WriteLine("Before: " + p);

            p.SetX(8);
            Console.WriteLine("After SetX: " + p);

            p.SetY(p.GetY() + 5);
            Console.WriteLine("After SetY: " + p);
        }

        // דוגמה 125: השמה של נקודה לנקודה
        // ההשמה מעתיקה רק את ההפניה, ולכן שני המשתנים מפנים לאותו עצם.
        // שינוי דרך המשתנה השני נראה גם דרך המשתנה הראשון.
        public static void example125()
        {
            Point p1 = new Point(3, 4);
            Point p2 = p1;

            p2.SetX(10);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 126: העתקה של נקודה בעזרת פעולה בונה מעתיקה
        // נבנה עצם חדש עם אותם ערכים, ולכן יש שני עצמים נפרדים.
        // שינוי של ההעתק לא משפיע על המקור.
        // כדאי להשוות את הפלט לפלט של הדוגמה הקודמת.
        public static void example126()
        {
            Point p1 = new Point(3, 4);
            Point p2 = new Point(p1);

            p2.SetX(10);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 127: המרחק בין שתי נקודות
        // נקודה אחת מפעילה את הפעולה, והנקודה השנייה נשלחת כפרמטר.
        // המרחק זהה גם כשמחליפים ביניהן.
        public static void example127()
        {
            Point p1 = new Point(1, 1);
            Point p2 = new Point(4, 5);

            double d = p1.Distance(p2);

            Console.WriteLine("p1 to p2: " + d);
            Console.WriteLine("p2 to p1: " + p2.Distance(p1));
        }

        // דוגמה 128: אמצע הקטע בין שתי נקודות
        // הפעולה מחזירה נקודה חדשה, ולכן שומרים אותה במשתנה מסוג נקודה.
        // שתי הנקודות המקוריות לא משתנות.
        public static void example128()
        {
            Point p1 = new Point(2, 2);
            Point p2 = new Point(6, 4);

            Point middle = p1.Middle(p2);

            Console.WriteLine("Middle: " + middle);
            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 129: איזו נקודה קרובה יותר לראשית הצירים
        // התוכנית קולטת שתי נקודות ומשווה את המרחק של כל אחת מהראשית.
        public static void example129()
        {
            Console.WriteLine("Please insert x and y of the first point:");
            double x1 = double.Parse(Console.ReadLine());
            double y1 = double.Parse(Console.ReadLine());
            Point p1 = new Point(x1, y1);

            Console.WriteLine("Please insert x and y of the second point:");
            double x2 = double.Parse(Console.ReadLine());
            double y2 = double.Parse(Console.ReadLine());
            Point p2 = new Point(x2, y2);

            Point origin = new Point();
            double d1 = p1.Distance(origin);
            double d2 = p2.Distance(origin);

            if (d1 < d2)
            {
                Console.WriteLine(p1 + " is closer to the origin");
            }
            else if (d2 < d1)
            {
                Console.WriteLine(p2 + " is closer to the origin");
            }
            else
            {
                Console.WriteLine("The distances are equal");
            }
        }
    }
}
