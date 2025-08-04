using System;

namespace AbstractShapeDemo
{
    // Abstract class Shape - Cannot be instantiated directly
    // Abstract classes are used as base classes that define common structure
    // but leave some methods to be implemented by derived classes
    abstract class Shape
    {
        // Abstract method - has no implementation in the base class
        // All derived classes MUST implement this method
        // Abstract methods can only exist in abstract classes
        public abstract double GetArea();

        // Regular method that can be used by all derived classes
        // This shows that abstract classes can have both abstract and concrete methods
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"This is a {this.GetType().Name} with area: {GetArea():F2}");
        }
    }

    // Derived class Circle - Inherits from abstract Shape class
    class Circle : Shape
    {
        // Private field to store the radius
        private double radius;

        // Constructor to initialize the circle with a radius
        public Circle(double radius)
        {
            this.radius = radius;
        }

        // Property to access radius (optional - for better encapsulation)
        public double Radius
        {
            get { return radius; }
            set { radius = value > 0 ? value : 0; } // Ensure positive radius
        }

        // MUST implement the abstract GetArea method from Shape class
        // Formula: π × r²
        public override double GetArea()
        {
            return Math.PI * Math.Pow(radius, 2);
        }

        // Override DisplayInfo to provide Circle-specific information
        public override void DisplayInfo()
        {
            Console.WriteLine($"Circle with radius {radius:F2} has area: {GetArea():F2}");
        }
    }

    // Derived class Rectangle - Also inherits from abstract Shape class
    class Rectangle : Shape
    {
        // Private fields to store dimensions
        private double width;
        private double height;

        // Constructor to initialize the rectangle with width and height
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        // Properties for width and height
        public double Width
        {
            get { return width; }
            set { width = value > 0 ? value : 0; }
        }

        public double Height
        {
            get { return height; }
            set { height = value > 0 ? value : 0; }
        }

        // MUST implement the abstract GetArea method from Shape class
        // Formula: width × height
        public override double GetArea()
        {
            return width * height;
        }

        // Override DisplayInfo to provide Rectangle-specific information
        public override void DisplayInfo()
        {
            Console.WriteLine($"Rectangle with width {width:F2} and height {height:F2} has area: {GetArea():F2}");
        }
    }
    // Main program class
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Abstract Classes and Methods Demo ===\n");

            // Note: We CANNOT create an instance of Shape directly because it's abstract
            // Shape shape = new Shape(); // This would cause a compilation error

            // Create instances of concrete derived classes
            Circle circle1 = new Circle(5.0);
            Circle circle2 = new Circle(3.5);

            Rectangle rectangle1 = new Rectangle(4.0, 6.0);
            Rectangle rectangle2 = new Rectangle(2.5, 8.0);

            Console.WriteLine("=== Individual Shape Information ===");

            // Display information for each shape
            circle1.DisplayInfo();
            circle2.DisplayInfo();
            rectangle1.DisplayInfo();
            rectangle2.DisplayInfo();

            Console.WriteLine("\n=== Direct Area Calculations ===");

            // Direct calls to GetArea() method
            Console.WriteLine($"Circle 1 (radius 5.0) area: {circle1.GetArea():F2}");
            Console.WriteLine($"Circle 2 (radius 3.5) area: {circle2.GetArea():F2}");
            Console.WriteLine($"Rectangle 1 (4.0 x 6.0) area: {rectangle1.GetArea():F2}");
            Console.WriteLine($"Rectangle 2 (2.5 x 8.0) area: {rectangle2.GetArea():F2}");

            Console.WriteLine("\n=== Polymorphism with Abstract Classes ===");

            // Polymorphism: Use abstract base class reference to hold derived objects
            // This demonstrates that abstract classes can be used for polymorphic behavior
            Shape[] shapes = { circle1, circle2, rectangle1, rectangle2 };

            double totalArea = 0;
            for (int i = 0; i < shapes.Length; i++)
            {
                Console.WriteLine($"Shape {i + 1}: {shapes[i].GetType().Name} - Area: {shapes[i].GetArea():F2}");
                totalArea += shapes[i].GetArea();
            }

            Console.WriteLine($"\nTotal area of all shapes: {totalArea:F2}");

            // Keep console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}