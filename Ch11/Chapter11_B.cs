using System;

namespace Yesodot
{
    // פרק 11ב: פעולות בונות, גט וסט
    // כדי להריץ דוגמה מהקובץ הזה:
    // בקובץ הראשי יש להסיר את סימן ההערה מהשורה של הקובץ הזה,
    // ובפעולת ההרצה שלמטה יש להסיר את סימן ההערה מהדוגמה הרצויה.
    // כל הדוגמאות משתמשות במחלקה נקודה, שנמצאת בקובץ נפרד באותה תיקייה.
    internal static class Chapter11_B
    {
        // פעולת ההרצה של הקובץ
        public static void Run()
        {
            // יש להסיר את סימן ההערה מהדוגמה שרוצים להריץ

            // פרק 11ב: פעולות בונות, גט וסט
            // example127();
            // example128();
            // example129();
            // example130();
            // example131();
            // example132();
        }

        // ==========================================================
        // פרק 11ב: פעולות בונות, גט וסט
        // ==========================================================

        // דוגמה 127: פעולה בונה ריקה
        // הנקודה הראשונה נבנית בלי לשלוח ערכים, ולכן היא ראשית הצירים.
        // הנקודה השנייה נבנית עם הערכים שנשלחו.
        public static void example127()
        {
            Point p1 = new Point();
            Point p2 = new Point(6, 2);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
        }

        // דוגמה 128: קבלת הערכים של נקודה
        // התכונות של הנקודה פרטיות, ולכן אי אפשר לפנות אליהן ישירות מכאן.
        // כדי לקבל את הערכים משתמשים בפעולות שמחזירות אותם.
        public static void example128()
        {
            Point p = new Point(6, 2);

            double x = p.GetX();
            double y = p.GetY();

            Console.WriteLine("x = " + x);
            Console.WriteLine("y = " + y);
            Console.WriteLine("Sum: " + (x + y));
        }

        // דוגמה 129: שינוי הערכים של נקודה
        // הפעולות משנות את העצם הקיים, ולא נבנה עצם חדש.
        // בשינוי השני לוקחים את הערך הנוכחי, מוסיפים לו ושומרים בחזרה.
        public static void example129()
        {
            Point p = new Point(1, 2);
            Console.WriteLine("Before: " + p);

            p.SetX(8);
            Console.WriteLine("After SetX: " + p);

            p.SetY(p.GetY() + 5);
            Console.WriteLine("After SetY: " + p);
        }

        // דוגמה 130: בנייה ריקה, ואחר כך מילוי הערכים
        // הנקודה מתחילה בראשית הצירים, והפעולות משנות את הערכים שלה.
        // התוצאה זהה לבניית נקודה עם שני הערכים.
        public static void example130()
        {
            Point p = new Point();
            Console.WriteLine("Start: " + p);

            p.SetX(6);
            p.SetY(2);
            Console.WriteLine("After Set: " + p);
        }

        // דוגמה 131: שתי דרכים להעתיק נקודה
        // בדרך הראשונה מקבלים את הערכים ושולחים אותם לפעולה הבונה.
        // בדרך השנייה הפעולה הבונה המעתיקה עושה זאת בעצמה.
        // בשתי הדרכים נבנה עצם נפרד, ולכן שינוי של ההעתק לא משפיע על המקור.
        public static void example131()
        {
            Point p1 = new Point(3, 4);
            Point p2 = new Point(p1.GetX(), p1.GetY());
            Point p3 = new Point(p1);

            p3.SetX(p3.GetX() + 7);

            Console.WriteLine("p1: " + p1);
            Console.WriteLine("p2: " + p2);
            Console.WriteLine("p3: " + p3);
        }

        // דוגמה 132: איזו נקודה קרובה יותר לראשית הצירים
        // התוכנית קולטת שתי נקודות ומשווה את המרחק של כל אחת מהראשית.
        public static void example132()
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
