using System;

namespace Yesodot
{
    public class Point
    {
        // Attributes
        private double x;
        private double y;

        // Constructors
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public Point()
        {
            this.x = 0;
            this.y = 0;
        }

        // Copy Constructor
        public Point(Point p)
        {
            this.x = p.x;
            this.y = p.y;
        }

        // Get Functions
        public double GetX()
        {
            return this.x;
        }

        public double GetY()
        {
            return this.y;
        }

        // Set Functions
        public void SetX(double x)
        {
            this.x = x;
        }

        public void SetY(double y)
        {
            this.y = y;
        }

        // Print Function
        public override string ToString()
        {
            return "(" + this.x + "," + this.y + ")";
        }

        // Returns the middle Point between 2 points
        public Point Middle(Point p)
        {
            double middleX = (this.x + p.x) / 2;
            double middleY = (this.y + p.y) / 2;
            return new Point(middleX, middleY);
        }

        // Returns the distance between 2 points
        public double Distance(Point p)
        {
            return Math.Sqrt(Math.Pow((this.x - p.x), 2) +
                             Math.Pow((this.y - p.y), 2));
        }
    }
}
