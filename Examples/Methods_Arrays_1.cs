using System;

class Program
{
    static void Main(string[] args)
    {
        // הגדרת מערך מוכן עם 5 ערכים
        int[] numbers = { 3, 8, 5, 12, 7 };

        Console.Write("Original: ");
        PrintArray(numbers);

        // הפעולה היא void ולא מחזירה כלום, ובכל זאת המערך המקורי משתנה
        DoubleArray(numbers);
        Console.Write("After DoubleArray: ");
        PrintArray(numbers);

        /* הפעולה מחזירה מערך חדש, ולכן שומרים אותו במשתנה
        int[] evens = GetEvens(numbers);
        Console.Write("Evens: ");
        PrintArray(evens);
        */
    }

    // הפעולה מקבלת מערך ומכפילה כל איבר פי שתיים
    // המערך עובר לפעולה כהפניה, ולכן השינוי נעשה במערך המקורי
    static void DoubleArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = arr[i] * 2;
        }
    }

    // הפעולה מקבלת מערך ומחזירה מערך חדש עם המספרים הזוגיים בלבד, ללא תאים ריקים
    static int[] GetEvens(int[] arr)
    {
        // שלב 1: סופרים כמה זוגיים יש, כדי לדעת מה גודל המערך החדש
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0)
            {
                count++;
            }
        }

        // שלב 2: יוצרים מערך חדש בגודל המדויק
        int[] result = new int[count];

        // שלב 3: מעתיקים את הזוגיים למערך החדש
        int index = 0; // המקום הפנוי הבא במערך החדש
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0)
            {
                result[index] = arr[i];
                index++;
            }
        }

        return result;
    }

    // הפעולה מדפיסה את כל איברי המערך בשורה אחת
    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}
